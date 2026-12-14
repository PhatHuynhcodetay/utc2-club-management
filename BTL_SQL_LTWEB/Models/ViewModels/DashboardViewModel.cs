using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel chính cung cấp dữ liệu cho Trang chủ đa không gian (/Home/Index)
    /// Hỗ trợ 4 Portal: ADMIN, CHU_NHIEM, SINH_VIEN, GUEST
    /// </summary>
    public class DashboardViewModel
    {
        // Vai trò hiển thị hiện tại ("ADMIN", "CHU_NHIEM", "SINH_VIEN", "GUEST")
        public string CurrentPortalRole { get; set; } = "GUEST";

        // Thuộc tính hỗ trợ hiển thị ngày giờ chung
        public string NgayHienTai { get; set; } = string.Empty;
        public string ThuHienTai { get; set; } = string.Empty;
        public bool CoLichHomNay { get; set; }

        // =====================================================================
        // 1. DỮ LIỆU DÀNH CHO ADMIN ĐOÀN - HỘI (Role: ADMIN)
        // =====================================================================
        public int TongSoCLB { get; set; }
        public int LuotThanhVien { get; set; }
        public int SinhVienThucTe { get; set; }
        public int SoSinhVienDaCLB { get; set; }
        public int TongThanhVien { get => LuotThanhVien; set => LuotThanhVien = value; }
        public int TongSuKien { get; set; }
        public decimal TongKinhPhiGiaiNgan { get; set; }

        // Biểu đồ vĩ mô Admin
        public string ClubCategoryLabelsJson { get; set; } = "[]";
        public string ClubCategoryValuesJson { get; set; } = "[]";
        public string TopClubLabelsJson { get; set; } = "[]";
        public string TopClubMembersJson { get; set; } = "[]";
        public string TopClubBudgetsJson { get; set; } = "[]";

        // Danh sách nhanh Admin
        public List<DashboardEventItemViewModel> UpcomingEvents { get; set; } = new();
        public List<DashboardScheduleItemViewModel> TodaySchedules { get; set; } = new();

        // Thông báo mới từ CLB (Khách & Sinh viên)
        public List<AnnouncementItemViewModel> RecentAnnouncements { get; set; } = new();

        // =====================================================================
        // 2. DỮ LIỆU DÀNH CHO BAN CHỦ NHIỆM CLB (Role: CHU_NHIEM)
        // =====================================================================
        public ClubLeaderDashboardViewModel LeaderData { get; set; } = new();

        // =====================================================================
        // 3. DỮ LIỆU DÀNH CHO SINH VIÊN (Role: SINH_VIEN)
        // =====================================================================
        public StudentPortalViewModel StudentData { get; set; } = new();

        // =====================================================================
        // 4. DỮ LIỆU DÀNH CHO KHÁCH THAM QUAN (GUEST / Chưa đăng nhập)
        // =====================================================================
        public GuestLandingViewModel GuestData { get; set; } = new();

        // =====================================================================
        // 5. BỘ LỌC BIỂU ĐỒ KINH PHÍ & HOẠT ĐỘNG (ADMIN & CHU_NHIEM)
        // =====================================================================
        public List<SelectListItem> AnalyticsClubOptions { get; set; } = new();
        public List<SelectListItem> AnalyticsActivityTypes { get; set; } = new();
        public string? LockedAnalyticsClubId { get; set; }
        public string? LockedAnalyticsClubName { get; set; }
    }

    /// <summary>
    /// Item hiển thị sự kiện trên Dashboard
    /// </summary>
    public class DashboardEventItemViewModel
    {
        public string MaHD { get; set; } = string.Empty;
        public string TenHD { get; set; } = string.Empty;
        public string? LoaiHD { get; set; }
        public string? DiaDiem { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string? TrangThai { get; set; }
        public bool CanQuyetToan { get; set; }
        public string TrangThaiHienThi => CanQuyetToan ? "Chờ quyết toán" : (TrangThai ?? "");

        public string TrangThaiBadgeClass
        {
            get
            {
                if (CanQuyetToan)
                {
                    return "bg-warning text-dark border border-warning";
                }
                return TrangThai switch
                {
                    "Chờ duyệt" => "bg-warning-subtle text-warning border border-warning",
                    "Đã duyệt" => "bg-success-subtle text-success border border-success-subtle",
                    "Sắp diễn ra" => "bg-info-subtle text-info border border-info-subtle",
                    "Đang diễn ra" => "bg-primary-subtle text-primary border border-primary-subtle",
                    "Đã hoàn thành" => "bg-secondary-subtle text-secondary border",
                    "Từ chối" => "bg-danger-subtle text-danger border border-danger-subtle",
                    _ => "bg-light text-secondary border"
                };
            }
        }
        public int SoLuotCoMat { get; set; }
        public string? TenCLB { get; set; }
        public decimal KinhPhiDuKien { get; set; }
        public decimal KinhPhiThucTe { get; set; }
    }

    /// <summary>
    /// Item hiển thị lịch sinh hoạt trên Dashboard
    /// </summary>
    public class DashboardScheduleItemViewModel
    {
        public string ThuTrongTuan { get; set; } = string.Empty;
        public TimeSpan ThoiGianBatDau { get; set; }
        public TimeSpan ThoiGianKetThuc { get; set; }
        public string DiaDiem { get; set; } = string.Empty;
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = string.Empty;
        public string? CanBoPhuTrach { get; set; }
        public string? SDTCanBo { get; set; }
    }

    /// <summary>
    /// Dữ liệu Portal dành riêng cho Ban Chủ Nhiệm (Scope theo MaCLB)
    /// </summary>
    public class ClubLeaderDashboardViewModel
    {
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = string.Empty;

        // 4 thẻ KPI nội bộ
        public int ThanhVienDangHoatDong { get; set; }
        public int TongHoSoLichSu { get; set; }
        public int NhanSuBCN { get; set; }
        public int TongHoatDong { get; set; }
        public int SoHoatDongChoDuyet { get; set; }
        public decimal KinhPhiThucTe { get; set; }

        // Biểu đồ Xếp loại thành viên (Doughnut)
        public string XepLoaiLabelsJson { get; set; } = "[]";
        public string XepLoaiValuesJson { get; set; } = "[]";

        // Biểu đồ Chuyên cần sự kiện gần nhất (Bar)
        public string DiemDanhLabelsJson { get; set; } = "[]";
        public string DiemDanhCoMatJson { get; set; } = "[]";
        public string DiemDanhCoPhepJson { get; set; } = "[]";
        public string DiemDanhVangJson { get; set; } = "[]";

        // Danh sách hoạt động và lịch sinh hoạt của CLB
        public List<DashboardEventItemViewModel> Activities { get; set; } = new();
        public List<DashboardScheduleItemViewModel> Schedules { get; set; } = new();
    }

    /// <summary>
    /// Dữ liệu Portal dành riêng cho Sinh viên cá nhân (Scope theo MaSV)
    /// </summary>
    public class StudentPortalViewModel
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTenSV { get; set; } = string.Empty;
        public string? MaLop { get; set; }
        public string DanhGiaTichCuc { get; set; } = "Tích cực";

        // 3 Thẻ chỉ số cá nhân
        public int SoClbDangSinhHoat { get; set; }
        public int SoSuKienDaThamGia { get; set; }
        public int SoBuoiSuKienCoMat { get; set; }
        public int SoKhenThuongDatDuoc { get; set; }

        // Các CLB sinh viên đang tham gia
        public List<StudentParticipatingClubItemViewModel> MyClubs { get; set; } = new();

        // Sự kiện sắp tới & Lịch sinh hoạt của các CLB mà sinh viên tham gia
        public List<DashboardEventItemViewModel> MyUpcomingEvents { get; set; } = new();
        public List<DashboardScheduleItemViewModel> MySchedules { get; set; } = new();
    }

    /// <summary>
    /// Item CLB sinh viên đang tham gia
    /// </summary>
    public class StudentParticipatingClubItemViewModel
    {
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = string.Empty;
        public string ChucVu { get; set; } = "Thành viên";
        public DateTime NgayGiaNhap { get; set; }
        public string? XepLoai { get; set; }
    }

    /// <summary>
    /// Dữ liệu Portal dành riêng cho Khách tham quan (Landing Showcase)
    /// </summary>
    public class GuestLandingViewModel
    {
        public List<GuestClubItemViewModel> FeaturedClubs { get; set; } = new();
        public List<DashboardEventItemViewModel> PublicEvents { get; set; } = new();
        public List<DashboardScheduleItemViewModel> PublicSchedules { get; set; } = new();
    }

    /// <summary>
    /// Item CLB giới thiệu cho khách tham quan
    /// </summary>
    public class GuestClubItemViewModel
    {
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = string.Empty;
        public DateTime? NgayThanhLap { get; set; }
        public string? MucDich { get; set; }
        public string? CanBoPhuTrach { get; set; }
    }
}
