using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    /// <summary>
    /// Controller phụ trách phân hệ Điểm danh Sự kiện (DIEM_DANH, sp_GhiNhanDiemDanh)
    /// </summary>
    [Authorize(Roles = "ADMIN,CHU_NHIEM")]
    public class AttendanceController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<AttendanceController> _logger;

        public AttendanceController(IDbHelper dbHelper, ILogger<AttendanceController> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: Attendance
        public async Task<IActionResult> Index(string? maHoatDong, DateTime? ngayDiemDanh)
        {
            var viewModel = new AttendanceViewModel();

            try
            {
                // B4: Gọi sp_CapNhatTrangThaiHoatDong khi mở Attendance/Index
                await _dbHelper.ExecuteStoredProcedureNonQueryAsync("sp_CapNhatTrangThaiHoatDong");

                string? scopedMaClb = GetScopedClubId();

                // 1. Tải danh sách các hoạt động đã được phê duyệt (Data Scoping theo MaCLB nếu là CHU_NHIEM)
                // Kèm CanQuyetToan để hiển thị nhãn "Chờ quyết toán"
                string hdListQuery = @"
                    SELECT hd.MaHD, hd.TenHD, hd.NgayBatDau, hd.NgayKetThuc, hd.TrangThai,
                           CASE 
                               WHEN hd.TrangThai = N'Đang diễn ra' AND CAST(GETDATE() AS DATE) > hd.NgayKetThuc AND hd.NganSachThucTe IS NULL 
                               THEN 1 ELSE 0 
                           END AS CanQuyetToan
                    FROM HOAT_DONG hd
                    WHERE hd.TrangThai IN (N'Đã duyệt', N'Sắp diễn ra', N'Đang diễn ra', N'Đã hoàn thành')
                      AND (@ScopedMaCLB IS NULL OR EXISTS (
                          SELECT 1 FROM TO_CHUC tc_scope
                          WHERE tc_scope.MaHD = hd.MaHD AND tc_scope.MaCLB = @ScopedMaCLB
                      ))
                    ORDER BY hd.NgayBatDau DESC";

                var hdDt = await _dbHelper.ExecuteQueryAsync(hdListQuery, new[]
                {
                    new SqlParameter("@ScopedMaCLB", (object?)scopedMaClb ?? DBNull.Value)
                });
                viewModel.ActivityList = hdDt.Rows.Cast<DataRow>().Select(r => 
                {
                    string statusText = Convert.ToInt32(r["CanQuyetToan"]) == 1 ? "Chờ quyết toán" : r["TrangThai"].ToString()!;
                    return new SelectListItem
                    {
                        Value = r["MaHD"].ToString(),
                        Text = $"{r["TenHD"]} [{Convert.ToDateTime(r["NgayBatDau"]):dd/MM/yyyy} - {Convert.ToDateTime(r["NgayKetThuc"]):dd/MM/yyyy}] ({statusText})"
                    };
                }).ToList();

                // Nếu CHU_NHIEM truyền maHoatDong không thuộc CLB mình -> từ chối
                if (!string.IsNullOrWhiteSpace(maHoatDong) && !string.IsNullOrEmpty(scopedMaClb))
                {
                    bool allowed = viewModel.ActivityList.Any(x => string.Equals(x.Value, maHoatDong.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (!allowed)
                    {
                        return Forbid();
                    }
                }

                // Nếu chưa chọn hoạt động, mặc định lấy hoạt động đầu tiên
                if (string.IsNullOrWhiteSpace(maHoatDong) && viewModel.ActivityList.Count > 0)
                {
                    maHoatDong = viewModel.ActivityList[0].Value;
                }

                if (!string.IsNullOrWhiteSpace(maHoatDong))
                {
                    viewModel.MaHoatDong = maHoatDong.Trim();

                    // 2. Lấy thông tin chi tiết của hoạt động được chọn
                    string hdDetailQuery = @"
                        SELECT hd.MaHD, hd.TenHD, hd.LoaiHD, hd.DiaDiem, hd.NgayBatDau, hd.NgayKetThuc,
                               lead_clb.TenCLB AS DonViChuTri
                        FROM HOAT_DONG hd
                        LEFT JOIN (
                            SELECT tc.MaHD, MIN(c.TenCLB) AS TenCLB
                            FROM TO_CHUC tc
                            JOIN CLB_DOI_NHOM c ON tc.MaCLB = c.MaCLB
                            GROUP BY tc.MaHD
                        ) lead_clb ON hd.MaHD = lead_clb.MaHD
                        WHERE hd.MaHD = @MaHD";

                    var hdParam = new[] { new SqlParameter("@MaHD", viewModel.MaHoatDong) };
                    var detailDt = await _dbHelper.ExecuteQueryAsync(hdDetailQuery, hdParam);

                    if (detailDt.Rows.Count > 0)
                    {
                        var row = detailDt.Rows[0];
                        viewModel.TenHoatDong = row["TenHD"].ToString()!;
                        viewModel.LoaiHD = row["LoaiHD"] != DBNull.Value ? row["LoaiHD"].ToString() : "Chưa phân loại";
                        viewModel.DiaDiem = row["DiaDiem"] != DBNull.Value ? row["DiaDiem"].ToString() : "Chưa xác định";
                        viewModel.DonViChuTri = row["DonViChuTri"] != DBNull.Value ? row["DonViChuTri"].ToString() : "Chưa phân công";
                        viewModel.NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]);
                        viewModel.NgayKetThuc = Convert.ToDateTime(row["NgayKetThuc"]);

                        // Khởi tạo danh sách các ngày diễn ra sự kiện (EventDates)
                        viewModel.EventDates = new List<DateTime>();
                        for (var d = viewModel.NgayBatDau.Value.Date; d <= viewModel.NgayKetThuc.Value.Date; d = d.AddDays(1))
                        {
                            viewModel.EventDates.Add(d);
                        }
                        if (viewModel.EventDates.Count == 0)
                        {
                            viewModel.EventDates.Add(viewModel.NgayBatDau.Value.Date);
                        }

                        // Xác định ngày điểm danh hợp lệ
                        if (ngayDiemDanh.HasValue && viewModel.EventDates.Any(d => d.Date == ngayDiemDanh.Value.Date))
                        {
                            viewModel.NgayDiemDanh = ngayDiemDanh.Value.Date;
                        }
                        else
                        {
                            DateTime today = DateTime.Today;
                            if (viewModel.EventDates.Any(d => d.Date == today))
                            {
                                viewModel.NgayDiemDanh = today;
                            }
                            else
                            {
                                viewModel.NgayDiemDanh = viewModel.EventDates[0];
                            }
                        }

                        // Tính toán PreviousDate và NextDate dựa trên ngày đang được chọn
                        int currentIndex = viewModel.EventDates.FindIndex(d => d.Date == viewModel.NgayDiemDanh.Date);
                        viewModel.PreviousDate = (currentIndex > 0) ? viewModel.EventDates[currentIndex - 1] : null;
                        viewModel.NextDate = (currentIndex >= 0 && currentIndex < viewModel.EventDates.Count - 1) ? viewModel.EventDates[currentIndex + 1] : null;

                        // Truy vấn các ngày đã có dữ liệu điểm danh trong DIEM_DANH để gắn nhãn trạng thái
                        string attendedDatesQuery = "SELECT DISTINCT NgayDiemDanh FROM DIEM_DANH WHERE MaHD = @MaHD";
                        var attendedDatesDt = await _dbHelper.ExecuteQueryAsync(attendedDatesQuery, new[] { new SqlParameter("@MaHD", viewModel.MaHoatDong) });
                        var attendedDateSet = new HashSet<DateTime>(
                            attendedDatesDt.Rows.Cast<DataRow>().Select(r => Convert.ToDateTime(r["NgayDiemDanh"]).Date)
                        );

                        // Kiểm tra số lượng bản ghi DIEM_DANH thực tế của ngày này để thiết lập cờ DaDiemDanh
                        string countAttendanceQuery = "SELECT COUNT(*) FROM DIEM_DANH WHERE MaHD = @MaHD AND NgayDiemDanh = @NgayDiemDanh";
                        var countParams = new[]
                        {
                            new SqlParameter("@MaHD", viewModel.MaHoatDong),
                            new SqlParameter("@NgayDiemDanh", viewModel.NgayDiemDanh.Date)
                        };
                        int countAttendance = await _dbHelper.ExecuteScalarAsync<int>(countAttendanceQuery, countParams);
                        viewModel.DaDiemDanh = countAttendance > 0;

                        // Tạo danh sách SelectListItem cho Dropdown ngày thông minh
                        var dateItems = new List<SelectListItem>();
                        for (int i = 0; i < viewModel.EventDates.Count; i++)
                        {
                            var date = viewModel.EventDates[i];
                            bool hasData = attendedDateSet.Contains(date.Date);
                            string statusText = hasData ? "✓ Đã điểm danh" : "✕ Chưa có dữ liệu";
                            string text = $"Ngày {i + 1} ({date:dd/MM/yyyy}) - {statusText}";
                            dateItems.Add(new SelectListItem
                            {
                                Value = date.ToString("yyyy-MM-dd"),
                                Text = text,
                                Selected = date.Date == viewModel.NgayDiemDanh.Date
                            });
                        }
                        viewModel.DanhSachNgayDiemDanh = new SelectList(dateItems, "Value", "Text", viewModel.NgayDiemDanh.ToString("yyyy-MM-dd"));

                        // 3. Tải danh sách sinh viên tham gia kèm trạng thái điểm danh ngày này
                        // Sửa lỗi cú pháp SQL: dùng CTE rõ ràng để WHERE không đứng trước LEFT JOIN
                        // TUYỆT ĐỐI KHÔNG fallback về 'Có mặt' nếu bản ghi dd chưa tồn tại (NULL)
                        string svQuery = @"
                            WITH DanhSachSV AS (
                                SELECT DISTINCT tg.MaSV 
                                FROM THAM_GIA tg 
                                JOIN TO_CHUC tc ON tg.MaCLB = tc.MaCLB 
                                WHERE tc.MaHD = @MaHD AND tg.TrangThaiHoatDong = N'Đang tham gia'
                                UNION
                                SELECT dd2.MaSV 
                                FROM DIEM_DANH dd2 
                                WHERE dd2.MaHD = @MaHD
                            )
                            SELECT 
                                sv.MaSV, 
                                sv.HoTenSV, 
                                sv.MaLop, 
                                sv.Phai,
                                dd.TrangThaiDiemDanh AS TrangThaiDiemDanh,
                                ISNULL(dd.VaiTroSuKien, N'Thành viên tham gia') AS VaiTroSuKien
                            FROM DanhSachSV dssv
                            JOIN SINH_VIEN sv ON dssv.MaSV = sv.MaSV
                            LEFT JOIN DIEM_DANH dd ON dd.MaSV = sv.MaSV AND dd.MaHD = @MaHD AND dd.NgayDiemDanh = @NgayDiemDanh
                            ORDER BY sv.HoTenSV";

                        var svParams = new[]
                        {
                            new SqlParameter("@MaHD", viewModel.MaHoatDong),
                            new SqlParameter("@NgayDiemDanh", viewModel.NgayDiemDanh)
                        };

                        var svDt = await _dbHelper.ExecuteQueryAsync(svQuery, svParams);

                        // B2: Bỏ nhánh fallback "TOP 30 sinh viên bất kỳ", danh sách rỗng thì hiển thị rỗng

                        foreach (DataRow r in svDt.Rows)
                        {
                            viewModel.DanhSachSinhVien.Add(new AttendanceRecordItemViewModel
                            {
                                MaSV = r["MaSV"].ToString()!,
                                HoTen = r["HoTenSV"].ToString()!,
                                MaLop = r["MaLop"] != DBNull.Value ? r["MaLop"].ToString() : "",
                                Phai = r["Phai"] != DBNull.Value ? r["Phai"].ToString() : "",
                                TrangThaiDiemDanh = (r["TrangThaiDiemDanh"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["TrangThaiDiemDanh"].ToString()))
                                    ? r["TrangThaiDiemDanh"].ToString()!.Trim()
                                    : string.Empty,
                                VaiTroSuKien = r["VaiTroSuKien"] != DBNull.Value ? r["VaiTroSuKien"].ToString()! : "Thành viên tham gia"
                            });
                        }

                        // Tính toán các chỉ số thống kê chi tiết
                        viewModel.TongSinhVien = viewModel.DanhSachSinhVien.Count;
                        if (viewModel.DaDiemDanh)
                        {
                            viewModel.CoMat = viewModel.DanhSachSinhVien.Count(x => x.TrangThaiDiemDanh == "Có mặt");
                            viewModel.CoPhep = viewModel.DanhSachSinhVien.Count(x => x.TrangThaiDiemDanh == "Có phép");
                            viewModel.VangMat = viewModel.DanhSachSinhVien.Count(x => x.TrangThaiDiemDanh == "Vắng mặt" || x.TrangThaiDiemDanh == "Vắng");
                            viewModel.DaDiemDanhCount = viewModel.DanhSachSinhVien.Count(x => !string.IsNullOrEmpty(x.TrangThaiDiemDanh));
                        }
                        else
                        {
                            viewModel.CoMat = 0;
                            viewModel.CoPhep = 0;
                            viewModel.VangMat = 0;
                            viewModel.DaDiemDanhCount = 0;
                        }
                    }
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải dữ liệu trang điểm danh");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải dữ liệu trang điểm danh");
                TempData["ErrorMessage"] = "Không thể tải dữ liệu điểm danh. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // POST: Attendance/Record
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Record(AttendanceViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.MaHoatDong))
            {
                TempData["ErrorMessage"] = "Vui lòng chọn hoạt động sự kiện để điểm danh.";
                return RedirectToAction(nameof(Index));
            }

            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb))
            {
                int ownCount = await _dbHelper.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM TO_CHUC WHERE MaHD = @MaHD AND MaCLB = @MaCLB",
                    new[]
                    {
                        new SqlParameter("@MaHD", model.MaHoatDong.Trim()),
                        new SqlParameter("@MaCLB", scopedMaClb)
                    });
                if (ownCount == 0)
                {
                    return Forbid();
                }
            }

            if (model.DanhSachSinhVien == null || model.DanhSachSinhVien.Count == 0)
            {
                TempData["ErrorMessage"] = "Không có sinh viên nào trong danh sách điểm danh.";
                return RedirectToAction(nameof(Index), new { maHoatDong = model.MaHoatDong });
            }

            try
            {
                // B2.1: Kiểm tra hoạt động ở trạng thái cho phép điểm danh
                string checkHdQuery = "SELECT TrangThai FROM HOAT_DONG WHERE MaHD = @MaHD";
                string? currentTrangThai = await _dbHelper.ExecuteScalarAsync<string>(
                    checkHdQuery, 
                    new[] { new SqlParameter("@MaHD", model.MaHoatDong.Trim()) });

                if (string.IsNullOrEmpty(currentTrangThai) || 
                    !new[] { "Đã duyệt", "Sắp diễn ra", "Đang diễn ra", "Đã hoàn thành" }.Contains(currentTrangThai))
                {
                    TempData["ErrorMessage"] = $"Không thể điểm danh cho hoạt động đang ở trạng thái '{currentTrangThai ?? "Không tồn tại"}'.";
                    return RedirectToAction(nameof(Index), new { maHoatDong = model.MaHoatDong });
                }

                // B2.2: Lấy tập hợp MaSV hợp lệ (thành viên CLB tổ chức đang tham gia hoặc đã có bản ghi điểm danh)
                string validSvQuery = @"
                    SELECT DISTINCT tg.MaSV 
                    FROM THAM_GIA tg 
                    JOIN TO_CHUC tc ON tg.MaCLB = tc.MaCLB 
                    WHERE tc.MaHD = @MaHD AND tg.TrangThaiHoatDong = N'Đang tham gia'
                    UNION
                    SELECT dd2.MaSV 
                    FROM DIEM_DANH dd2 
                    WHERE dd2.MaHD = @MaHD";

                var dtValid = await _dbHelper.ExecuteQueryAsync(validSvQuery, new[] { new SqlParameter("@MaHD", model.MaHoatDong.Trim()) });
                var validMaSVs = new HashSet<string>(dtValid.Rows.Cast<DataRow>().Select(r => r["MaSV"].ToString()!), StringComparer.OrdinalIgnoreCase);

                // B2.3: Thực thi gọi sp_GhiNhanDiemDanh trong một SqlTransaction duy nhất (B1)
                int countSuccess = 0;
                await _dbHelper.ExecuteTransactionAsync(async (conn, tran) =>
                {
                    foreach (var item in model.DanhSachSinhVien)
                    {
                        if (string.IsNullOrWhiteSpace(item.MaSV)) continue;
                        string maSvTrim = item.MaSV.Trim();

                        // Kiểm tra MaSV thuộc danh sách hợp lệ
                        if (!validMaSVs.Contains(maSvTrim)) continue;

                        // B2.4: Bỏ nhánh fallback "Có mặt"; dòng chưa chọn trạng thái thì BỎ QUA, không ghi
                        string? rawTrangThai = item.TrangThaiDiemDanh?.Trim();
                        string? trangThai = rawTrangThai switch
                        {
                            "Có mặt" => "Có mặt",
                            "Có phép" => "Có phép",
                            "Vắng" or "Vắng mặt" => "Vắng mặt",
                            _ => null
                        };

                        if (trangThai == null) continue;

                        string vaiTro = !string.IsNullOrWhiteSpace(item.VaiTroSuKien) ? item.VaiTroSuKien.Trim() : "Thành viên tham gia";

                        await using var cmd = conn.CreateCommand();
                        cmd.Transaction = tran;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "sp_GhiNhanDiemDanh";
                        cmd.Parameters.Add(new SqlParameter("@MaSV", maSvTrim));
                        cmd.Parameters.Add(new SqlParameter("@MaHD", model.MaHoatDong.Trim()));
                        cmd.Parameters.Add(new SqlParameter("@NgayDiemDanh", model.NgayDiemDanh.Date));
                        cmd.Parameters.Add(new SqlParameter("@VaiTroSuKien", vaiTro));
                        cmd.Parameters.Add(new SqlParameter("@TrangThaiDiemDanh", trangThai));

                        await cmd.ExecuteNonQueryAsync();
                        countSuccess++;
                    }
                });

                if (countSuccess > 0)
                {
                    TempData["SuccessMessage"] = $"Ghi nhận dữ liệu điểm danh sự kiện ngày {model.NgayDiemDanh:dd/MM/yyyy} thành công cho {countSuccess} sinh viên!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không có sinh viên nào được lưu điểm danh (do chưa chọn trạng thái điểm danh hoặc sinh viên không hợp lệ).";
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi điểm danh");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi lưu bảng điểm danh");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi lưu bảng điểm danh. Vui lòng liên hệ quản trị viên.";
            }

            return RedirectToAction(nameof(Index), new 
            { 
                maHoatDong = model.MaHoatDong, 
                ngayDiemDanh = model.NgayDiemDanh.ToString("yyyy-MM-dd") 
            });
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
    }
}
