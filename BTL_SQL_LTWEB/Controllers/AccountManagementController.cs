using System.Data;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class AccountManagementController : Controller
    {
        private const string SessionVerifiedUntilKey = "AccountMgmtVerifiedUntil";

        private readonly IDbHelper _dbHelper;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<AccountManagementController> _logger;

        public AccountManagementController(
            IDbHelper dbHelper,
            IPasswordService passwordService,
            ILogger<AccountManagementController> logger)
        {
            _dbHelper = dbHelper;
            _passwordService = passwordService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? roleFilter, string? passwordStatusFilter, string? searchTerm)
        {
            var (isUnlocked, unlockedUntil) = GetSensitiveUnlockState();
            var viewModel = new AccountManagementViewModel
            {
                RoleFilter = roleFilter?.Trim(),
                PasswordStatusFilter = passwordStatusFilter?.Trim(),
                SearchTerm = searchTerm?.Trim(),
                IsSensitiveUnlocked = isUnlocked,
                UnlockedUntil = unlockedUntil
            };

            try
            {
                const string summarySql = @"
                    SELECT
                        COUNT(*) AS TotalAccounts,
                        SUM(CASE WHEN VaiTro = 'ADMIN' THEN 1 ELSE 0 END) AS AdminCount,
                        SUM(CASE WHEN VaiTro = 'CHU_NHIEM' THEN 1 ELSE 0 END) AS ChuNhiemCount,
                        SUM(CASE WHEN VaiTro = 'SINH_VIEN' THEN 1 ELSE 0 END) AS SinhVienCount,
                        SUM(CASE WHEN BatBuocDoiMatKhau = 1 THEN 1 ELSE 0 END) AS PendingResetCount
                    FROM TAI_KHOAN";

                var summaryDt = await _dbHelper.ExecuteQueryAsync(summarySql);
                if (summaryDt.Rows.Count > 0)
                {
                    var s = summaryDt.Rows[0];
                    viewModel.TotalAccounts = Convert.ToInt32(s["TotalAccounts"]);
                    viewModel.AdminCount = s["AdminCount"] != DBNull.Value ? Convert.ToInt32(s["AdminCount"]) : 0;
                    viewModel.ChuNhiemCount = s["ChuNhiemCount"] != DBNull.Value ? Convert.ToInt32(s["ChuNhiemCount"]) : 0;
                    viewModel.SinhVienCount = s["SinhVienCount"] != DBNull.Value ? Convert.ToInt32(s["SinhVienCount"]) : 0;
                    viewModel.PendingResetCount = s["PendingResetCount"] != DBNull.Value ? Convert.ToInt32(s["PendingResetCount"]) : 0;
                }

                const string listSql = @"
                    SELECT tk.TenDangNhap, tk.HoTen, tk.VaiTro, tk.MaCLB, clb.TenCLB,
                           tk.MaSV, tk.MaCB, tk.BatBuocDoiMatKhau,
                           LEFT(tk.MatKhau, 12) AS HashPrefix
                    FROM TAI_KHOAN tk
                    LEFT JOIN CLB_DOI_NHOM clb ON tk.MaCLB = clb.MaCLB
                    WHERE (@RoleFilter IS NULL OR tk.VaiTro = @RoleFilter)
                      AND (@PasswordStatus IS NULL
                           OR (@PasswordStatus = 'pending' AND tk.BatBuocDoiMatKhau = 1)
                           OR (@PasswordStatus = 'active' AND tk.BatBuocDoiMatKhau = 0))
                      AND (@SearchTerm IS NULL
                           OR tk.TenDangNhap LIKE @SearchLike
                           OR tk.HoTen LIKE @SearchLike
                           OR ISNULL(tk.MaSV, '') LIKE @SearchLike
                           OR ISNULL(tk.MaCB, '') LIKE @SearchLike)
                    ORDER BY
                        CASE tk.VaiTro WHEN 'ADMIN' THEN 0 WHEN 'CHU_NHIEM' THEN 1 ELSE 2 END,
                        tk.TenDangNhap";

                string? searchLike = string.IsNullOrWhiteSpace(viewModel.SearchTerm) ? null : $"%{viewModel.SearchTerm}%";
                var parameters = new[]
                {
                    new SqlParameter("@RoleFilter", (object?)viewModel.RoleFilter ?? DBNull.Value),
                    new SqlParameter("@PasswordStatus", (object?)viewModel.PasswordStatusFilter ?? DBNull.Value),
                    new SqlParameter("@SearchTerm", (object?)viewModel.SearchTerm ?? DBNull.Value),
                    new SqlParameter("@SearchLike", (object?)searchLike ?? DBNull.Value)
                };

                var dt = await _dbHelper.ExecuteQueryAsync(listSql, parameters);
                foreach (DataRow row in dt.Rows)
                {
                    viewModel.Accounts.Add(new AccountItemViewModel
                    {
                        TenDangNhap = row["TenDangNhap"].ToString()!,
                        HoTen = row["HoTen"].ToString()!,
                        VaiTro = row["VaiTro"].ToString()!,
                        MaCLB = row["MaCLB"] != DBNull.Value ? row["MaCLB"].ToString() : null,
                        TenCLB = row["TenCLB"] != DBNull.Value ? row["TenCLB"].ToString() : null,
                        MaSV = row["MaSV"] != DBNull.Value ? row["MaSV"].ToString() : null,
                        MaCB = row["MaCB"] != DBNull.Value ? row["MaCB"].ToString() : null,
                        BatBuocDoiMatKhau = Convert.ToBoolean(row["BatBuocDoiMatKhau"]),
                        HashPrefix = isUnlocked && row["HashPrefix"] != DBNull.Value ? row["HashPrefix"].ToString() : null
                    });
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải danh sách tài khoản");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi tải danh sách tài khoản");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi tải danh sách tài khoản.";
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyAdminPassword(string adminPassword)
        {
            string? username = User.Identity?.Name?.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(adminPassword))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập mật khẩu Admin để xác thực.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                const string sql = "SELECT MatKhau FROM TAI_KHOAN WHERE TenDangNhap = @TenDangNhap AND VaiTro = 'ADMIN'";
                var dt = await _dbHelper.ExecuteQueryAsync(sql, new[] { new SqlParameter("@TenDangNhap", username) });
                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy thông tin tài khoản Admin hiện tại.";
                    return RedirectToAction(nameof(Index));
                }

                string storedHash = dt.Rows[0]["MatKhau"].ToString() ?? string.Empty;
                var (isValid, _) = _passwordService.VerifyPassword(username, storedHash, adminPassword);
                if (!isValid)
                {
                    TempData["ErrorMessage"] = "Mật khẩu Admin không chính xác. Không thể mở khóa chế độ quản trị nhạy cảm.";
                    return RedirectToAction(nameof(Index));
                }

                DateTime verifiedUntil = DateTime.UtcNow.AddMinutes(10);
                HttpContext.Session.SetString(SessionVerifiedUntilKey, verifiedUntil.ToString("O"));
                TempData["SuccessMessage"] = "Xác thực thành công! Thông tin mật khẩu và chức năng đặt lại mật khẩu đã được mở khóa trong 10 phút.";
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi xác thực mật khẩu Admin");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi xác thực mật khẩu Admin");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi xác thực mật khẩu Admin.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LockSensitiveView()
        {
            HttpContext.Session.Remove(SessionVerifiedUntilKey);
            TempData["SuccessMessage"] = "Đã khóa lại chế độ xem thông tin mật khẩu.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string tenDangNhap)
        {
            if (!GetSensitiveUnlockState().IsUnlocked)
            {
                TempData["ErrorMessage"] = "Vui lòng xác thực mật khẩu Admin trước khi thực hiện đặt lại mật khẩu tài khoản.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                TempData["ErrorMessage"] = "Thiếu tên đăng nhập cần đặt lại mật khẩu.";
                return RedirectToAction(nameof(Index));
            }

            string trimmedUsername = tenDangNhap.Trim();
            string? currentUsername = User.Identity?.Name;
            if (!string.IsNullOrWhiteSpace(currentUsername)
                && string.Equals(trimmedUsername, currentUsername.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = "Không thể tự đặt lại mật khẩu cho tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                const string findSql = "SELECT TenDangNhap, MaSV, MaCB FROM TAI_KHOAN WHERE TenDangNhap = @TenDangNhap";
                var dt = await _dbHelper.ExecuteQueryAsync(findSql, new[] { new SqlParameter("@TenDangNhap", trimmedUsername) });
                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy tài khoản '{trimmedUsername}'.";
                    return RedirectToAction(nameof(Index));
                }

                var row = dt.Rows[0];
                string? maSv = row["MaSV"] != DBNull.Value ? row["MaSV"].ToString()?.Trim() : null;
                string? maCb = row["MaCB"] != DBNull.Value ? row["MaCB"].ToString()?.Trim() : null;

                string tempPassword = !string.IsNullOrWhiteSpace(maSv)
                    ? maSv
                    : (!string.IsNullOrWhiteSpace(maCb) ? maCb : "123456");

                string hashedPassword = _passwordService.HashPassword(trimmedUsername, tempPassword);

                const string updateSql = @"
                    UPDATE TAI_KHOAN
                    SET MatKhau = @MatKhau,
                        BatBuocDoiMatKhau = 1
                    WHERE TenDangNhap = @TenDangNhap";

                await _dbHelper.ExecuteNonQueryAsync(updateSql, new[]
                {
                    new SqlParameter("@MatKhau", hashedPassword),
                    new SqlParameter("@TenDangNhap", trimmedUsername)
                });

                TempData["SuccessMessage"] = $"Đã đặt lại mật khẩu cho tài khoản '{trimmedUsername}'. Mật khẩu tạm mới: {tempPassword} (bắt buộc đổi khi đăng nhập).";
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi đặt lại mật khẩu cho {TenDangNhap}", trimmedUsername);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi đặt lại mật khẩu cho {TenDangNhap}", trimmedUsername);
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi đặt lại mật khẩu.";
            }

            return RedirectToAction(nameof(Index));
        }

        private (bool IsUnlocked, DateTime? UnlockedUntil) GetSensitiveUnlockState()
        {
            string? raw = HttpContext.Session.GetString(SessionVerifiedUntilKey);
            if (!string.IsNullOrWhiteSpace(raw)
                && DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime until)
                && until > DateTime.UtcNow)
            {
                return (true, until);
            }

            return (false, null);
        }
    }
}
