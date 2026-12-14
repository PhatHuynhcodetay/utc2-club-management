using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    public class AnnouncementController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<AnnouncementController> _logger;
        private const int PageSize = 5;

        public AnnouncementController(IDbHelper dbHelper, IWebHostEnvironment env, ILogger<AnnouncementController> logger)
        {
            _dbHelper = dbHelper;
            _env = env;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? maCLB, string? loai, string? keyword, int page = 1)
        {
            var vm = new AnnouncementListViewModel
            {
                MaCLB = maCLB?.Trim(),
                Loai = loai?.Trim(),
                Keyword = keyword?.Trim(),
                Page = Math.Max(1, page),
                PageSize = PageSize
            };

            try
            {
                await PopulateClubDropdownAsync(vm.ClubList);

                var whereParts = new List<string> { "tb.HienThi = 1" };
                var countParams = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(vm.MaCLB))
                {
                    if (vm.MaCLB == "__DOANHOI__")
                    {
                        whereParts.Add("tb.MaCLB IS NULL");
                    }
                    else
                    {
                        whereParts.Add("tb.MaCLB = @MaCLB");
                        countParams.Add(new SqlParameter("@MaCLB", vm.MaCLB));
                    }
                }

                if (!string.IsNullOrWhiteSpace(vm.Loai))
                {
                    whereParts.Add("tb.LoaiThongBao = @Loai");
                    countParams.Add(new SqlParameter("@Loai", vm.Loai));
                }

                if (!string.IsNullOrWhiteSpace(vm.Keyword))
                {
                    whereParts.Add("(tb.TieuDe LIKE @Kw OR tb.TomTat LIKE @Kw OR tb.DiaDiem LIKE @Kw OR clb.TenCLB LIKE @Kw)");
                    countParams.Add(new SqlParameter("@Kw", $"%{vm.Keyword}%"));
                }

                string whereSql = string.Join(" AND ", whereParts);

                string countSql = $@"
                    SELECT COUNT(*)
                    FROM THONG_BAO_CLB tb
                    LEFT JOIN CLB_DOI_NHOM clb ON tb.MaCLB = clb.MaCLB
                    WHERE {whereSql}";

                vm.TotalItems = await _dbHelper.ExecuteScalarAsync<int>(countSql, countParams.Count > 0 ? countParams.ToArray() : null);

                if (vm.Page > vm.TotalPages)
                {
                    vm.Page = vm.TotalPages;
                }

                int offset = (vm.Page - 1) * PageSize;
                var listParams = new List<SqlParameter>();
                foreach (var p in countParams)
                {
                    listParams.Add(new SqlParameter(p.ParameterName, p.Value));
                }
                listParams.Add(new SqlParameter("@Offset", offset));
                listParams.Add(new SqlParameter("@PageSize", PageSize));

                string listSql = $@"
                    SELECT tb.MaTB, tb.MaCLB, ISNULL(clb.TenCLB, N'Đoàn – Hội UTC2') AS TenCLB,
                           tb.LoaiThongBao, tb.TieuDe, tb.TomTat, tb.NoiDungChiTiet,
                           tb.ThoiGianDienRa, tb.DiaDiem, tb.LoiIchThamDu, tb.ThongTinLienHe,
                           tb.AnhPosterUrl, tb.MaHDLienKet, tb.GhimTin, tb.HienThi, tb.NgayDang, tb.NguoiDang
                    FROM THONG_BAO_CLB tb
                    LEFT JOIN CLB_DOI_NHOM clb ON tb.MaCLB = clb.MaCLB
                    WHERE {whereSql}
                    ORDER BY tb.GhimTin DESC, tb.NgayDang DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                var dt = await _dbHelper.ExecuteQueryAsync(listSql, listParams.ToArray());
                foreach (DataRow row in dt.Rows)
                {
                    vm.Items.Add(MapItem(row));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải bảng tin CLB");
                TempData["ErrorMessage"] = "Không thể tải bảng tin CLB. Vui lòng thử lại sau.";
            }

            return View(vm);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                const string sql = @"
                    SELECT tb.MaTB, tb.MaCLB, ISNULL(clb.TenCLB, N'Đoàn – Hội UTC2') AS TenCLB,
                           tb.LoaiThongBao, tb.TieuDe, tb.TomTat, tb.NoiDungChiTiet,
                           tb.ThoiGianDienRa, tb.DiaDiem, tb.LoiIchThamDu, tb.ThongTinLienHe,
                           tb.AnhPosterUrl, tb.MaHDLienKet, hd.TenHD AS TenHDLienKet,
                           tb.GhimTin, tb.HienThi, tb.NgayDang, tb.NguoiDang
                    FROM THONG_BAO_CLB tb
                    LEFT JOIN CLB_DOI_NHOM clb ON tb.MaCLB = clb.MaCLB
                    LEFT JOIN HOAT_DONG hd ON tb.MaHDLienKet = hd.MaHD
                    WHERE tb.MaTB = @MaTB";

                var dt = await _dbHelper.ExecuteQueryAsync(sql, new[] { new SqlParameter("@MaTB", id) });
                if (dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var item = MapItem(dt.Rows[0]);
                item.TenHDLienKet = dt.Rows[0]["TenHDLienKet"] != DBNull.Value ? dt.Rows[0]["TenHDLienKet"].ToString() : null;

                bool isManager = User.IsInRole("ADMIN") || User.IsInRole("CHU_NHIEM");
                if (!item.HienThi && !isManager)
                {
                    return NotFound();
                }

                return View(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xem chi tiết thông báo {MaTB}", id);
                return NotFound();
            }
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Manage()
        {
            var items = new List<AnnouncementItemViewModel>();
            string? scopedMaClb = GetScopedClubId();

            try
            {
                string sql = @"
                    SELECT tb.MaTB, tb.MaCLB, ISNULL(clb.TenCLB, N'Đoàn – Hội UTC2') AS TenCLB,
                           tb.LoaiThongBao, tb.TieuDe, tb.TomTat, tb.NoiDungChiTiet,
                           tb.ThoiGianDienRa, tb.DiaDiem, tb.LoiIchThamDu, tb.ThongTinLienHe,
                           tb.AnhPosterUrl, tb.MaHDLienKet, tb.GhimTin, tb.HienThi, tb.NgayDang, tb.NguoiDang
                    FROM THONG_BAO_CLB tb
                    LEFT JOIN CLB_DOI_NHOM clb ON tb.MaCLB = clb.MaCLB
                    WHERE 1 = 1";

                var parameters = new List<SqlParameter>();
                if (!string.IsNullOrEmpty(scopedMaClb))
                {
                    sql += " AND tb.MaCLB = @ScopedMaCLB";
                    parameters.Add(new SqlParameter("@ScopedMaCLB", scopedMaClb));
                }

                sql += " ORDER BY tb.GhimTin DESC, tb.NgayDang DESC";

                var dt = await _dbHelper.ExecuteQueryAsync(sql, parameters.Count > 0 ? parameters.ToArray() : null);
                foreach (DataRow row in dt.Rows)
                {
                    items.Add(MapItem(row));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách quản lý thông báo");
                TempData["ErrorMessage"] = "Không thể tải danh sách thông báo.";
            }

            return View(items);
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Create()
        {
            var vm = new AnnouncementFormViewModel
            {
                MaCLB = GetScopedClubId()
            };
            await PopulateFormDropdownsAsync(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Create(AnnouncementFormViewModel model)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb))
            {
                model.MaCLB = scopedMaClb;
            }

            string? posterUrl = await SavePosterIfValidAsync(model.PosterFile);
            await ValidateForeignKeysAsync(model);
            if (!ModelState.IsValid)
            {
                await PopulateFormDropdownsAsync(model);
                return View(model);
            }

            try
            {
                await _dbHelper.ExecuteTransactionAsync(async (conn, tran) =>
                {
                    const string insertSql = @"
                        INSERT INTO THONG_BAO_CLB (
                            MaCLB, LoaiThongBao, TieuDe, TomTat, NoiDungChiTiet,
                            ThoiGianDienRa, DiaDiem, LoiIchThamDu, ThongTinLienHe,
                            AnhPosterUrl, MaHDLienKet, GhimTin, HienThi, NguoiDang
                        ) VALUES (
                            @MaCLB, @LoaiThongBao, @TieuDe, @TomTat, @NoiDungChiTiet,
                            @ThoiGianDienRa, @DiaDiem, @LoiIchThamDu, @ThongTinLienHe,
                            @AnhPosterUrl, @MaHDLienKet, @GhimTin, @HienThi, @NguoiDang
                        )";

                    await using var cmd = conn.CreateCommand();
                    cmd.Transaction = tran;
                    cmd.CommandText = insertSql;
                    cmd.Parameters.Add(new SqlParameter("@MaCLB", (object?)model.MaCLB?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@LoaiThongBao", model.LoaiThongBao));
                    cmd.Parameters.Add(new SqlParameter("@TieuDe", model.TieuDe.Trim()));
                    cmd.Parameters.Add(new SqlParameter("@TomTat", (object?)model.TomTat?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@NoiDungChiTiet", model.NoiDungChiTiet.Trim()));
                    cmd.Parameters.Add(new SqlParameter("@ThoiGianDienRa", (object?)model.ThoiGianDienRa?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@DiaDiem", (object?)model.DiaDiem?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@LoiIchThamDu", (object?)model.LoiIchThamDu?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@ThongTinLienHe", (object?)model.ThongTinLienHe?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@AnhPosterUrl", (object?)posterUrl ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@MaHDLienKet", (object?)model.MaHDLienKet?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@GhimTin", model.GhimTin));
                    cmd.Parameters.Add(new SqlParameter("@HienThi", model.HienThi));
                    cmd.Parameters.Add(new SqlParameter("@NguoiDang", User.Identity?.Name ?? (object)DBNull.Value));
                    await cmd.ExecuteNonQueryAsync();

                    if (model.LoaiThongBao == "Tạm ngưng sinh hoạt" && model.SyncClubPause && !string.IsNullOrWhiteSpace(model.MaCLB))
                    {
                        await using var cmdSync = conn.CreateCommand();
                        cmdSync.Transaction = tran;
                        cmdSync.CommandText = "UPDATE CLB_DOI_NHOM SET TrangThai = N'Tạm ngưng' WHERE MaCLB = @MaCLB";
                        cmdSync.Parameters.Add(new SqlParameter("@MaCLB", model.MaCLB.Trim()));
                        await cmdSync.ExecuteNonQueryAsync();
                    }
                });

                TempData["SuccessMessage"] = "Đã đăng thông báo mới thành công.";
                return RedirectToAction(nameof(Manage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi đăng thông báo mới");
                ModelState.AddModelError("", "Không thể lưu thông báo. Vui lòng thử lại.");
                await PopulateFormDropdownsAsync(model);
                return View(model);
            }
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Edit(int id)
        {
            const string sql = "SELECT * FROM THONG_BAO_CLB WHERE MaTB = @MaTB";
            var dt = await _dbHelper.ExecuteQueryAsync(sql, new[] { new SqlParameter("@MaTB", id) });
            if (dt.Rows.Count == 0) return NotFound();

            var row = dt.Rows[0];
            string? maClb = row["MaCLB"] != DBNull.Value ? row["MaCLB"].ToString() : null;
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && maClb != scopedMaClb)
            {
                return Forbid();
            }

            var vm = new AnnouncementFormViewModel
            {
                MaTB = Convert.ToInt32(row["MaTB"]),
                MaCLB = maClb,
                LoaiThongBao = row["LoaiThongBao"].ToString()!,
                TieuDe = row["TieuDe"].ToString()!,
                TomTat = row["TomTat"] != DBNull.Value ? row["TomTat"].ToString() : null,
                NoiDungChiTiet = row["NoiDungChiTiet"].ToString()!,
                ThoiGianDienRa = row["ThoiGianDienRa"] != DBNull.Value ? row["ThoiGianDienRa"].ToString() : null,
                DiaDiem = row["DiaDiem"] != DBNull.Value ? row["DiaDiem"].ToString() : null,
                LoiIchThamDu = row["LoiIchThamDu"] != DBNull.Value ? row["LoiIchThamDu"].ToString() : null,
                ThongTinLienHe = row["ThongTinLienHe"] != DBNull.Value ? row["ThongTinLienHe"].ToString() : null,
                AnhPosterUrl = row["AnhPosterUrl"] != DBNull.Value ? row["AnhPosterUrl"].ToString() : null,
                MaHDLienKet = row["MaHDLienKet"] != DBNull.Value ? row["MaHDLienKet"].ToString() : null,
                GhimTin = Convert.ToBoolean(row["GhimTin"]),
                HienThi = Convert.ToBoolean(row["HienThi"])
            };
            await PopulateFormDropdownsAsync(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Edit(AnnouncementFormViewModel model)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb))
            {
                model.MaCLB = scopedMaClb;
            }

            string? newPosterUrl = await SavePosterIfValidAsync(model.PosterFile);
            await ValidateForeignKeysAsync(model);
            if (!ModelState.IsValid)
            {
                await PopulateFormDropdownsAsync(model);
                return View(model);
            }

            string? finalPoster = newPosterUrl ?? model.AnhPosterUrl;

            try
            {
                await _dbHelper.ExecuteTransactionAsync(async (conn, tran) =>
                {
                    const string updateSql = @"
                        UPDATE THONG_BAO_CLB
                        SET MaCLB = @MaCLB,
                            LoaiThongBao = @LoaiThongBao,
                            TieuDe = @TieuDe,
                            TomTat = @TomTat,
                            NoiDungChiTiet = @NoiDungChiTiet,
                            ThoiGianDienRa = @ThoiGianDienRa,
                            DiaDiem = @DiaDiem,
                            LoiIchThamDu = @LoiIchThamDu,
                            ThongTinLienHe = @ThongTinLienHe,
                            AnhPosterUrl = @AnhPosterUrl,
                            MaHDLienKet = @MaHDLienKet,
                            GhimTin = @GhimTin,
                            HienThi = @HienThi
                        WHERE MaTB = @MaTB";

                    await using var cmd = conn.CreateCommand();
                    cmd.Transaction = tran;
                    cmd.CommandText = updateSql;
                    cmd.Parameters.Add(new SqlParameter("@MaTB", model.MaTB));
                    cmd.Parameters.Add(new SqlParameter("@MaCLB", (object?)model.MaCLB?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@LoaiThongBao", model.LoaiThongBao));
                    cmd.Parameters.Add(new SqlParameter("@TieuDe", model.TieuDe.Trim()));
                    cmd.Parameters.Add(new SqlParameter("@TomTat", (object?)model.TomTat?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@NoiDungChiTiet", model.NoiDungChiTiet.Trim()));
                    cmd.Parameters.Add(new SqlParameter("@ThoiGianDienRa", (object?)model.ThoiGianDienRa?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@DiaDiem", (object?)model.DiaDiem?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@LoiIchThamDu", (object?)model.LoiIchThamDu?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@ThongTinLienHe", (object?)model.ThongTinLienHe?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@AnhPosterUrl", (object?)finalPoster ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@MaHDLienKet", (object?)model.MaHDLienKet?.Trim() ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@GhimTin", model.GhimTin));
                    cmd.Parameters.Add(new SqlParameter("@HienThi", model.HienThi));
                    await cmd.ExecuteNonQueryAsync();

                    if (model.LoaiThongBao == "Tạm ngưng sinh hoạt" && model.SyncClubPause && !string.IsNullOrWhiteSpace(model.MaCLB))
                    {
                        await using var cmdSync = conn.CreateCommand();
                        cmdSync.Transaction = tran;
                        cmdSync.CommandText = "UPDATE CLB_DOI_NHOM SET TrangThai = N'Tạm ngưng' WHERE MaCLB = @MaCLB";
                        cmdSync.Parameters.Add(new SqlParameter("@MaCLB", model.MaCLB.Trim()));
                        await cmdSync.ExecuteNonQueryAsync();
                    }
                });

                TempData["SuccessMessage"] = "Đã cập nhật thông báo thành công.";
                return RedirectToAction(nameof(Manage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật thông báo {MaTB}", model.MaTB);
                ModelState.AddModelError("", "Không thể cập nhật thông báo.");
                await PopulateFormDropdownsAsync(model);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Delete(int id)
        {
            string? scopedMaClb = GetScopedClubId();
            var dt = await _dbHelper.ExecuteQueryAsync("SELECT MaCLB FROM THONG_BAO_CLB WHERE MaTB = @MaTB", new[] { new SqlParameter("@MaTB", id) });
            if (dt.Rows.Count == 0) return NotFound();

            string? maClb = dt.Rows[0]["MaCLB"] != DBNull.Value ? dt.Rows[0]["MaCLB"].ToString() : null;
            if (!string.IsNullOrEmpty(scopedMaClb) && maClb != scopedMaClb)
            {
                return Forbid();
            }

            await _dbHelper.ExecuteNonQueryAsync("DELETE FROM THONG_BAO_CLB WHERE MaTB = @MaTB", new[] { new SqlParameter("@MaTB", id) });
            TempData["SuccessMessage"] = "Đã xóa thông báo.";
            return RedirectToAction(nameof(Manage));
        }

        private async Task ValidateForeignKeysAsync(AnnouncementFormViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.MaCLB))
            {
                int clbExists = await _dbHelper.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB",
                    new[] { new SqlParameter("@MaCLB", model.MaCLB.Trim()) });
                if (clbExists == 0)
                {
                    ModelState.AddModelError(nameof(model.MaCLB), "CLB / Đội / Nhóm được chọn không tồn tại.");
                }
            }

            if (!string.IsNullOrWhiteSpace(model.MaHDLienKet))
            {
                int hdExists = await _dbHelper.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM HOAT_DONG WHERE MaHD = @MaHD",
                    new[] { new SqlParameter("@MaHD", model.MaHDLienKet.Trim()) });
                if (hdExists == 0)
                {
                    ModelState.AddModelError(nameof(model.MaHDLienKet), "Hoạt động liên kết không tồn tại.");
                }
            }
        }

        private async Task<string?> SavePosterIfValidAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var allowedExt = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExt.Contains(ext))
            {
                ModelState.AddModelError("PosterFile", "Chỉ chấp nhận định dạng ảnh .jpg, .jpeg, .png hoặc .webp.");
                return null;
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("PosterFile", "Dung lượng ảnh poster không được vượt quá 5MB.");
                return null;
            }

            string uploadDir = Path.Combine(_env.WebRootPath, "uploads", "announcements");
            Directory.CreateDirectory(uploadDir);
            string fileName = $"{Guid.NewGuid():N}{ext}";
            string filePath = Path.Combine(uploadDir, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/uploads/announcements/{fileName}";
        }

        private async Task PopulateClubDropdownAsync(List<SelectListItem> list)
        {
            list.Add(new SelectListItem { Value = "__DOANHOI__", Text = "Đoàn – Hội UTC2 (Thông báo chung)" });
            var dt = await _dbHelper.ExecuteQueryAsync("SELECT MaCLB, TenCLB FROM CLB_DOI_NHOM ORDER BY TenCLB");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SelectListItem { Value = row["MaCLB"].ToString(), Text = row["TenCLB"].ToString() });
            }
        }

        private async Task PopulateFormDropdownsAsync(AnnouncementFormViewModel vm)
        {
            string? scopedMaClb = GetScopedClubId();
            if (string.IsNullOrEmpty(scopedMaClb))
            {
                vm.ClubList.Add(new SelectListItem { Value = "", Text = "Đoàn – Hội UTC2 (Thông báo chung)" });
                var dtClb = await _dbHelper.ExecuteQueryAsync("SELECT MaCLB, TenCLB FROM CLB_DOI_NHOM ORDER BY TenCLB");
                foreach (DataRow r in dtClb.Rows)
                {
                    vm.ClubList.Add(new SelectListItem { Value = r["MaCLB"].ToString(), Text = r["TenCLB"].ToString() });
                }
            }
            else
            {
                var dtClb = await _dbHelper.ExecuteQueryAsync("SELECT MaCLB, TenCLB FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB", new[] { new SqlParameter("@MaCLB", scopedMaClb) });
                foreach (DataRow r in dtClb.Rows)
                {
                    vm.ClubList.Add(new SelectListItem { Value = r["MaCLB"].ToString(), Text = r["TenCLB"].ToString() });
                }
            }

            var dtHd = await _dbHelper.ExecuteQueryAsync("SELECT MaHD, TenHD FROM HOAT_DONG ORDER BY NgayBatDau DESC");
            foreach (DataRow r in dtHd.Rows)
            {
                vm.ActivityList.Add(new SelectListItem { Value = r["MaHD"].ToString(), Text = $"{r["MaHD"]} - {r["TenHD"]}" });
            }
        }

        private static AnnouncementItemViewModel MapItem(DataRow row) => new()
        {
            MaTB = Convert.ToInt32(row["MaTB"]),
            MaCLB = row["MaCLB"] != DBNull.Value ? row["MaCLB"].ToString() : null,
            TenCLB = row["TenCLB"].ToString()!,
            LoaiThongBao = row["LoaiThongBao"].ToString()!,
            TieuDe = row["TieuDe"].ToString()!,
            TomTat = row["TomTat"] != DBNull.Value ? row["TomTat"].ToString() : null,
            NoiDungChiTiet = row["NoiDungChiTiet"].ToString()!,
            ThoiGianDienRa = row["ThoiGianDienRa"] != DBNull.Value ? row["ThoiGianDienRa"].ToString() : null,
            DiaDiem = row["DiaDiem"] != DBNull.Value ? row["DiaDiem"].ToString() : null,
            LoiIchThamDu = row["LoiIchThamDu"] != DBNull.Value ? row["LoiIchThamDu"].ToString() : null,
            ThongTinLienHe = row["ThongTinLienHe"] != DBNull.Value ? row["ThongTinLienHe"].ToString() : null,
            AnhPosterUrl = row["AnhPosterUrl"] != DBNull.Value ? row["AnhPosterUrl"].ToString() : null,
            MaHDLienKet = row["MaHDLienKet"] != DBNull.Value ? row["MaHDLienKet"].ToString() : null,
            GhimTin = Convert.ToBoolean(row["GhimTin"]),
            HienThi = Convert.ToBoolean(row["HienThi"]),
            NgayDang = Convert.ToDateTime(row["NgayDang"]),
            NguoiDang = row["NguoiDang"] != DBNull.Value ? row["NguoiDang"].ToString() : null
        };

        private string? GetScopedClubId()
        {
            if (User.IsInRole("CHU_NHIEM"))
            {
                string? maClb = User.FindFirst("MaCLB")?.Value;
                return string.IsNullOrWhiteSpace(maClb) ? "__NONE__" : maClb.Trim();
            }
            return null;
        }
    }
}
