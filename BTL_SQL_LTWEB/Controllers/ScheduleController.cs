using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.Entities;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    /// <summary>
    /// Controller phụ trách phân hệ Quản lý Lịch sinh hoạt định kỳ (LICH_SINH_HOAT)
    /// Tích hợp View SQL v_LichSinhHoatToanTruong để hiển thị thời khóa biểu tuần toàn trường.
    /// </summary>
    public class ScheduleController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<ScheduleController> _logger;

        private static readonly string[] DaysOfWeekList = new[]
        {
            "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ nhật"
        };

        public ScheduleController(IDbHelper dbHelper, ILogger<ScheduleController> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: Schedule
        public async Task<IActionResult> Index(string? clubFilter, string? dayFilter, string viewMode = "timetable")
        {
            var viewModel = new ScheduleIndexViewModel
            {
                ClubFilter = string.IsNullOrWhiteSpace(clubFilter) ? null : clubFilter.Trim(),
                DayFilter = string.IsNullOrWhiteSpace(dayFilter) ? null : dayFilter.Trim(),
                ViewMode = viewMode?.ToLower() == "list" ? "list" : "timetable"
            };

            try
            {
                // 1. Tải danh sách thời khóa biểu từ View SQL v_LichSinhHoatToanTruong
                string query = @"
                    SELECT 
                        ThuTrongTuan,
                        ThoiGianBatDau,
                        ThoiGianKetThuc,
                        DiaDiem,
                        MaCLB,
                        TenCLB,
                        PhanLoai,
                        CanBoPhuTrach,
                        SDTCanBo
                    FROM v_LichSinhHoatToanTruong
                    WHERE (@ClubFilter IS NULL OR MaCLB = @ClubFilter)
                      AND (@DayFilter IS NULL OR ThuTrongTuan = @DayFilter)
                    ORDER BY 
                        CASE ThuTrongTuan
                            WHEN N'Thứ 2' THEN 2
                            WHEN N'Thứ 3' THEN 3
                            WHEN N'Thứ 4' THEN 4
                            WHEN N'Thứ 5' THEN 5
                            WHEN N'Thứ 6' THEN 6
                            WHEN N'Thứ 7' THEN 7
                            WHEN N'Chủ nhật' THEN 8
                            ELSE 9
                        END,
                        ThoiGianBatDau ASC";

                var parameters = new[]
                {
                    new SqlParameter("@ClubFilter", (object?)viewModel.ClubFilter ?? DBNull.Value),
                    new SqlParameter("@DayFilter", (object?)viewModel.DayFilter ?? DBNull.Value)
                };

                var dt = await _dbHelper.ExecuteQueryAsync(query, parameters);
                foreach (DataRow row in dt.Rows)
                {
                    viewModel.Schedules.Add(new ScheduleWeeklyViewModel
                    {
                        ThuTrongTuan = row["ThuTrongTuan"].ToString() ?? string.Empty,
                        ThoiGianBatDau = row["ThoiGianBatDau"] != DBNull.Value ? (TimeSpan)row["ThoiGianBatDau"] : TimeSpan.Zero,
                        ThoiGianKetThuc = row["ThoiGianKetThuc"] != DBNull.Value ? (TimeSpan)row["ThoiGianKetThuc"] : TimeSpan.Zero,
                        DiaDiem = row["DiaDiem"].ToString() ?? string.Empty,
                        MaCLB = row["MaCLB"].ToString() ?? string.Empty,
                        TenCLB = row["TenCLB"].ToString() ?? string.Empty,
                        PhanLoai = row["PhanLoai"].ToString() ?? string.Empty,
                        CanBoPhuTrach = row["CanBoPhuTrach"].ToString() ?? string.Empty,
                        SDTCanBo = row["SDTCanBo"] != DBNull.Value ? row["SDTCanBo"].ToString() : null
                    });
                }

                // 2. Tải danh mục CLB và Thứ phục vụ các bộ lọc giao diện
                viewModel.ClubList = await LoadClubSelectListAsync();
                viewModel.DaysOfWeek = DaysOfWeekList.Select(d => new SelectListItem
                {
                    Value = d,
                    Text = d,
                    Selected = (d == viewModel.DayFilter)
                }).ToList();
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải thời khóa biểu lịch sinh hoạt tuần");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải thời khóa biểu lịch sinh hoạt tuần");
                TempData["ErrorMessage"] = "Không thể tải thời khóa biểu lịch sinh hoạt. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // GET: Schedule/Create
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Create(string? maClb, string? thu)
        {
            string? scopedMaClb = GetScopedClubId();
            var viewModel = new ScheduleFormViewModel
            {
                MaCLB = !string.IsNullOrEmpty(scopedMaClb) ? scopedMaClb : (maClb ?? string.Empty),
                ThuTrongTuan = !string.IsNullOrEmpty(thu) && DaysOfWeekList.Contains(thu) ? thu : "Thứ 2",
                ThoiGianBatDau = new TimeSpan(18, 0, 0),
                ThoiGianKetThuc = new TimeSpan(20, 30, 0),
                DiaDiem = "Sảnh E"
            };

            await PopulateFormOptionsAsync(viewModel);
            return View(viewModel);
        }

        // POST: Schedule/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Create(ScheduleFormViewModel model)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !string.Equals(model.MaCLB?.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                await PopulateFormOptionsAsync(model);
                return View(model);
            }

            try
            {
                // Kiểm tra trùng khóa chính (MaCLB, ThuTrongTuan, ThoiGianBatDau)
                string checkQuery = @"
                    SELECT COUNT(1) 
                    FROM LICH_SINH_HOAT 
                    WHERE MaCLB = @MaCLB AND ThuTrongTuan = @ThuTrongTuan AND ThoiGianBatDau = @ThoiGianBatDau";

                var checkParams = new[]
                {
                    new SqlParameter("@MaCLB", model.MaCLB),
                    new SqlParameter("@ThuTrongTuan", model.ThuTrongTuan),
                    new SqlParameter("@ThoiGianBatDau", model.ThoiGianBatDau)
                };

                int exists = await _dbHelper.ExecuteScalarAsync<int>(checkQuery, checkParams);
                if (exists > 0)
                {
                    ModelState.AddModelError("", $"CLB này đã có lịch sinh hoạt vào {model.ThuTrongTuan} lúc {model.ThoiGianBatDau:hh\\:mm}. Vui lòng chọn khung giờ khác.");
                    await PopulateFormOptionsAsync(model);
                    return View(model);
                }

                // Kiểm tra xung đột phòng/địa điểm sinh hoạt trong cùng khung giờ
                string conflictQuery = @"
                    SELECT TOP 1 clb.TenCLB
                    FROM LICH_SINH_HOAT lsh
                    JOIN CLB_DOI_NHOM clb ON lsh.MaCLB = clb.MaCLB
                    WHERE lsh.ThuTrongTuan = @ThuTrongTuan
                      AND lsh.DiaDiem = @DiaDiem
                      AND NOT (lsh.ThoiGianKetThuc <= @ThoiGianBatDau OR lsh.ThoiGianBatDau >= @ThoiGianKetThuc)";

                var conflictParams = new[]
                {
                    new SqlParameter("@ThuTrongTuan", model.ThuTrongTuan),
                    new SqlParameter("@DiaDiem", model.DiaDiem.Trim()),
                    new SqlParameter("@ThoiGianBatDau", model.ThoiGianBatDau),
                    new SqlParameter("@ThoiGianKetThuc", model.ThoiGianKetThuc)
                };

                var conflictClub = await _dbHelper.ExecuteScalarAsync<string>(conflictQuery, conflictParams);
                if (!string.IsNullOrEmpty(conflictClub))
                {
                    ModelState.AddModelError(nameof(model.DiaDiem), $"Địa điểm '{model.DiaDiem}' đã được '{conflictClub}' đăng ký sử dụng trong khoảng thời gian này!");
                    await PopulateFormOptionsAsync(model);
                    return View(model);
                }

                string? eventConflictMessage = await FindEventLocationConflictAsync(model.DiaDiem, model.ThuTrongTuan);
                if (!string.IsNullOrEmpty(eventConflictMessage))
                {
                    ModelState.AddModelError(nameof(model.DiaDiem), eventConflictMessage);
                    await PopulateFormOptionsAsync(model);
                    return View(model);
                }

                // Thực thi INSERT vào bảng LICH_SINH_HOAT
                string insertQuery = @"
                    INSERT INTO LICH_SINH_HOAT (MaCLB, ThuTrongTuan, ThoiGianBatDau, ThoiGianKetThuc, DiaDiem)
                    VALUES (@MaCLB, @ThuTrongTuan, @ThoiGianBatDau, @ThoiGianKetThuc, @DiaDiem)";

                var insertParams = new[]
                {
                    new SqlParameter("@MaCLB", model.MaCLB),
                    new SqlParameter("@ThuTrongTuan", model.ThuTrongTuan),
                    new SqlParameter("@ThoiGianBatDau", model.ThoiGianBatDau),
                    new SqlParameter("@ThoiGianKetThuc", model.ThoiGianKetThuc),
                    new SqlParameter("@DiaDiem", model.DiaDiem.Trim())
                };

                await _dbHelper.ExecuteNonQueryAsync(insertQuery, insertParams);

                TempData["SuccessMessage"] = $"Thêm lịch sinh hoạt ({model.ThuTrongTuan}, {model.ThoiGianBatDau:hh\\:mm} - {model.ThoiGianKetThuc:hh\\:mm}) thành công!";
                return RedirectToAction(nameof(Index), new { clubFilter = model.MaCLB });
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi thêm lịch sinh hoạt");
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi thêm lịch sinh hoạt");
                ModelState.AddModelError("", "Đã xảy ra lỗi hệ thống khi thêm lịch sinh hoạt. Vui lòng liên hệ quản trị viên.");
            }

            await PopulateFormOptionsAsync(model);
            return View(model);
        }

        // GET: Schedule/Edit
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Edit(string maClb, string thuTrongTuan, string batDau)
        {
            if (string.IsNullOrWhiteSpace(maClb) || string.IsNullOrWhiteSpace(thuTrongTuan) || string.IsNullOrWhiteSpace(batDau))
            {
                TempData["ErrorMessage"] = "Thông tin xác định lịch sinh hoạt không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !string.Equals(maClb.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            if (!TimeSpan.TryParse(batDau, out var startTime))
            {
                TempData["ErrorMessage"] = "Định dạng thời gian bắt đầu không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                string query = @"
                    SELECT MaCLB, ThuTrongTuan, ThoiGianBatDau, ThoiGianKetThuc, DiaDiem
                    FROM LICH_SINH_HOAT
                    WHERE MaCLB = @MaCLB AND ThuTrongTuan = @ThuTrongTuan AND ThoiGianBatDau = @ThoiGianBatDau";

                var parameters = new[]
                {
                    new SqlParameter("@MaCLB", maClb),
                    new SqlParameter("@ThuTrongTuan", thuTrongTuan),
                    new SqlParameter("@ThoiGianBatDau", startTime)
                };

                var dt = await _dbHelper.ExecuteQueryAsync(query, parameters);
                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy lịch sinh hoạt cần chỉnh sửa.";
                    return RedirectToAction(nameof(Index));
                }

                var row = dt.Rows[0];
                var model = new ScheduleFormViewModel
                {
                    IsEdit = true,
                    MaCLB = row["MaCLB"].ToString()!,
                    ThuTrongTuan = row["ThuTrongTuan"].ToString()!,
                    ThoiGianBatDau = (TimeSpan)row["ThoiGianBatDau"],
                    ThoiGianKetThuc = (TimeSpan)row["ThoiGianKetThuc"],
                    DiaDiem = row["DiaDiem"].ToString()!,
                    OriginalMaCLB = maClb,
                    OriginalThuTrongTuan = thuTrongTuan,
                    OriginalThoiGianBatDau = startTime.ToString(@"hh\:mm\:ss")
                };

                await PopulateFormOptionsAsync(model);
                return View(model);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi lấy thông tin lịch sinh hoạt để chỉnh sửa");
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thông tin lịch sinh hoạt để chỉnh sửa");
                TempData["ErrorMessage"] = "Lỗi hệ thống khi tải lịch sinh hoạt. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Schedule/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Edit(ScheduleFormViewModel model)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb)
                && (!string.Equals(model.OriginalMaCLB?.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase)
                    || !string.Equals(model.MaCLB?.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase)))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                await PopulateFormOptionsAsync(model);
                return View(model);
            }

            if (!TimeSpan.TryParse(model.OriginalThoiGianBatDau, out var originalStartTime))
            {
                ModelState.AddModelError("", "Dữ liệu thời gian ban đầu không hợp lệ.");
                await PopulateFormOptionsAsync(model);
                return View(model);
            }

            try
            {
                // Nếu người dùng thay đổi một trong các thuộc tính khóa chính: MaCLB, ThuTrongTuan, ThoiGianBatDau
                bool isKeyChanged = (model.MaCLB != model.OriginalMaCLB) ||
                                    (model.ThuTrongTuan != model.OriginalThuTrongTuan) ||
                                    (model.ThoiGianBatDau != originalStartTime);

                if (isKeyChanged)
                {
                    string checkQuery = @"
                        SELECT COUNT(1) 
                        FROM LICH_SINH_HOAT 
                        WHERE MaCLB = @MaCLB AND ThuTrongTuan = @ThuTrongTuan AND ThoiGianBatDau = @ThoiGianBatDau";

                    var checkParams = new[]
                    {
                        new SqlParameter("@MaCLB", model.MaCLB),
                        new SqlParameter("@ThuTrongTuan", model.ThuTrongTuan),
                        new SqlParameter("@ThoiGianBatDau", model.ThoiGianBatDau)
                    };

                    int exists = await _dbHelper.ExecuteScalarAsync<int>(checkQuery, checkParams);
                    if (exists > 0)
                    {
                        ModelState.AddModelError("", $"CLB đã có một lịch sinh hoạt khác vào {model.ThuTrongTuan} lúc {model.ThoiGianBatDau:hh\\:mm}. Vui lòng chọn khung giờ khác.");
                        await PopulateFormOptionsAsync(model);
                        return View(model);
                    }
                }

                // Kiểm tra xung đột phòng/địa điểm sinh hoạt (ngoại trừ chính lịch đang sửa)
                string conflictQuery = @"
                    SELECT TOP 1 clb.TenCLB
                    FROM LICH_SINH_HOAT lsh
                    JOIN CLB_DOI_NHOM clb ON lsh.MaCLB = clb.MaCLB
                    WHERE lsh.ThuTrongTuan = @ThuTrongTuan
                      AND lsh.DiaDiem = @DiaDiem
                      AND NOT (lsh.MaCLB = @OriginalMaCLB AND lsh.ThuTrongTuan = @OriginalThu AND lsh.ThoiGianBatDau = @OriginalBatDau)
                      AND NOT (lsh.ThoiGianKetThuc <= @ThoiGianBatDau OR lsh.ThoiGianBatDau >= @ThoiGianKetThuc)";

                var conflictParams = new[]
                {
                    new SqlParameter("@ThuTrongTuan", model.ThuTrongTuan),
                    new SqlParameter("@DiaDiem", model.DiaDiem.Trim()),
                    new SqlParameter("@OriginalMaCLB", model.OriginalMaCLB),
                    new SqlParameter("@OriginalThu", model.OriginalThuTrongTuan),
                    new SqlParameter("@OriginalBatDau", originalStartTime),
                    new SqlParameter("@ThoiGianBatDau", model.ThoiGianBatDau),
                    new SqlParameter("@ThoiGianKetThuc", model.ThoiGianKetThuc)
                };

                var conflictClub = await _dbHelper.ExecuteScalarAsync<string>(conflictQuery, conflictParams);
                if (!string.IsNullOrEmpty(conflictClub))
                {
                    ModelState.AddModelError(nameof(model.DiaDiem), $"Địa điểm '{model.DiaDiem}' đã được '{conflictClub}' đăng ký sử dụng trong khoảng thời gian này!");
                    await PopulateFormOptionsAsync(model);
                    return View(model);
                }

                string? eventConflictMessage = await FindEventLocationConflictAsync(model.DiaDiem, model.ThuTrongTuan);
                if (!string.IsNullOrEmpty(eventConflictMessage))
                {
                    ModelState.AddModelError(nameof(model.DiaDiem), eventConflictMessage);
                    await PopulateFormOptionsAsync(model);
                    return View(model);
                }

                // Thực thi UPDATE
                string updateQuery = @"
                    UPDATE LICH_SINH_HOAT
                    SET MaCLB = @MaCLB,
                        ThuTrongTuan = @ThuTrongTuan,
                        ThoiGianBatDau = @ThoiGianBatDau,
                        ThoiGianKetThuc = @ThoiGianKetThuc,
                        DiaDiem = @DiaDiem
                    WHERE MaCLB = @OriginalMaCLB
                      AND ThuTrongTuan = @OriginalThuTrongTuan
                      AND ThoiGianBatDau = @OriginalThoiGianBatDau";

                var updateParams = new[]
                {
                    new SqlParameter("@MaCLB", model.MaCLB),
                    new SqlParameter("@ThuTrongTuan", model.ThuTrongTuan),
                    new SqlParameter("@ThoiGianBatDau", model.ThoiGianBatDau),
                    new SqlParameter("@ThoiGianKetThuc", model.ThoiGianKetThuc),
                    new SqlParameter("@DiaDiem", model.DiaDiem.Trim()),
                    new SqlParameter("@OriginalMaCLB", model.OriginalMaCLB),
                    new SqlParameter("@OriginalThuTrongTuan", model.OriginalThuTrongTuan),
                    new SqlParameter("@OriginalThoiGianBatDau", originalStartTime)
                };

                int rowsAffected = await _dbHelper.ExecuteNonQueryAsync(updateQuery, updateParams);
                if (rowsAffected > 0)
                {
                    TempData["SuccessMessage"] = $"Cập nhật lịch sinh hoạt ({model.ThuTrongTuan}, {model.ThoiGianBatDau:hh\\:mm}) thành công!";
                    return RedirectToAction(nameof(Index), new { clubFilter = model.MaCLB });
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy lịch sinh hoạt tương ứng để cập nhật.";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi cập nhật lịch sinh hoạt");
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi cập nhật lịch sinh hoạt");
                ModelState.AddModelError("", "Đã xảy ra lỗi hệ thống khi cập nhật lịch sinh hoạt. Vui lòng liên hệ quản trị viên.");
            }

            await PopulateFormOptionsAsync(model);
            return View(model);
        }

        // POST: Schedule/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Delete(string maClb, string thuTrongTuan, string batDau)
        {
            if (string.IsNullOrWhiteSpace(maClb) || string.IsNullOrWhiteSpace(thuTrongTuan) || string.IsNullOrWhiteSpace(batDau))
            {
                TempData["ErrorMessage"] = "Dữ liệu xác định lịch sinh hoạt cần xóa không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !string.Equals(maClb.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            if (!TimeSpan.TryParse(batDau, out var startTime))
            {
                TempData["ErrorMessage"] = "Định dạng thời gian bắt đầu không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                string deleteQuery = @"
                    DELETE FROM LICH_SINH_HOAT
                    WHERE MaCLB = @MaCLB AND ThuTrongTuan = @ThuTrongTuan AND ThoiGianBatDau = @ThoiGianBatDau";

                var parameters = new[]
                {
                    new SqlParameter("@MaCLB", maClb),
                    new SqlParameter("@ThuTrongTuan", thuTrongTuan),
                    new SqlParameter("@ThoiGianBatDau", startTime)
                };

                int rowsAffected = await _dbHelper.ExecuteNonQueryAsync(deleteQuery, parameters);
                if (rowsAffected > 0)
                {
                    TempData["SuccessMessage"] = $"Đã xóa lịch sinh hoạt {thuTrongTuan} lúc {startTime:hh\\:mm} thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy lịch sinh hoạt tương ứng để xóa (có thể đã bị xóa trước đó).";
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi xóa lịch sinh hoạt");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi xóa lịch sinh hoạt");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi xóa lịch sinh hoạt. Vui lòng liên hệ quản trị viên.";
            }

            return RedirectToAction(nameof(Index));
        }

        // --- CÁC HÀM TRỢ GIÚP DỮ LIỆU ---

        private async Task<string?> FindEventLocationConflictAsync(string diaDiem, string thuTrongTuan)
        {
            if (string.IsNullOrWhiteSpace(diaDiem) || string.IsNullOrWhiteSpace(thuTrongTuan))
            {
                return null;
            }

            DayOfWeek? targetDay = thuTrongTuan.Trim() switch
            {
                "Thứ 2" => DayOfWeek.Monday,
                "Thứ 3" => DayOfWeek.Tuesday,
                "Thứ 4" => DayOfWeek.Wednesday,
                "Thứ 5" => DayOfWeek.Thursday,
                "Thứ 6" => DayOfWeek.Friday,
                "Thứ 7" => DayOfWeek.Saturday,
                "Chủ nhật" => DayOfWeek.Sunday,
                _ => null
            };

            if (!targetDay.HasValue)
            {
                return null;
            }

            const string sql = @"
                SELECT TenHD, NgayBatDau, NgayKetThuc
                FROM HOAT_DONG
                WHERE TrangThai IN (N'Sắp diễn ra', N'Đang diễn ra')
                  AND LOWER(LTRIM(RTRIM(ISNULL(DiaDiem, N'')))) = LOWER(@DiaDiem)";

            var dt = await _dbHelper.ExecuteQueryAsync(sql, new[] { new SqlParameter("@DiaDiem", diaDiem.Trim()) });
            foreach (DataRow row in dt.Rows)
            {
                DateTime startDate = Convert.ToDateTime(row["NgayBatDau"]).Date;
                DateTime endDate = Convert.ToDateTime(row["NgayKetThuc"]).Date;
                DateTime checkLimit = endDate < startDate.AddDays(6) ? endDate : startDate.AddDays(6);

                for (DateTime d = startDate; d <= checkLimit; d = d.AddDays(1))
                {
                    if (d.DayOfWeek == targetDay.Value)
                    {
                        string tenHd = row["TenHD"].ToString()!;
                        return $"Địa điểm '{diaDiem.Trim()}' trùng với sự kiện '{tenHd}' ({startDate:dd/MM/yyyy} - {endDate:dd/MM/yyyy}).";
                    }
                }
            }

            return null;
        }

        private string? GetScopedClubId()
        {
            if (User.IsInRole("CHU_NHIEM"))
            {
                string? maClb = User.FindFirst("MaCLB")?.Value;
                return string.IsNullOrWhiteSpace(maClb) ? "__NONE__" : maClb.Trim();
            }
            return null;
        }

        private async Task PopulateFormOptionsAsync(ScheduleFormViewModel model)
        {
            model.ClubList = await LoadClubSelectListAsync(GetScopedClubId());
            model.DaysOfWeek = DaysOfWeekList.Select(d => new SelectListItem
            {
                Value = d,
                Text = d,
                Selected = (d == model.ThuTrongTuan)
            }).ToList();
        }

        private async Task<List<SelectListItem>> LoadClubSelectListAsync(string? scopedMaClb = null)
        {
            var list = new List<SelectListItem>();
            try
            {
                string query = @"
                    SELECT MaCLB, TenCLB, PhanLoai
                    FROM CLB_DOI_NHOM
                    WHERE (@ScopedMaCLB IS NULL OR MaCLB = @ScopedMaCLB)
                    ORDER BY PhanLoai, TenCLB";
                var dt = await _dbHelper.ExecuteQueryAsync(query, new[]
                {
                    new SqlParameter("@ScopedMaCLB", (object?)scopedMaClb ?? DBNull.Value)
                });
                foreach (DataRow row in dt.Rows)
                {
                    string ma = row["MaCLB"].ToString()!;
                    string ten = row["TenCLB"].ToString()!;
                    string loai = row["PhanLoai"].ToString()!;
                    list.Add(new SelectListItem
                    {
                        Value = ma,
                        Text = $"[{loai}] {ten} ({ma})"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách CLB");
            }
            return list;
        }
    }
}
