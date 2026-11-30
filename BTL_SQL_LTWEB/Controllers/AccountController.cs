using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    /// <summary>
    /// Controller quản lý xác thực Cookie, đăng nhập và chuyển vai trò Demo 1-Click (3 Portal)
    /// </summary>
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly IConfiguration _configuration;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<AccountController> _logger;

        private static readonly HashSet<string> ValidRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "ADMIN", "CHU_NHIEM", "SINH_VIEN"
        };

        public AccountController(
            IDbHelper dbHelper,
            IConfiguration configuration,
            IPasswordService passwordService,
            ILogger<AccountController> logger)
        {
            _dbHelper = dbHelper;
            _configuration = configuration;
            _passwordService = passwordService;
            _logger = logger;
        }

        // GET: /Account/Login
        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            var model = new LoginViewModel
            {
                ReturnUrl = returnUrl
            };
            await LoadDemoAccountsAsync(model);
            return View(model);
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDemoAccountsAsync(model);
                return View(model);
            }

            try
            {
                string query = @"
                    SELECT TOP 1 TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB, BatBuocDoiMatKhau
                    FROM TAI_KHOAN
                    WHERE TenDangNhap = @TenDangNhap";

                var parameters = new[]
                {
                    new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = model.TenDangNhap.Trim() }
                };

                var dt = await _dbHelper.ExecuteQueryAsync(query, parameters);
                if (dt.Rows.Count == 0)
                {
                    ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không chính xác!");
                    await LoadDemoAccountsAsync(model);
                    return View(model);
                }

                var row = dt.Rows[0];
                string dbUsername = row["TenDangNhap"].ToString() ?? string.Empty;
                string storedPassword = row["MatKhau"] != DBNull.Value ? row["MatKhau"].ToString() ?? string.Empty : string.Empty;
                string inputPassword = model.MatKhau ?? string.Empty;

                var (isValid, needsRehash) = _passwordService.VerifyPassword(dbUsername, storedPassword, inputPassword);
                if (!isValid)
                {
                    ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không chính xác!");
                    await LoadDemoAccountsAsync(model);
                    return View(model);
                }

                if (needsRehash)
                {
                    string newHash = _passwordService.HashPassword(dbUsername, inputPassword);
                    await _dbHelper.ExecuteNonQueryAsync(
                        "UPDATE TAI_KHOAN SET MatKhau = @MatKhau WHERE TenDangNhap = @TenDangNhap",
                        new[]
                        {
                            new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = newHash },
                            new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = dbUsername }
                        });
                }

                await SignInFromAccountRowAsync(row);

                bool batBuocDoiMatKhau = row["BatBuocDoiMatKhau"] != DBNull.Value && Convert.ToBoolean(row["BatBuocDoiMatKhau"]);
                if (batBuocDoiMatKhau)
                {
                    TempData["WarningMessage"] = "Vì lý do bảo mật, bạn cần đổi mật khẩu tạm trước khi tiếp tục sử dụng hệ thống.";
                    return RedirectToAction("ChangePassword", "Manage");
                }

                string hoTen = row["HoTen"].ToString() ?? model.TenDangNhap;
                string vaiTro = row["VaiTro"].ToString() ?? "SINH_VIEN";
                TempData["SuccessMessage"] = $"Đăng nhập thành công! Xin chào {hoTen} ({FormatRoleDisplayName(vaiTro)}).";

                if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectToAction("Index", "Home");
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi đăng nhập tài khoản {TenDangNhap}", model.TenDangNhap);
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadDemoAccountsAsync(model);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi đăng nhập tài khoản {TenDangNhap}", model.TenDangNhap);
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi đăng nhập. Vui lòng liên hệ quản trị viên.");
                await LoadDemoAccountsAsync(model);
                return View(model);
            }
        }

        private async Task LoadDemoAccountsAsync(LoginViewModel model)
        {
            model.IsDemoMode = _configuration.GetValue<bool>("DemoMode", false);
            if (!model.IsDemoMode)
            {
                return;
            }

            var allowedDemoUsers = _configuration.GetSection("DemoAccounts").Get<string[]>() ?? Array.Empty<string>();
            if (allowedDemoUsers.Length == 0)
            {
                return;
            }

            try
            {
                var paramNames = new List<string>();
                var sqlParams = new List<SqlParameter>();
                for (int i = 0; i < allowedDemoUsers.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(allowedDemoUsers[i])) continue;
                    string pName = $"@u{i}";
                    paramNames.Add(pName);
                    sqlParams.Add(new SqlParameter(pName, SqlDbType.VarChar, 50) { Value = allowedDemoUsers[i].Trim() });
                }

                if (paramNames.Count == 0)
                {
                    return;
                }

                string query = $@"
                    SELECT tk.TenDangNhap, tk.HoTen, tk.VaiTro, tk.MaCLB, c.TenCLB, tk.MaSV
                    FROM TAI_KHOAN tk
                    LEFT JOIN CLB_DOI_NHOM c ON tk.MaCLB = c.MaCLB
                    WHERE tk.TenDangNhap IN ({string.Join(", ", paramNames)})
                    ORDER BY
                        CASE tk.VaiTro
                            WHEN 'ADMIN' THEN 1
                            WHEN 'CHU_NHIEM' THEN 2
                            ELSE 3
                        END,
                        c.TenCLB ASC,
                        tk.TenDangNhap ASC";

                var dt = await _dbHelper.ExecuteQueryAsync(query, sqlParams.ToArray());
                foreach (DataRow row in dt.Rows)
                {
                    model.DemoAccounts.Add(new DemoAccountItemViewModel
                    {
                        TenDangNhap = row["TenDangNhap"].ToString() ?? string.Empty,
                        HoTen = row["HoTen"].ToString() ?? string.Empty,
                        VaiTro = row["VaiTro"].ToString() ?? string.Empty,
                        MaCLB = row["MaCLB"] != DBNull.Value ? row["MaCLB"].ToString() : null,
                        TenCLB = row["TenCLB"] != DBNull.Value ? row["TenCLB"].ToString() : null,
                        MaSV = row["MaSV"] != DBNull.Value ? row["MaSV"].ToString() : null
                    });
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải danh sách tài khoản demo");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi tải danh sách tài khoản demo");
                TempData["ErrorMessage"] = "Không thể tải danh sách tài khoản mẫu.";
            }
        }

        // GET: /Account/QuickSwitch?role=ADMIN|CHU_NHIEM|SINH_VIEN
        [HttpGet]
        public async Task<IActionResult> QuickSwitch(string role, string? returnUrl = null)
        {
            if (!_configuration.GetValue<bool>("DemoMode"))
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(role) || !ValidRoles.Contains(role.Trim()))
            {
                TempData["ErrorMessage"] = "Vai trò chuyển đổi không hợp lệ!";
                return RedirectToAction("Index", "Home");
            }

            string normalizedRole = role.Trim().ToUpperInvariant();
            string? demoUsername = _configuration[$"DemoAccounts:{normalizedRole}"];
            if (string.IsNullOrWhiteSpace(demoUsername))
            {
                var demoList = _configuration.GetSection("DemoAccounts").Get<string[]>() ?? Array.Empty<string>();
                demoUsername = normalizedRole switch
                {
                    "ADMIN" => demoList.FirstOrDefault(u => u.Equals("admin_doan", StringComparison.OrdinalIgnoreCase)),
                    "CHU_NHIEM" => demoList.FirstOrDefault(u => u.Equals("bcn_gdt", StringComparison.OrdinalIgnoreCase)),
                    "SINH_VIEN" => demoList.FirstOrDefault(u => u.Equals("sv_phat", StringComparison.OrdinalIgnoreCase)),
                    _ => null
                };
            }
            if (string.IsNullOrWhiteSpace(demoUsername))
            {
                TempData["ErrorMessage"] = $"Chưa cấu hình tài khoản demo cho vai trò [{normalizedRole}] trong mục DemoAccounts.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                string query = @"
                    SELECT TOP 1 TenDangNhap, HoTen, VaiTro, MaCLB, MaSV, MaCB
                    FROM TAI_KHOAN
                    WHERE TenDangNhap = @TenDangNhap AND VaiTro = @VaiTro";

                var parameters = new[]
                {
                    new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = demoUsername.Trim() },
                    new SqlParameter("@VaiTro", SqlDbType.VarChar, 20) { Value = normalizedRole }
                };

                var dt = await _dbHelper.ExecuteQueryAsync(query, parameters);
                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy tài khoản demo '{demoUsername}' cho vai trò [{normalizedRole}] trong bảng TAI_KHOAN.";
                    return RedirectToAction("Index", "Home");
                }

                await SignInFromAccountRowAsync(dt.Rows[0]);

                string hoTen = dt.Rows[0]["HoTen"].ToString() ?? "";
                TempData["SuccessMessage"] = $"Đã chuyển sang chế độ {FormatRoleDisplayName(normalizedRole)}: {hoTen}.";

                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                string referer = Request.Headers["Referer"].ToString();
                if (!string.IsNullOrWhiteSpace(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var refUri))
                {
                    string pathAndQuery = refUri.PathAndQuery;
                    if (string.Equals(refUri.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase)
                        && !IsPathRestrictedForRole(refUri.AbsolutePath, normalizedRole))
                    {
                        return LocalRedirect(pathAndQuery);
                    }
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi QuickSwitch sang vai trò {Role}", normalizedRole);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi QuickSwitch sang vai trò {Role}", normalizedRole);
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi chuyển vai trò. Vui lòng liên hệ quản trị viên.";
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Logout -> 405 Method Not Allowed
        [HttpGet]
        [ActionName("Logout")]
        public IActionResult LogoutNotAllowed()
        {
            Response.Headers.Allow = "POST";
            return StatusCode(StatusCodes.Status405MethodNotAllowed);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["InfoMessage"] = "Bạn đã đăng xuất về chế độ Khách tham quan.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        private async Task SignInFromAccountRowAsync(DataRow row)
        {
            string tenDangNhap = row["TenDangNhap"].ToString() ?? string.Empty;
            string hoTen = row["HoTen"].ToString() ?? tenDangNhap;
            string vaiTro = row["VaiTro"].ToString() ?? "SINH_VIEN";
            string maClb = row["MaCLB"] != DBNull.Value ? row["MaCLB"].ToString() ?? string.Empty : string.Empty;
            string maSv = row["MaSV"] != DBNull.Value ? row["MaSV"].ToString() ?? string.Empty : string.Empty;
            string maCb = row["MaCB"] != DBNull.Value ? row["MaCB"].ToString() ?? string.Empty : string.Empty;

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, tenDangNhap),
                new(ClaimTypes.Role, vaiTro),
                new(ClaimTypes.GivenName, hoTen),
                new("MaCLB", maClb),
                new("MaSV", maSv),
                new("MaCB", maCb)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }

        private static string FormatRoleDisplayName(string role) => role switch
        {
            "ADMIN" => "Admin Đoàn - Hội",
            "CHU_NHIEM" => "Ban Chủ Nhiệm CLB",
            "SINH_VIEN" => "Sinh viên / Khách",
            _ => role
        };

        /// <summary>
        /// Tránh redirect vòng lặp vào trang bị từ chối quyền khi vừa chuyển vai trò xuống thấp hơn
        /// </summary>
        private static bool IsPathRestrictedForRole(string path, string targetRole)
        {
            string lower = path.ToLowerInvariant();
            if (lower.StartsWith("/account/accessdenied") || lower.StartsWith("/account/login"))
                return true;

            if (targetRole == "CHU_NHIEM")
            {
                return lower.StartsWith("/officer")
                    || lower.StartsWith("/activity/approve")
                    || lower.StartsWith("/rewarddiscipline/create")
                    || lower.StartsWith("/club/create")
                    || lower.StartsWith("/club/delete")
                    || lower.StartsWith("/student/create")
                    || lower.StartsWith("/student/edit")
                    || lower.StartsWith("/student/delete");
            }

            if (targetRole == "SINH_VIEN")
            {
                return lower.StartsWith("/officer")
                    || lower.StartsWith("/clubmember")
                    || lower.StartsWith("/attendance")
                    || lower.StartsWith("/report")
                    || lower.StartsWith("/activity/create")
                    || lower.StartsWith("/activity/edit")
                    || lower.StartsWith("/activity/approve")
                    || lower.StartsWith("/club/create")
                    || lower.StartsWith("/club/edit")
                    || lower.StartsWith("/club/delete")
                    || lower.StartsWith("/schedule/create")
                    || lower.StartsWith("/schedule/edit")
                    || lower.StartsWith("/schedule/delete")
                    || lower.StartsWith("/rewarddiscipline/create")
                    || lower.StartsWith("/student") && !lower.StartsWith("/student/details");
            }

            return false;
        }
    }
}

