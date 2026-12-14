using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    /// <summary>
    /// Controller phụ trách Trang chủ đa không gian phân quyền UTC2:
    /// 1. Admin Đoàn - Hội (Role: ADMIN) -> Thống kê & Điều hành vĩ mô toàn trường
    /// 2. Ban Chủ Nhiệm (Role: CHU_NHIEM) -> Không gian điều hành nội bộ duy nhất CLB mình quản lý
    /// 3. Sinh viên (Role: SINH_VIEN) -> Portfolio cá nhân, CLB đang sinh hoạt & sự kiện của mình
    /// 4. Khách tham quan (Chưa đăng nhập) -> Cổng thông tin giới thiệu phong trào CLB công khai
    /// </summary>
    public class HomeController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IDbHelper dbHelper, ILogger<HomeController> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: / hoặc /Home/Index
        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel();

            // Xác định ngày và thứ hiện tại (tiếng Việt)
            var now = DateTime.Now;
            string thuHienTai = now.DayOfWeek switch
            {
                DayOfWeek.Monday => "Thứ hai",
                DayOfWeek.Tuesday => "Thứ ba",
                DayOfWeek.Wednesday => "Thứ tư",
                DayOfWeek.Thursday => "Thứ năm",
                DayOfWeek.Friday => "Thứ sáu",
                DayOfWeek.Saturday => "Thứ bảy",
                DayOfWeek.Sunday => "Chủ nhật",
                _ => "Thứ hai"
            };

            viewModel.ThuHienTai = thuHienTai;
            viewModel.NgayHienTai = $"{thuHienTai}, {now:dd/MM/yyyy}";

            try
            {
                // B4: Gọi sp_CapNhatTrangThaiHoatDong khi mở Home/Index
                await _dbHelper.ExecuteStoredProcedureNonQueryAsync("sp_CapNhatTrangThaiHoatDong");

                if (User.IsInRole("ADMIN"))
                {
                    viewModel.CurrentPortalRole = "ADMIN";
                    await LoadAdminDashboardDataAsync(viewModel, thuHienTai);
                    await LoadBudgetAnalyticsFilterOptionsAsync(viewModel, null);
                }
                else if (User.IsInRole("CHU_NHIEM"))
                {
                    viewModel.CurrentPortalRole = "CHU_NHIEM";
                    var maClb = User.FindFirst("MaCLB")?.Value;
                    if (string.IsNullOrWhiteSpace(maClb))
                    {
                        TempData["ErrorMessage"] = "Tài khoản Ban chủ nhiệm chưa được gán thông tin CLB quản lý.";
                    }
                    else
                    {
                        await LoadClubLeaderDashboardDataAsync(viewModel, maClb);
                        await LoadBudgetAnalyticsFilterOptionsAsync(viewModel, maClb.Trim());
                    }
                }
                else if (User.IsInRole("SINH_VIEN"))
                {
                    viewModel.CurrentPortalRole = "SINH_VIEN";
                    var maSv = User.FindFirst("MaSV")?.Value;
                    if (string.IsNullOrWhiteSpace(maSv))
                    {
                        TempData["ErrorMessage"] = "Tài khoản Sinh viên chưa được gán Mã sinh viên (MaSV).";
                    }
                    else
                    {
                        await LoadStudentPortalDataAsync(viewModel, maSv);
                    }
                }
                else
                {
                    viewModel.CurrentPortalRole = "GUEST";
                    await LoadGuestLandingDataAsync(viewModel, thuHienTai);
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi truy vấn cơ sở dữ liệu khi tải Trang chủ");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi tổng hợp dữ liệu Trang chủ");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi tải dữ liệu trang chủ. Vui lòng liên hệ quản trị viên.";
            }

            if (viewModel.CurrentPortalRole == "GUEST" || viewModel.CurrentPortalRole == "SINH_VIEN")
            {
                try
                {
                    string? maSv = User.FindFirst("MaSV")?.Value?.Trim();
                    string annSql = viewModel.CurrentPortalRole == "SINH_VIEN" && !string.IsNullOrWhiteSpace(maSv)
                        ? @"SELECT TOP 4 tb.MaTB, tb.MaCLB, ISNULL(clb.TenCLB, N'Đoàn – Hội UTC2') AS TenCLB,
                                   tb.LoaiThongBao, tb.TieuDe, tb.ThoiGianDienRa, tb.LoiIchThamDu, tb.GhimTin, tb.NgayDang
                            FROM THONG_BAO_CLB tb
                            LEFT JOIN CLB_DOI_NHOM clb ON tb.MaCLB = clb.MaCLB
                            WHERE tb.HienThi = 1
                            ORDER BY CASE WHEN EXISTS (
                                SELECT 1 FROM THAM_GIA tg
                                WHERE tg.MaSV = @MaSV AND tg.MaCLB = tb.MaCLB AND tg.TrangThaiHoatDong = N'Đang tham gia'
                            ) THEN 0 ELSE 1 END, tb.GhimTin DESC, tb.NgayDang DESC"
                        : @"SELECT TOP 4 tb.MaTB, tb.MaCLB, ISNULL(clb.TenCLB, N'Đoàn – Hội UTC2') AS TenCLB,
                                   tb.LoaiThongBao, tb.TieuDe, tb.ThoiGianDienRa, tb.LoiIchThamDu, tb.GhimTin, tb.NgayDang
                            FROM THONG_BAO_CLB tb
                            LEFT JOIN CLB_DOI_NHOM clb ON tb.MaCLB = clb.MaCLB
                            WHERE tb.HienThi = 1
                            ORDER BY tb.GhimTin DESC, tb.NgayDang DESC";

                    var annParams = viewModel.CurrentPortalRole == "SINH_VIEN" && !string.IsNullOrWhiteSpace(maSv)
                        ? new[] { new SqlParameter("@MaSV", maSv) }
                        : null;

                    var annDt = await _dbHelper.ExecuteQueryAsync(annSql, annParams);
                    foreach (DataRow r in annDt.Rows)
                    {
                        viewModel.RecentAnnouncements.Add(new AnnouncementItemViewModel
                        {
                            MaTB = Convert.ToInt32(r["MaTB"]),
                            MaCLB = r["MaCLB"] != DBNull.Value ? r["MaCLB"].ToString() : null,
                            TenCLB = r["TenCLB"].ToString()!,
                            LoaiThongBao = r["LoaiThongBao"].ToString()!,
                            TieuDe = r["TieuDe"].ToString()!,
                            ThoiGianDienRa = r["ThoiGianDienRa"] != DBNull.Value ? r["ThoiGianDienRa"].ToString() : null,
                            LoiIchThamDu = r["LoiIchThamDu"] != DBNull.Value ? r["LoiIchThamDu"].ToString() : null,
                            GhimTin = Convert.ToBoolean(r["GhimTin"]),
                            NgayDang = Convert.ToDateTime(r["NgayDang"])
                        });
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Không thể tải thông báo mới cho Dashboard.");
                }
            }

            return View(viewModel);
        }

        #region 1. TẢI DỮ LIỆU PORTAL ADMIN ĐOÀN - HỘI
        private async Task LoadAdminDashboardDataAsync(DashboardViewModel vm, string thuHienTai)
        {
            // 1.1 Tổng số CLB và Tổng kinh phí giải ngân
            // B4: KPI admin tính trực tiếp từ HOAT_DONG với TrangThai = N'Đã hoàn thành', không SUM qua TO_CHUC
            string kpiClubQuery = @"
                SELECT 
                    (SELECT COUNT(*) FROM CLB_DOI_NHOM WHERE TrangThaiHoatDong = N'Đang hoạt động') AS TongCLB,
                    ISNULL(SUM(NganSachThucTe), 0) AS TongKinhPhi
                FROM HOAT_DONG
                WHERE TrangThai = N'Đã hoàn thành'";
            var dtClubKpi = await _dbHelper.ExecuteQueryAsync(kpiClubQuery);
            if (dtClubKpi.Rows.Count > 0)
            {
                vm.TongSoCLB = Convert.ToInt32(dtClubKpi.Rows[0]["TongCLB"]);
                vm.TongKinhPhiGiaiNgan = Convert.ToDecimal(dtClubKpi.Rows[0]["TongKinhPhi"]);
            }

            // 1.2 Thống kê thành viên tham gia CLB
            string memberStatsQuery = @"
                SELECT 
                    COUNT(*) AS LuotThanhVien,
                    COUNT(DISTINCT MaSV) AS SinhVienThucTe,
                    (SELECT COUNT(*) FROM (
                        SELECT MaSV FROM THAM_GIA WHERE TrangThaiHoatDong = N'Đang tham gia' GROUP BY MaSV HAVING COUNT(*) >= 2
                    ) multi) AS SoSinhVienDaCLB
                FROM THAM_GIA 
                WHERE TrangThaiHoatDong = N'Đang tham gia'";
            var dtMemberStats = await _dbHelper.ExecuteQueryAsync(memberStatsQuery);
            if (dtMemberStats.Rows.Count > 0)
            {
                vm.LuotThanhVien = Convert.ToInt32(dtMemberStats.Rows[0]["LuotThanhVien"]);
                vm.SinhVienThucTe = Convert.ToInt32(dtMemberStats.Rows[0]["SinhVienThucTe"]);
                vm.SoSinhVienDaCLB = Convert.ToInt32(dtMemberStats.Rows[0]["SoSinhVienDaCLB"]);
            }

            // 1.3 Tổng số sự kiện trong kỳ (tính trực tiếp từ HOAT_DONG với TrangThai = N'Đã hoàn thành')
            string kpiEventQuery = "SELECT COUNT(*) FROM HOAT_DONG WHERE TrangThai = N'Đã hoàn thành'";
            vm.TongSuKien = await _dbHelper.ExecuteScalarAsync<int>(kpiEventQuery);

            // 1.4 Biểu đồ phân bổ loại hình tổ chức (Doughnut Chart)
            string chartCategoryQuery = @"
                SELECT PhanLoai, COUNT(*) AS SoLuong
                FROM CLB_DOI_NHOM
                GROUP BY PhanLoai
                ORDER BY SoLuong DESC";
            var dtCategory = await _dbHelper.ExecuteQueryAsync(chartCategoryQuery);
            var categoryLabels = new List<string>();
            var categoryValues = new List<int>();
            foreach (DataRow r in dtCategory.Rows)
            {
                categoryLabels.Add(r["PhanLoai"].ToString() ?? "");
                categoryValues.Add(Convert.ToInt32(r["SoLuong"]));
            }
            vm.ClubCategoryLabelsJson = JsonSerializer.Serialize(categoryLabels);
            vm.ClubCategoryValuesJson = JsonSerializer.Serialize(categoryValues);

            // 1.5 Biểu đồ Top 5 CLB theo thành viên và ngân sách (Bar Chart)
            string chartTopClubQuery = @"
                SELECT TOP 5 TenCLB, SoThanhVienHienTai, TongKinhPhiThucTe
                FROM v_ThongKeTongQuanCLB
                ORDER BY SoThanhVienHienTai DESC";
            var dtTopClubs = await _dbHelper.ExecuteQueryAsync(chartTopClubQuery);
            var topLabels = new List<string>();
            var topMembers = new List<int>();
            var topBudgets = new List<decimal>();
            foreach (DataRow r in dtTopClubs.Rows)
            {
                topLabels.Add(r["TenCLB"].ToString() ?? "");
                topMembers.Add(Convert.ToInt32(r["SoThanhVienHienTai"]));
                topBudgets.Add(Convert.ToDecimal(r["TongKinhPhiThucTe"]));
            }
            vm.TopClubLabelsJson = JsonSerializer.Serialize(topLabels);
            vm.TopClubMembersJson = JsonSerializer.Serialize(topMembers);
            vm.TopClubBudgetsJson = JsonSerializer.Serialize(topBudgets);

            // 1.6 Sự kiện sắp diễn ra & Chờ duyệt (ưu tiên Chờ duyệt lên trên để Admin xử lý nhanh)
            string upcomingEventQuery = @"
                SELECT TOP 20 MaHD, TenHD, LoaiHD, DiaDiem, NgayBatDau, NgayKetThuc, TrangThai, CanQuyetToan, SoLuotCoMat
                FROM v_TheoDoiHoatDongSuKien
                WHERE TrangThai IN (N'Chờ duyệt', N'Sắp diễn ra', N'Đã duyệt', N'Đang diễn ra')
                ORDER BY 
                    CASE TrangThai WHEN N'Chờ duyệt' THEN 1 ELSE 2 END,
                    NgayBatDau ASC";
            var dtUpcoming = await _dbHelper.ExecuteQueryAsync(upcomingEventQuery);
            foreach (DataRow r in dtUpcoming.Rows)
            {
                vm.UpcomingEvents.Add(new DashboardEventItemViewModel
                {
                    MaHD = r["MaHD"].ToString() ?? "",
                    TenHD = r["TenHD"].ToString() ?? "",
                    LoaiHD = r["LoaiHD"] != DBNull.Value ? r["LoaiHD"].ToString() : null,
                    DiaDiem = r["DiaDiem"] != DBNull.Value ? r["DiaDiem"].ToString() : null,
                    NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]),
                    NgayKetThuc = Convert.ToDateTime(r["NgayKetThuc"]),
                    TrangThai = r["TrangThai"] != DBNull.Value ? r["TrangThai"].ToString() : null,
                    CanQuyetToan = r.Table.Columns.Contains("CanQuyetToan") && r["CanQuyetToan"] != DBNull.Value && Convert.ToBoolean(r["CanQuyetToan"]),
                    SoLuotCoMat = Convert.ToInt32(r["SoLuotCoMat"])
                });
            }

            // 1.7 Lịch sinh hoạt hôm nay hoặc tiêu biểu
            string thuDb = GetDbDayOfWeek(DateTime.Now.DayOfWeek);
            string todayScheduleQuery = @"
                SELECT ThuTrongTuan, ThoiGianBatDau, ThoiGianKetThuc, DiaDiem, MaCLB, TenCLB, PhanLoai, CanBoPhuTrach, SDTCanBo
                FROM v_LichSinhHoatToanTruong
                WHERE ThuTrongTuan = @ThuDb OR ThuTrongTuan = @ThuHienTai
                ORDER BY ThoiGianBatDau ASC";
            var dtToday = await _dbHelper.ExecuteQueryAsync(todayScheduleQuery, new[]
            {
                new SqlParameter("@ThuDb", thuDb),
                new SqlParameter("@ThuHienTai", thuHienTai)
            });

            if (dtToday.Rows.Count > 0)
            {
                vm.CoLichHomNay = true;
                foreach (DataRow r in dtToday.Rows)
                {
                    vm.TodaySchedules.Add(MapScheduleRow(r));
                }
            }
            else
            {
                vm.CoLichHomNay = false;
                string sampleScheduleQuery = @"
                    SELECT TOP 5 ThuTrongTuan, ThoiGianBatDau, ThoiGianKetThuc, DiaDiem, MaCLB, TenCLB, PhanLoai, CanBoPhuTrach, SDTCanBo
                    FROM v_LichSinhHoatToanTruong
                    ORDER BY 
                        CASE WHEN ThuTrongTuan = N'Chủ nhật' THEN 8 ELSE CAST(RIGHT(ThuTrongTuan, 1) AS INT) END,
                        ThoiGianBatDau ASC";
                var dtSample = await _dbHelper.ExecuteQueryAsync(sampleScheduleQuery);
                foreach (DataRow r in dtSample.Rows)
                {
                    vm.TodaySchedules.Add(MapScheduleRow(r));
                }
            }
        }
        #endregion

        #region 2. TẢI DỮ LIỆU PORTAL BAN CHỦ NHIỆM CLB (DATA SCOPING THEO MACLB)
        private async Task LoadClubLeaderDashboardDataAsync(DashboardViewModel vm, string maClb)
        {
            var leader = new ClubLeaderDashboardViewModel { MaCLB = maClb };

            // 2.1 Lấy thông tin cơ bản của CLB
            string clubInfoQuery = "SELECT TenCLB, PhanLoai FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB";
            var dtClub = await _dbHelper.ExecuteQueryAsync(clubInfoQuery, new[] { new SqlParameter("@MaCLB", maClb) });
            if (dtClub.Rows.Count > 0)
            {
                leader.TenCLB = dtClub.Rows[0]["TenCLB"].ToString() ?? "";
                leader.PhanLoai = dtClub.Rows[0]["PhanLoai"].ToString() ?? "";
            }

            // 2.2 Đếm số lượng thành viên đang hoạt động và tổng hồ sơ lịch sử của CLB
            string memberStatsQuery = @"
                SELECT 
                    COUNT(CASE WHEN TrangThaiHoatDong = N'Đang tham gia' THEN 1 END) AS DangHoatDong,
                    COUNT(*) AS TongHoSo
                FROM v_DanhSachThanhVienChiTiet
                WHERE MaCLB = @MaCLB";
            var dtMemberStats = await _dbHelper.ExecuteQueryAsync(memberStatsQuery, new[] { new SqlParameter("@MaCLB", maClb) });
            if (dtMemberStats.Rows.Count > 0)
            {
                leader.ThanhVienDangHoatDong = Convert.ToInt32(dtMemberStats.Rows[0]["DangHoatDong"]);
                leader.TongHoSoLichSu = Convert.ToInt32(dtMemberStats.Rows[0]["TongHoSo"]);
            }

            // 2.3 Nhân sự Ban Chủ Nhiệm đương nhiệm
            string bcnQuery = @"
                SELECT COUNT(DISTINCT MaSV)
                FROM LICH_SU_CHUC_VU
                WHERE MaCLB = @MaCLB AND ChucVu <> N'Thành viên' AND NgayKetThuc IS NULL";
            leader.NhanSuBCN = await _dbHelper.ExecuteScalarAsync<int>(bcnQuery, new[] { new SqlParameter("@MaCLB", maClb) });

            // 2.4 Hoạt động của CLB (tổng sự kiện và số sự kiện chờ duyệt)
            string activityStatsQuery = @"
                SELECT 
                    COUNT(DISTINCT hd.MaHD) AS TongHD,
                    COUNT(DISTINCT CASE WHEN hd.TrangThai = N'Chờ duyệt' THEN hd.MaHD END) AS ChoDuyet
                FROM HOAT_DONG hd
                JOIN TO_CHUC tc ON hd.MaHD = tc.MaHD
                WHERE tc.MaCLB = @MaCLB";
            var dtActStats = await _dbHelper.ExecuteQueryAsync(activityStatsQuery, new[] { new SqlParameter("@MaCLB", maClb) });
            if (dtActStats.Rows.Count > 0)
            {
                leader.TongHoatDong = Convert.ToInt32(dtActStats.Rows[0]["TongHD"]);
                leader.SoHoatDongChoDuyet = Convert.ToInt32(dtActStats.Rows[0]["ChoDuyet"]);
            }

            // 2.5 Kinh phí thực tế CLB (ưu tiên gọi Scalar Function dbo.fn_TongKinhPhiThucTeCLB)
            string budgetQuery = @"
                IF OBJECT_ID('dbo.fn_TongKinhPhiThucTeCLB', 'FN') IS NOT NULL
                    SELECT ISNULL(dbo.fn_TongKinhPhiThucTeCLB(@MaCLB), 0)
                ELSE
                    SELECT ISNULL(SUM(hd.NganSachThucTe), 0)
                    FROM HOAT_DONG hd
                    JOIN TO_CHUC tc ON hd.MaHD = tc.MaHD
                    WHERE tc.MaCLB = @MaCLB AND tc.VaiTroToChuc = N'Chủ trì'";
            leader.KinhPhiThucTe = await _dbHelper.ExecuteScalarAsync<decimal>(budgetQuery, new[] { new SqlParameter("@MaCLB", maClb) });

            // 2.6 Biểu đồ Doughnut: Cơ cấu xếp loại hoạt động thành viên nội bộ CLB
            string chartRankQuery = @"
                SELECT ISNULL(XepLoai, N'Chưa xếp loại') AS XepLoai, COUNT(*) AS SoLuong
                FROM THAM_GIA
                WHERE MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang tham gia'
                GROUP BY XepLoai
                ORDER BY SoLuong DESC";
            var dtRank = await _dbHelper.ExecuteQueryAsync(chartRankQuery, new[] { new SqlParameter("@MaCLB", maClb) });
            var rankLabels = new List<string>();
            var rankValues = new List<int>();
            foreach (DataRow r in dtRank.Rows)
            {
                rankLabels.Add(r["XepLoai"].ToString() ?? "");
                rankValues.Add(Convert.ToInt32(r["SoLuong"]));
            }
            leader.XepLoaiLabelsJson = JsonSerializer.Serialize(rankLabels);
            leader.XepLoaiValuesJson = JsonSerializer.Serialize(rankValues);

            // 2.7 Biểu đồ Bar: Chuyên cần các sự kiện gần nhất của CLB
            string chartAttQuery = @"
                SELECT TOP 5 
                    hd.MaHD, 
                    hd.TenHD,
                    COUNT(CASE WHEN dd.TrangThaiDiemDanh = N'Có mặt' THEN 1 END) AS CoMat,
                    COUNT(CASE WHEN dd.TrangThaiDiemDanh = N'Có phép' THEN 1 END) AS CoPhep,
                    COUNT(CASE WHEN dd.TrangThaiDiemDanh = N'Vắng mặt' THEN 1 END) AS VangMat
                FROM HOAT_DONG hd
                JOIN TO_CHUC tc ON hd.MaHD = tc.MaHD
                LEFT JOIN DIEM_DANH dd ON hd.MaHD = dd.MaHD
                WHERE tc.MaCLB = @MaCLB
                GROUP BY hd.MaHD, hd.TenHD, hd.NgayBatDau
                ORDER BY hd.NgayBatDau DESC";
            var dtAtt = await _dbHelper.ExecuteQueryAsync(chartAttQuery, new[] { new SqlParameter("@MaCLB", maClb) });
            var attLabels = new List<string>();
            var attCoMat = new List<int>();
            var attCoPhep = new List<int>();
            var attVang = new List<int>();
            foreach (DataRow r in dtAtt.Rows)
            {
                attLabels.Add(r["TenHD"].ToString() ?? "");
                attCoMat.Add(Convert.ToInt32(r["CoMat"]));
                attCoPhep.Add(Convert.ToInt32(r["CoPhep"]));
                attVang.Add(Convert.ToInt32(r["VangMat"]));
            }
            leader.DiemDanhLabelsJson = JsonSerializer.Serialize(attLabels);
            leader.DiemDanhCoMatJson = JsonSerializer.Serialize(attCoMat);
            leader.DiemDanhCoPhepJson = JsonSerializer.Serialize(attCoPhep);
            leader.DiemDanhVangJson = JsonSerializer.Serialize(attVang);

            // 2.8 Danh sách Kế hoạch hoạt động của CLB
            string clubActivitiesQuery = @"
                SELECT DISTINCT hd.MaHD, hd.TenHD, hd.LoaiHD, hd.DiaDiem, hd.NgayBatDau, hd.NgayKetThuc, hd.TrangThai, 
                       hd.NganSachDuKien AS KinhPhiDuKien, hd.NganSachThucTe AS KinhPhiThucTe,
                       v.CanQuyetToan
                FROM HOAT_DONG hd
                JOIN TO_CHUC tc ON hd.MaHD = tc.MaHD
                LEFT JOIN v_TheoDoiHoatDongSuKien v ON hd.MaHD = v.MaHD
                WHERE tc.MaCLB = @MaCLB
                ORDER BY hd.NgayBatDau DESC";
            var dtClubAct = await _dbHelper.ExecuteQueryAsync(clubActivitiesQuery, new[] { new SqlParameter("@MaCLB", maClb) });
            foreach (DataRow r in dtClubAct.Rows)
            {
                leader.Activities.Add(new DashboardEventItemViewModel
                {
                    MaHD = r["MaHD"].ToString() ?? "",
                    TenHD = r["TenHD"].ToString() ?? "",
                    LoaiHD = r["LoaiHD"] != DBNull.Value ? r["LoaiHD"].ToString() : null,
                    DiaDiem = r["DiaDiem"] != DBNull.Value ? r["DiaDiem"].ToString() : null,
                    NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]),
                    NgayKetThuc = Convert.ToDateTime(r["NgayKetThuc"]),
                    TrangThai = r["TrangThai"] != DBNull.Value ? r["TrangThai"].ToString() : null,
                    CanQuyetToan = r.Table.Columns.Contains("CanQuyetToan") && r["CanQuyetToan"] != DBNull.Value && Convert.ToBoolean(r["CanQuyetToan"]),
                    KinhPhiDuKien = r["KinhPhiDuKien"] != DBNull.Value ? Convert.ToDecimal(r["KinhPhiDuKien"]) : 0,
                    KinhPhiThucTe = r["KinhPhiThucTe"] != DBNull.Value ? Convert.ToDecimal(r["KinhPhiThucTe"]) : 0
                });
            }

            // 2.9 Lịch sinh hoạt định kỳ của CLB
            string clubScheduleQuery = @"
                SELECT ThuTrongTuan, ThoiGianBatDau, ThoiGianKetThuc, DiaDiem, MaCLB, TenCLB, PhanLoai, CanBoPhuTrach, SDTCanBo
                FROM v_LichSinhHoatToanTruong
                WHERE MaCLB = @MaCLB
                ORDER BY 
                    CASE WHEN ThuTrongTuan = N'Chủ nhật' THEN 8 ELSE CAST(RIGHT(ThuTrongTuan, 1) AS INT) END,
                    ThoiGianBatDau ASC";
            var dtClubSched = await _dbHelper.ExecuteQueryAsync(clubScheduleQuery, new[] { new SqlParameter("@MaCLB", maClb) });
            foreach (DataRow r in dtClubSched.Rows)
            {
                leader.Schedules.Add(MapScheduleRow(r));
            }

            vm.LeaderData = leader;
        }
        #endregion

        #region 3. TẢI DỮ LIỆU PORTAL SINH VIÊN (DATA SCOPING THEO MASV)
        private async Task LoadStudentPortalDataAsync(DashboardViewModel vm, string maSv)
        {
            var student = new StudentPortalViewModel { MaSV = maSv };

            // 3.1 Thông tin sinh viên
            string svInfoQuery = "SELECT MaSV, HoTenSV, MaLop FROM SINH_VIEN WHERE MaSV = @MaSV";
            var dtSv = await _dbHelper.ExecuteQueryAsync(svInfoQuery, new[] { new SqlParameter("@MaSV", maSv) });
            if (dtSv.Rows.Count > 0)
            {
                student.HoTenSV = dtSv.Rows[0]["HoTenSV"].ToString() ?? "";
                student.MaLop = dtSv.Rows[0]["MaLop"] != DBNull.Value ? dtSv.Rows[0]["MaLop"].ToString() : null;
            }

            // 3.2 Huy hiệu xếp loại tích cực (gọi fn_DanhGiaTichCucSinhVien)
            string evalQuery = @"
                IF OBJECT_ID('dbo.fn_DanhGiaTichCucSinhVien', 'FN') IS NOT NULL
                    SELECT dbo.fn_DanhGiaTichCucSinhVien(@MaSV)
                ELSE
                    SELECT N'Tích cực'";
            student.DanhGiaTichCuc = await _dbHelper.ExecuteScalarAsync<string>(evalQuery, new[] { new SqlParameter("@MaSV", maSv) }) ?? "Tích cực";

            // 3.3 Ba chỉ số cá nhân:
            // - Số CLB đang tham gia
            string countClubQuery = "SELECT COUNT(*) FROM THAM_GIA WHERE MaSV = @MaSV AND TrangThaiHoatDong = N'Đang tham gia'";
            student.SoClbDangSinhHoat = await _dbHelper.ExecuteScalarAsync<int>(countClubQuery, new[] { new SqlParameter("@MaSV", maSv) });

            // - Số sự kiện đã tham gia (khớp Student/Details: COUNT(DISTINCT MaHD))
            string countDistinctEventsQuery = "SELECT COUNT(DISTINCT MaHD) FROM DIEM_DANH WHERE MaSV = @MaSV AND TrangThaiDiemDanh = N'Có mặt'";
            student.SoSuKienDaThamGia = await _dbHelper.ExecuteScalarAsync<int>(countDistinctEventsQuery, new[] { new SqlParameter("@MaSV", maSv) });

            // - Số buổi sự kiện có mặt
            string countAttQuery = @"
                IF OBJECT_ID('dbo.fn_DemSoBuoiCoMatSinhVien', 'FN') IS NOT NULL
                    SELECT dbo.fn_DemSoBuoiCoMatSinhVien(@MaSV)
                ELSE
                    SELECT COUNT(*) FROM DIEM_DANH WHERE MaSV = @MaSV AND TrangThaiDiemDanh = N'Có mặt'";
            student.SoBuoiSuKienCoMat = await _dbHelper.ExecuteScalarAsync<int>(countAttQuery, new[] { new SqlParameter("@MaSV", maSv) });

            // - Số khen thưởng đạt được
            string countRewardQuery = "SELECT COUNT(*) FROM KHEN_THUONG_KY_LUAT WHERE MaSV = @MaSV AND LoaiQuyetDinh = N'Khen thưởng'";
            student.SoKhenThuongDatDuoc = await _dbHelper.ExecuteScalarAsync<int>(countRewardQuery, new[] { new SqlParameter("@MaSV", maSv) });

            // 3.4 Khối "CLB của tôi & Chức vụ đương nhiệm"
            string myClubsQuery = @"
                SELECT MaCLB, TenCLB, PhanLoai, ChucVuHienTai, NgayGiaNhap, XepLoai
                FROM v_DanhSachThanhVienChiTiet
                WHERE MaSV = @MaSV AND TrangThaiHoatDong = N'Đang tham gia'
                ORDER BY NgayGiaNhap DESC";
            var dtMyClubs = await _dbHelper.ExecuteQueryAsync(myClubsQuery, new[] { new SqlParameter("@MaSV", maSv) });
            foreach (DataRow r in dtMyClubs.Rows)
            {
                student.MyClubs.Add(new StudentParticipatingClubItemViewModel
                {
                    MaCLB = r["MaCLB"].ToString() ?? "",
                    TenCLB = r["TenCLB"].ToString() ?? "",
                    PhanLoai = r["PhanLoai"].ToString() ?? "",
                    ChucVu = r["ChucVuHienTai"] != DBNull.Value ? r["ChucVuHienTai"].ToString()! : "Thành viên",
                    NgayGiaNhap = Convert.ToDateTime(r["NgayGiaNhap"]),
                    XepLoai = r["XepLoai"] != DBNull.Value ? r["XepLoai"].ToString() : null
                });
            }

            // 3.5 Khối "Sự kiện sắp tới của các CLB mà tôi tham gia"
            string myEventsQuery = @"
                SELECT DISTINCT hd.MaHD, hd.TenHD, hd.LoaiHD, hd.DiaDiem, hd.NgayBatDau, hd.NgayKetThuc, hd.TrangThai, clb.TenCLB
                FROM HOAT_DONG hd
                JOIN TO_CHUC tc ON hd.MaHD = tc.MaHD
                JOIN CLB_DOI_NHOM clb ON tc.MaCLB = clb.MaCLB
                JOIN THAM_GIA tg ON tc.MaCLB = tg.MaCLB
                WHERE tg.MaSV = @MaSV AND tg.TrangThaiHoatDong = N'Đang tham gia'
                  AND hd.TrangThai IN (N'Đang diễn ra', N'Sắp diễn ra')
                  AND hd.NgayKetThuc >= CAST(GETDATE() AS DATE)
                ORDER BY hd.NgayBatDau ASC";
            var dtMyEvents = await _dbHelper.ExecuteQueryAsync(myEventsQuery, new[] { new SqlParameter("@MaSV", maSv) });
            foreach (DataRow r in dtMyEvents.Rows)
            {
                student.MyUpcomingEvents.Add(new DashboardEventItemViewModel
                {
                    MaHD = r["MaHD"].ToString() ?? "",
                    TenHD = r["TenHD"].ToString() ?? "",
                    LoaiHD = r["LoaiHD"] != DBNull.Value ? r["LoaiHD"].ToString() : null,
                    DiaDiem = r["DiaDiem"] != DBNull.Value ? r["DiaDiem"].ToString() : null,
                    NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]),
                    NgayKetThuc = Convert.ToDateTime(r["NgayKetThuc"]),
                    TrangThai = r["TrangThai"] != DBNull.Value ? r["TrangThai"].ToString() : null,
                    CanQuyetToan = false,
                    TenCLB = r["TenCLB"].ToString()
                });
            }

            // 3.6 Khối "Lịch sinh hoạt tuần của các CLB mà tôi tham gia"
            string mySchedulesQuery = @"
                SELECT DISTINCT 
                    v.ThuTrongTuan, v.ThoiGianBatDau, v.ThoiGianKetThuc, v.DiaDiem, v.MaCLB, v.TenCLB, v.PhanLoai, v.CanBoPhuTrach, v.SDTCanBo,
                    CASE WHEN v.ThuTrongTuan = N'Chủ nhật' THEN 8 ELSE CAST(RIGHT(v.ThuTrongTuan, 1) AS INT) END AS ThuThuTu
                FROM v_LichSinhHoatToanTruong v
                JOIN THAM_GIA tg ON v.MaCLB = tg.MaCLB
                WHERE tg.MaSV = @MaSV AND tg.TrangThaiHoatDong = N'Đang tham gia'
                ORDER BY ThuThuTu ASC, v.ThoiGianBatDau ASC";
            var dtMySched = await _dbHelper.ExecuteQueryAsync(mySchedulesQuery, new[] { new SqlParameter("@MaSV", maSv) });
            foreach (DataRow r in dtMySched.Rows)
            {
                student.MySchedules.Add(MapScheduleRow(r));
            }

            vm.StudentData = student;
        }
        #endregion

        #region 4. TẢI DỮ LIỆU PORTAL KHÁCH THAM QUAN (LANDING SHOWCASE CÔNG KHAI)
        private async Task LoadGuestLandingDataAsync(DashboardViewModel vm, string thuHienTai)
        {
            var guest = new GuestLandingViewModel();

            // 4.1 Danh sách CLB tiêu biểu
            string featuredClubsQuery = @"
                SELECT c.MaCLB, c.TenCLB, c.PhanLoai, c.NgayThanhLap, c.MucDich, cb.HoTen AS CanBoPhuTrach
                FROM CLB_DOI_NHOM c
                LEFT JOIN CAN_BO cb ON c.MaCB = cb.MaCB
                WHERE c.TrangThaiHoatDong = N'Đang hoạt động'
                ORDER BY c.NgayThanhLap ASC";
            var dtClubs = await _dbHelper.ExecuteQueryAsync(featuredClubsQuery);
            foreach (DataRow r in dtClubs.Rows)
            {
                guest.FeaturedClubs.Add(new GuestClubItemViewModel
                {
                    MaCLB = r["MaCLB"].ToString() ?? "",
                    TenCLB = r["TenCLB"].ToString() ?? "",
                    PhanLoai = r["PhanLoai"].ToString() ?? "",
                    NgayThanhLap = r["NgayThanhLap"] != DBNull.Value ? Convert.ToDateTime(r["NgayThanhLap"]) : null,
                    MucDich = r["MucDich"] != DBNull.Value ? r["MucDich"].ToString() : null,
                    CanBoPhuTrach = r["CanBoPhuTrach"] != DBNull.Value ? r["CanBoPhuTrach"].ToString() : null
                });
            }

            // 4.2 Sự kiện công khai đang & sắp diễn ra
            string publicEventsQuery = @"
                SELECT TOP 6 MaHD, TenHD, LoaiHD, DiaDiem, NgayBatDau, NgayKetThuc, TrangThai, SoLuotCoMat
                FROM v_TheoDoiHoatDongSuKien
                WHERE TrangThai IN (N'Đang diễn ra', N'Sắp diễn ra')
                  AND NgayKetThuc >= CAST(GETDATE() AS DATE)
                ORDER BY NgayBatDau ASC";
            var dtEvents = await _dbHelper.ExecuteQueryAsync(publicEventsQuery);
            foreach (DataRow r in dtEvents.Rows)
            {
                guest.PublicEvents.Add(new DashboardEventItemViewModel
                {
                    MaHD = r["MaHD"].ToString() ?? "",
                    TenHD = r["TenHD"].ToString() ?? "",
                    LoaiHD = r["LoaiHD"] != DBNull.Value ? r["LoaiHD"].ToString() : null,
                    DiaDiem = r["DiaDiem"] != DBNull.Value ? r["DiaDiem"].ToString() : null,
                    NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]),
                    NgayKetThuc = Convert.ToDateTime(r["NgayKetThuc"]),
                    TrangThai = r["TrangThai"] != DBNull.Value ? r["TrangThai"].ToString() : null,
                    CanQuyetToan = false,
                    SoLuotCoMat = Convert.ToInt32(r["SoLuotCoMat"])
                });
            }

            // 4.3 Lịch sinh hoạt theo thời gian thực hôm nay (Mỗi ngày mới mở lên hiển thị đúng lịch ngày đó)
            string thuDb = GetDbDayOfWeek(DateTime.Now.DayOfWeek);
            string publicSchedulesQuery = @"
                SELECT ThuTrongTuan, ThoiGianBatDau, ThoiGianKetThuc, DiaDiem, MaCLB, TenCLB, PhanLoai, CanBoPhuTrach, SDTCanBo
                FROM v_LichSinhHoatToanTruong
                WHERE ThuTrongTuan = @ThuDb OR ThuTrongTuan = @ThuHienTai
                ORDER BY ThoiGianBatDau ASC";
            var dtSchedules = await _dbHelper.ExecuteQueryAsync(publicSchedulesQuery, new[]
            {
                new SqlParameter("@ThuDb", thuDb),
                new SqlParameter("@ThuHienTai", thuHienTai)
            });
            foreach (DataRow r in dtSchedules.Rows)
            {
                guest.PublicSchedules.Add(MapScheduleRow(r));
            }

            vm.GuestData = guest;
        }
        #endregion

        private static string GetDbDayOfWeek(DayOfWeek dayOfWeek)
        {
            return dayOfWeek switch
            {
                DayOfWeek.Monday => "Thứ 2",
                DayOfWeek.Tuesday => "Thứ 3",
                DayOfWeek.Wednesday => "Thứ 4",
                DayOfWeek.Thursday => "Thứ 5",
                DayOfWeek.Friday => "Thứ 6",
                DayOfWeek.Saturday => "Thứ 7",
                DayOfWeek.Sunday => "Chủ nhật",
                _ => "Chủ nhật"
            };
        }

        private static DashboardScheduleItemViewModel MapScheduleRow(DataRow r)
        {
            return new DashboardScheduleItemViewModel
            {
                ThuTrongTuan = r["ThuTrongTuan"].ToString() ?? "",
                ThoiGianBatDau = (TimeSpan)r["ThoiGianBatDau"],
                ThoiGianKetThuc = (TimeSpan)r["ThoiGianKetThuc"],
                DiaDiem = r["DiaDiem"].ToString() ?? "",
                MaCLB = r["MaCLB"].ToString() ?? "",
                TenCLB = r["TenCLB"].ToString() ?? "",
                PhanLoai = r["PhanLoai"].ToString() ?? "",
                CanBoPhuTrach = r["CanBoPhuTrach"] != DBNull.Value ? r["CanBoPhuTrach"].ToString() : null,
                SDTCanBo = r["SDTCanBo"] != DBNull.Value ? r["SDTCanBo"].ToString() : null
            };
        }

        public IActionResult Privacy()
        {
            return View();
        }

        #region 5. API THỐNG KÊ KINH PHÍ & HOẠT ĐỘNG (ADMIN & CHU_NHIEM)
        private sealed record AnalyticsActivityRow(
            string MaHD,
            string TenHD,
            string LoaiHD,
            string DonViToChuc,
            DateTime NgayBatDau,
            DateTime NgayKetThuc,
            decimal NganSachDuKien,
            decimal? NganSachThucTe,
            string TrangThai,
            int SoLuotDiemDanh,
            bool IsChoQuyetToan);

        private sealed record AnalyticsBucketRow(
            string BucketKey,
            string Label,
            decimal NganSachDuKien,
            decimal NganSachThucTe,
            decimal KinhPhiChoQuyetToan,
            int SoSuKien,
            int LuotDiemDanh);

        private static DateTime GetVietnamToday()
        {
            var vnTz = TimeZoneInfo.CreateCustomTimeZone("VN", TimeSpan.FromHours(7), "Vietnam Standard Time", "Vietnam Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vnTz).Date;
        }

        private string? ResolveScopedClubParam(string? requestedMaClb)
        {
            if (User.IsInRole("CHU_NHIEM"))
            {
                string? claimClb = User.FindFirst("MaCLB")?.Value?.Trim();
                return string.IsNullOrWhiteSpace(claimClb) ? "__NONE__" : claimClb;
            }
            return string.IsNullOrWhiteSpace(requestedMaClb) ? null : requestedMaClb.Trim();
        }

        private static (DateTime? Start, DateTime? End, DateTime? PrevStart, DateTime? PrevEnd, bool GroupByDay) ResolveAnalyticsDateRange(
            string? preset,
            string? fromDate,
            string? toDate)
        {
            DateTime vnToday = GetVietnamToday();
            string normalizedPreset = string.IsNullOrWhiteSpace(preset) ? "year2026" : preset.Trim();

            DateTime? start = null;
            DateTime? end = null;
            DateTime? prevStart = null;
            DateTime? prevEnd = null;

            switch (normalizedPreset)
            {
                case "thisMonth":
                    start = new DateTime(vnToday.Year, vnToday.Month, 1);
                    end = start.Value.AddMonths(1).AddDays(-1);
                    prevStart = start.Value.AddMonths(-1);
                    prevEnd = start.Value.AddDays(-1);
                    break;
                case "thisQuarter":
                    int qStartMonth = ((vnToday.Month - 1) / 3) * 3 + 1;
                    start = new DateTime(vnToday.Year, qStartMonth, 1);
                    end = start.Value.AddMonths(3).AddDays(-1);
                    prevStart = start.Value.AddMonths(-3);
                    prevEnd = start.Value.AddDays(-1);
                    break;
                case "all":
                    break;
                case "custom":
                    start = ParseFlexibleDate(fromDate);
                    end = ParseFlexibleDate(toDate);
                    if (start.HasValue && end.HasValue && end.Value < start.Value)
                    {
                        (start, end) = (end, start);
                    }
                    if (start.HasValue && end.HasValue)
                    {
                        int days = (int)(end.Value - start.Value).TotalDays + 1;
                        prevEnd = start.Value.AddDays(-1);
                        prevStart = prevEnd.Value.AddDays(-(days - 1));
                    }
                    break;
                case "year2026":
                default:
                    start = new DateTime(2026, 1, 1);
                    end = new DateTime(2026, 12, 31);
                    prevStart = new DateTime(2025, 1, 1);
                    prevEnd = new DateTime(2025, 12, 31);
                    break;
            }

            bool groupByDay = start.HasValue && end.HasValue && (end.Value - start.Value).TotalDays <= 31;
            return (start, end, prevStart, prevEnd, groupByDay);
        }

        private static DateTime? ParseFlexibleDate(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            string[] formats = { "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy" };
            if (DateTime.TryParseExact(input.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                return parsed.Date;
            }
            return DateTime.TryParse(input.Trim(), out parsed) ? parsed.Date : null;
        }

        private async Task LoadBudgetAnalyticsFilterOptionsAsync(DashboardViewModel vm, string? lockedMaClb)
        {
            vm.LockedAnalyticsClubId = lockedMaClb;

            const string clubsSql = "SELECT MaCLB, TenCLB FROM CLB_DOI_NHOM ORDER BY TenCLB";
            var dtClubs = await _dbHelper.ExecuteQueryAsync(clubsSql);
            foreach (DataRow r in dtClubs.Rows)
            {
                string ma = r["MaCLB"].ToString()!;
                string ten = r["TenCLB"].ToString()!;
                vm.AnalyticsClubOptions.Add(new SelectListItem { Value = ma, Text = $"{ma} - {ten}" });
                if (!string.IsNullOrEmpty(lockedMaClb) && string.Equals(ma, lockedMaClb, StringComparison.OrdinalIgnoreCase))
                {
                    vm.LockedAnalyticsClubName = $"{ma} - {ten}";
                }
            }

            const string typesSql = "SELECT DISTINCT LoaiHD FROM HOAT_DONG WHERE LoaiHD IS NOT NULL AND LTRIM(RTRIM(LoaiHD)) <> N'' ORDER BY LoaiHD";
            var dtTypes = await _dbHelper.ExecuteQueryAsync(typesSql);
            foreach (DataRow r in dtTypes.Rows)
            {
                string loai = r["LoaiHD"].ToString()!;
                vm.AnalyticsActivityTypes.Add(new SelectListItem { Value = loai, Text = loai });
            }
        }

        private async Task<List<AnalyticsActivityRow>> QueryAnalyticsActivitiesAsync(
            DateTime? start,
            DateTime? end,
            string? maCLB,
            string? loaiHoatDong,
            string? trangThai)
        {
            DateTime vnToday = GetVietnamToday();
            string statusFilter = string.IsNullOrWhiteSpace(trangThai) ? "ALL_VALID" : trangThai.Trim();
            string? typeFilter = string.IsNullOrWhiteSpace(loaiHoatDong) ? null : loaiHoatDong.Trim();

            const string sql = @"
                SELECT
                    hd.MaHD,
                    hd.TenHD,
                    ISNULL(hd.LoaiHD, N'Khác') AS LoaiHD,
                    ISNULL((
                        SELECT STRING_AGG(clb.TenCLB, N', ')
                        FROM TO_CHUC tc
                        JOIN CLB_DOI_NHOM clb ON tc.MaCLB = clb.MaCLB
                        WHERE tc.MaHD = hd.MaHD
                    ), N'Chưa xác định') AS DonViToChuc,
                    hd.NgayBatDau,
                    hd.NgayKetThuc,
                    ISNULL(hd.NganSachDuKien, 0) AS NganSachDuKien,
                    hd.NganSachThucTe,
                    hd.TrangThai,
                    (SELECT COUNT(*) FROM DIEM_DANH dd WHERE dd.MaHD = hd.MaHD AND dd.TrangThaiDiemDanh = N'Có mặt') AS SoLuotDiemDanh
                FROM HOAT_DONG hd
                WHERE (@StartDate IS NULL OR hd.NgayBatDau >= @StartDate)
                  AND (@EndDate IS NULL OR hd.NgayBatDau <= @EndDate)
                  AND (@MaCLB IS NULL OR EXISTS (
                      SELECT 1 FROM TO_CHUC tc WHERE tc.MaHD = hd.MaHD AND tc.MaCLB = @MaCLB
                  ))
                  AND (@LoaiHD IS NULL OR hd.LoaiHD = @LoaiHD)
                  AND (
                      (@StatusFilter = 'ALL_VALID' AND hd.TrangThai <> N'Từ chối')
                      OR (@StatusFilter = N'Chờ quyết toán' AND hd.TrangThai NOT IN (N'Đã hoàn thành', N'Từ chối', N'Đã hủy') AND hd.NgayKetThuc < @VnToday)
                      OR (@StatusFilter NOT IN ('ALL_VALID', N'Chờ quyết toán') AND hd.TrangThai = @StatusFilter)
                  )
                ORDER BY hd.NgayBatDau ASC, hd.MaHD ASC";

            var parameters = new[]
            {
                new SqlParameter("@StartDate", (object?)start ?? DBNull.Value),
                new SqlParameter("@EndDate", (object?)end ?? DBNull.Value),
                new SqlParameter("@MaCLB", (object?)maCLB ?? DBNull.Value),
                new SqlParameter("@LoaiHD", (object?)typeFilter ?? DBNull.Value),
                new SqlParameter("@StatusFilter", statusFilter),
                new SqlParameter("@VnToday", vnToday)
            };

            var dt = await _dbHelper.ExecuteQueryAsync(sql, parameters);
            var list = new List<AnalyticsActivityRow>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                string st = r["TrangThai"].ToString()!;
                DateTime nkt = Convert.ToDateTime(r["NgayKetThuc"]).Date;
                bool isPendingSettle = st != "Đã hoàn thành" && st != "Từ chối" && st != "Đã hủy" && nkt < vnToday;

                list.Add(new AnalyticsActivityRow(
                    MaHD: r["MaHD"].ToString()!,
                    TenHD: r["TenHD"].ToString()!,
                    LoaiHD: r["LoaiHD"].ToString()!,
                    DonViToChuc: r["DonViToChuc"].ToString()!,
                    NgayBatDau: Convert.ToDateTime(r["NgayBatDau"]).Date,
                    NgayKetThuc: nkt,
                    NganSachDuKien: Convert.ToDecimal(r["NganSachDuKien"]),
                    NganSachThucTe: r["NganSachThucTe"] != DBNull.Value ? Convert.ToDecimal(r["NganSachThucTe"]) : null,
                    TrangThai: st,
                    SoLuotDiemDanh: Convert.ToInt32(r["SoLuotDiemDanh"]),
                    IsChoQuyetToan: isPendingSettle
                ));
            }
            return list;
        }

        private static List<AnalyticsBucketRow> BuildAnalyticsBuckets(List<AnalyticsActivityRow> rows, bool groupByDay)
        {
            return rows
                .GroupBy(r => groupByDay ? r.NgayBatDau.ToString("yyyy-MM-dd") : r.NgayBatDau.ToString("yyyy-MM"))
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    DateTime sampleDate = g.First().NgayBatDau;
                    string label = groupByDay ? sampleDate.ToString("dd/MM/yyyy") : sampleDate.ToString("MM/yyyy");
                    decimal duKien = g.Sum(x => x.NganSachDuKien);
                    decimal thucTe = g.Where(x => x.TrangThai == "Đã hoàn thành" && x.NganSachThucTe.HasValue).Sum(x => x.NganSachThucTe!.Value);
                    decimal choQuyetToan = g.Where(x => x.IsChoQuyetToan).Sum(x => x.NganSachDuKien);
                    int soSuKien = g.Count();
                    int luotDiemDanh = g.Sum(x => x.SoLuotDiemDanh);

                    return new AnalyticsBucketRow(g.Key, label, duKien, thucTe, choQuyetToan, soSuKien, luotDiemDanh);
                })
                .ToList();
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> GetBudgetAnalytics(
            string? preset,
            string? fromDate,
            string? toDate,
            string? maCLB,
            string? loaiHoatDong,
            string? trangThai)
        {
            try
            {
                string? scopedClb = ResolveScopedClubParam(maCLB);
                var (start, end, prevStart, prevEnd, groupByDay) = ResolveAnalyticsDateRange(preset, fromDate, toDate);

                var currentRows = await QueryAnalyticsActivitiesAsync(start, end, scopedClb, loaiHoatDong, trangThai);
                var buckets = BuildAnalyticsBuckets(currentRows, groupByDay);

                decimal totalDuKien = currentRows.Sum(x => x.NganSachDuKien);
                decimal totalThucTe = currentRows.Where(x => x.TrangThai == "Đã hoàn thành" && x.NganSachThucTe.HasValue).Sum(x => x.NganSachThucTe!.Value);
                decimal totalChoQuyetToan = currentRows.Where(x => x.IsChoQuyetToan).Sum(x => x.NganSachDuKien);
                decimal totalDaHuy = currentRows.Where(x => x.TrangThai == "Đã hủy").Sum(x => x.NganSachDuKien);
                int totalEvents = currentRows.Count;
                int completedEvents = currentRows.Count(x => x.TrangThai == "Đã hoàn thành");
                int totalAttendance = currentRows.Sum(x => x.SoLuotDiemDanh);

                decimal prevThucTe = 0m;
                int prevEvents = 0;
                decimal? percentChangeBudget = null;
                decimal? percentChangeEvents = null;

                if (prevStart.HasValue && prevEnd.HasValue)
                {
                    var prevRows = await QueryAnalyticsActivitiesAsync(prevStart, prevEnd, scopedClb, loaiHoatDong, trangThai);
                    prevThucTe = prevRows.Where(x => x.TrangThai == "Đã hoàn thành" && x.NganSachThucTe.HasValue).Sum(x => x.NganSachThucTe!.Value);
                    prevEvents = prevRows.Count;

                    if (prevThucTe > 0)
                    {
                        percentChangeBudget = Math.Round((totalThucTe - prevThucTe) / prevThucTe * 100m, 1);
                    }
                    if (prevEvents > 0)
                    {
                        percentChangeEvents = Math.Round((decimal)(totalEvents - prevEvents) / prevEvents * 100m, 1);
                    }
                }

                return Json(new
                {
                    granularity = groupByDay ? "day" : "month",
                    fromDate = start?.ToString("yyyy-MM-dd"),
                    toDate = end?.ToString("yyyy-MM-dd"),
                    scopedMaCLB = scopedClb,
                    summary = new
                    {
                        nganSachDuKien = totalDuKien,
                        nganSachThucTe = totalThucTe,
                        chenhLech = totalThucTe - totalDuKien,
                        kinhPhiChoQuyetToan = totalChoQuyetToan,
                        kinhPhiDaHuy = totalDaHuy,
                        soSuKien = totalEvents,
                        soSuKienHoanThanh = completedEvents,
                        luotDiemDanh = totalAttendance,
                        trungBinhMoiSuKien = completedEvents > 0 ? Math.Round(totalThucTe / completedEvents, 0) : 0m,
                        prevNganSachThucTe = prevThucTe,
                        prevSoSuKien = prevEvents,
                        percentChangeBudget,
                        percentChangeEvents
                    },
                    series = buckets.Select(b => new
                    {
                        bucketKey = b.BucketKey,
                        label = b.Label,
                        nganSachDuKien = b.NganSachDuKien,
                        nganSachThucTe = b.NganSachThucTe,
                        kinhPhiChoQuyetToan = b.KinhPhiChoQuyetToan,
                        soSuKien = b.SoSuKien,
                        luotDiemDanh = b.LuotDiemDanh
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải dữ liệu biểu đồ thống kê kinh phí");
                return StatusCode(500, new { message = "Không thể tải dữ liệu thống kê kinh phí." });
            }
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> GetBudgetDrilldown(
            string bucketKey,
            string? preset,
            string? fromDate,
            string? toDate,
            string? maCLB,
            string? loaiHoatDong,
            string? trangThai)
        {
            if (string.IsNullOrWhiteSpace(bucketKey))
            {
                return BadRequest(new { message = "Thiếu mốc thời gian (bucketKey)." });
            }

            try
            {
                string? scopedClb = ResolveScopedClubParam(maCLB);
                var (start, end, _, _, groupByDay) = ResolveAnalyticsDateRange(preset, fromDate, toDate);
                var allRows = await QueryAnalyticsActivitiesAsync(start, end, scopedClb, loaiHoatDong, trangThai);

                string key = bucketKey.Trim();
                var matched = allRows
                    .Where(r => (groupByDay ? r.NgayBatDau.ToString("yyyy-MM-dd") : r.NgayBatDau.ToString("yyyy-MM")) == key)
                    .Select(r => new
                    {
                        maHD = r.MaHD,
                        tenHD = r.TenHD,
                        loaiHoatDong = r.LoaiHD,
                        donViToChuc = r.DonViToChuc,
                        ngayBatDau = r.NgayBatDau.ToString("dd/MM/yyyy"),
                        ngayKetThuc = r.NgayKetThuc.ToString("dd/MM/yyyy"),
                        nganSachDuKien = r.NganSachDuKien,
                        nganSachThucTe = r.NganSachThucTe,
                        trangThai = r.IsChoQuyetToan ? "Chờ quyết toán" : r.TrangThai,
                        soLuotDiemDanh = r.SoLuotDiemDanh
                    })
                    .ToList();

                return Json(new { bucketKey = key, items = matched });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải dữ liệu drill-down kinh phí cho mốc {BucketKey}", bucketKey);
                return StatusCode(500, new { message = "Không thể tải chi tiết sự kiện theo mốc thời gian." });
            }
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> ExportBudgetAnalyticsExcel(
            string? preset,
            string? fromDate,
            string? toDate,
            string? maCLB,
            string? loaiHoatDong,
            string? trangThai)
        {
            string? scopedClb = ResolveScopedClubParam(maCLB);
            var (start, end, _, _, groupByDay) = ResolveAnalyticsDateRange(preset, fromDate, toDate);
            var rows = await QueryAnalyticsActivitiesAsync(start, end, scopedClb, loaiHoatDong, trangThai);
            var buckets = BuildAnalyticsBuckets(rows, groupByDay);

            using var workbook = new XLWorkbook();

            var wsSummary = workbook.Worksheets.Add("TongHopTheoMoc");
            string[] summaryHeaders = { "Kỳ thống kê", "Ngân sách dự kiến (VNĐ)", "Kinh phí thực tế (VNĐ)", "Chênh lệch (VNĐ)", "Số sự kiện", "Lượt điểm danh" };
            for (int c = 0; c < summaryHeaders.Length; c++)
            {
                var cell = wsSummary.Cell(1, c + 1);
                cell.Value = summaryHeaders[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#211747");
                cell.Style.Font.FontColor = XLColor.White;
            }

            int rIdx = 2;
            foreach (var b in buckets)
            {
                wsSummary.Cell(rIdx, 1).Value = b.Label;
                wsSummary.Cell(rIdx, 2).Value = b.NganSachDuKien;
                wsSummary.Cell(rIdx, 3).Value = b.NganSachThucTe;
                wsSummary.Cell(rIdx, 4).Value = b.NganSachThucTe - b.NganSachDuKien;
                wsSummary.Cell(rIdx, 5).Value = b.SoSuKien;
                wsSummary.Cell(rIdx, 6).Value = b.LuotDiemDanh;
                wsSummary.Range(rIdx, 2, rIdx, 4).Style.NumberFormat.Format = "#,##0";
                rIdx++;
            }
            wsSummary.Columns().AdjustToContents();

            var wsDetail = workbook.Worksheets.Add("ChiTietSuKien");
            string[] detailHeaders = { "Mã HĐ", "Tên hoạt động", "Loại hình", "Đơn vị tổ chức", "Ngày bắt đầu", "Ngày kết thúc", "Dự kiến (VNĐ)", "Thực tế (VNĐ)", "Trạng thái", "Lượt điểm danh" };
            for (int c = 0; c < detailHeaders.Length; c++)
            {
                var cell = wsDetail.Cell(1, c + 1);
                cell.Value = detailHeaders[c];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#211747");
                cell.Style.Font.FontColor = XLColor.White;
            }

            int dIdx = 2;
            foreach (var item in rows)
            {
                wsDetail.Cell(dIdx, 1).Value = item.MaHD;
                wsDetail.Cell(dIdx, 2).Value = item.TenHD;
                wsDetail.Cell(dIdx, 3).Value = item.LoaiHD;
                wsDetail.Cell(dIdx, 4).Value = item.DonViToChuc;
                wsDetail.Cell(dIdx, 5).Value = item.NgayBatDau.ToString("dd/MM/yyyy");
                wsDetail.Cell(dIdx, 6).Value = item.NgayKetThuc.ToString("dd/MM/yyyy");
                wsDetail.Cell(dIdx, 7).Value = item.NganSachDuKien;
                wsDetail.Cell(dIdx, 8).Value = item.NganSachThucTe ?? 0m;
                wsDetail.Cell(dIdx, 9).Value = item.IsChoQuyetToan ? "Chờ quyết toán" : item.TrangThai;
                wsDetail.Cell(dIdx, 10).Value = item.SoLuotDiemDanh;
                wsDetail.Range(dIdx, 7, dIdx, 8).Style.NumberFormat.Format = "#,##0";
                dIdx++;
            }
            wsDetail.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            string fileName = $"ThongKe_KinhPhi_HoatDong_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
