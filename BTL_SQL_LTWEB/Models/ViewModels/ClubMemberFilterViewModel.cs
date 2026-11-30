using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel dùng cho bộ lọc và hiển thị danh sách thành viên chi tiết
    /// </summary>
    public class ClubMemberFilterViewModel
    {
        public List<ClubMemberDetailViewModel> Members { get; set; } = new();

        // Các tham số lọc
        public string? MaCLB { get; set; }
        public string? TrangThai { get; set; }
        public string? XepLoai { get; set; }
        public string? Keyword { get; set; }

        // Các danh sách tùy chọn cho Dropdown
        public List<SelectListItem> ClubList { get; set; } = new();
        public List<SelectListItem> TrangThaiList { get; set; } = new();
        public List<SelectListItem> XepLoaiList { get; set; } = new();

        // Chỉ số thống kê nhanh
        public int TotalCount => Members.Count;
        public int ActiveCount => Members.Count(m => m.TrangThaiHoatDong == "Đang tham gia");
        public int LeaderCount => Members.Count(m => m.ChucVuHienTai != "Thành viên" && m.TrangThaiHoatDong == "Đang tham gia");
    }
}
