using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel tổng hợp cho Báo cáo Tổng kết CLB chuyên sâu (Task 6.2)
    /// </summary>
    public class ClubReportViewModel
    {
        public string? SelectedMaCLB { get; set; }
        public string? MaClb => SelectedMaCLB ?? Overview?.MaCLB;
        public List<SelectListItem> ClubList { get; set; } = new();

        // 1. Thông tin tổng quan tổ chức
        public ClubReportOverviewViewModel Overview { get; set; } = new();

        // 2. Danh sách Ban chủ nhiệm đương nhiệm
        public List<ClubReportExecutiveMemberViewModel> ExecutiveBoard { get; set; } = new();

        // 3. Danh sách hoạt động / sự kiện đã tham gia tổ chức
        public List<ClubReportActivityViewModel> Activities { get; set; } = new();

        // 4. Danh sách khen thưởng / kỷ luật của tổ chức
        public List<ClubReportRewardDisciplineViewModel> RewardsAndDisciplines { get; set; } = new();

        // Thời điểm xuất báo cáo
        public DateTime NgayXuatBaoCao { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Thông tin tổng quan tổ chức & Thống kê thành viên
    /// </summary>
    public class ClubReportOverviewViewModel
    {
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = "Câu lạc bộ";
        public DateTime? NgayThanhLap { get; set; }
        public string TrangThaiHoatDong { get; set; } = "Đang hoạt động";
        public string? CanBoPhuTrach { get; set; }
        public string? ChucVuCB { get; set; }
        public string? SDTCB { get; set; }

        public int SoThanhVienDangThamGia { get; set; }
        public int SoThanhVienDaNghi { get; set; }
        public int SoThanhVienTichCuc { get; set; }
        public decimal TongKinhPhiThucTe { get; set; }
    }

    /// <summary>
    /// Thành viên Ban chủ nhiệm đương nhiệm
    /// </summary>
    public class ClubReportExecutiveMemberViewModel
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTenSV { get; set; } = string.Empty;
        public string ChucVu { get; set; } = string.Empty;
        public string? NhiemKy { get; set; }
        public string? SDT { get; set; }
        public string? Email { get; set; }
    }

    /// <summary>
    /// Hoạt động sự kiện đã tham gia tổ chức
    /// </summary>
    public class ClubReportActivityViewModel
    {
        public string MaHD { get; set; } = string.Empty;
        public string TenHD { get; set; } = string.Empty;
        public string? VaiTroToChuc { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string? TrangThai { get; set; }
        public decimal? NganSachDuKien { get; set; }
        public decimal? NganSachThucTe { get; set; }
    }

    /// <summary>
    /// Quyết định Khen thưởng / Kỷ luật của tổ chức
    /// </summary>
    public class ClubReportRewardDisciplineViewModel
    {
        public string SoQuyetDinh { get; set; } = string.Empty;
        public DateTime NgayCap { get; set; }
        public string LoaiQuyetDinh { get; set; } = "Khen thưởng";
        public string? CapBanHanh { get; set; }
        public string HinhThuc { get; set; } = string.Empty;
        public string? LyDo { get; set; }
    }
}
