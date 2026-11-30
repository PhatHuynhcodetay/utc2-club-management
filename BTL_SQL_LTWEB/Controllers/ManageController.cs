using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    [Authorize]
    public class ManageController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<ManageController> _logger;

        public ManageController(
            IDbHelper dbHelper,
            IPasswordService passwordService,
            ILogger<ManageController> logger)
        {
            _dbHelper = dbHelper;
            _passwordService = passwordService;
            _logger = logger;
        }

        // GET: /Manage/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        // POST: /Manage/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? username = User.Identity?.Name?.Trim();
            if (string.IsNullOrEmpty(username))
            {
                return Challenge();
            }

            string? maSv = User.FindFirst("MaSV")?.Value?.Trim();

            try
            {
                string query = "SELECT TOP 1 MatKhau FROM TAI_KHOAN WHERE TenDangNhap = @TenDangNhap";
                var dt = await _dbHelper.ExecuteQueryAsync(query, new[]
                {
                    new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = username }
                });

                if (dt.Rows.Count == 0)
                {
                    ModelState.AddModelError(string.Empty, "Không tìm thấy thông tin tài khoản.");
                    return View(model);
                }

                string storedPassword = dt.Rows[0]["MatKhau"] != DBNull.Value
                    ? dt.Rows[0]["MatKhau"].ToString() ?? string.Empty
                    : string.Empty;

                var (isCurrentValid, _) = _passwordService.VerifyPassword(username, storedPassword, model.CurrentPassword);
                if (!isCurrentValid)
                {
                    ModelState.AddModelError(nameof(model.CurrentPassword), "Mật khẩu hiện tại không chính xác!");
                    return View(model);
                }

                string newPass = model.NewPassword;
                if (newPass.Length < 8 || !newPass.Any(char.IsLetter) || !newPass.Any(char.IsDigit))
                {
                    ModelState.AddModelError(nameof(model.NewPassword), "Mật khẩu mới phải có tối thiểu 8 ký tự, bao gồm cả chữ cái và chữ số.");
                    return View(model);
                }

                if (string.Equals(newPass, username, StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(nameof(model.NewPassword), "Mật khẩu mới không được trùng với tên đăng nhập.");
                    return View(model);
                }

                if (!string.IsNullOrEmpty(maSv) && string.Equals(newPass, maSv, StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(nameof(model.NewPassword), "Mật khẩu mới không được trùng với mã sinh viên.");
                    return View(model);
                }

                if (newPass == model.CurrentPassword)
                {
                    ModelState.AddModelError(nameof(model.NewPassword), "Mật khẩu mới phải khác mật khẩu hiện tại.");
                    return View(model);
                }

                string newHash = _passwordService.HashPassword(username, newPass);
                await _dbHelper.ExecuteNonQueryAsync(
                    "UPDATE TAI_KHOAN SET MatKhau = @MatKhau, BatBuocDoiMatKhau = 0 WHERE TenDangNhap = @TenDangNhap",
                    new[]
                    {
                        new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = newHash },
                        new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = username }
                    });

                TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Index", "Home");
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi đổi mật khẩu cho tài khoản {TenDangNhap}", username);
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi đổi mật khẩu cho tài khoản {TenDangNhap}", username);
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi đổi mật khẩu. Vui lòng liên hệ quản trị viên.");
                return View(model);
            }
        }
    }
}
