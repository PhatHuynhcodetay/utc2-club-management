namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel ánh xạ từ View SQL v_ThongKeTongQuanCLB
    /// </summary>
    public class ClubOverviewViewModel
    {
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = "Câu lạc bộ";
        public DateTime? NgayThanhLap { get; set; }
        public string TrangThaiHoatDong { get; set; } = "Đang hoạt động";
        public string? MucDich { get; set; }
        public string? CanBoPhuTrach { get; set; }
        public string? ChucVuCB { get; set; }
        public int SoThanhVienHienTai { get; set; }
        public int SoHoatDongToChuc { get; set; }
        public decimal TongKinhPhiThucTe { get; set; }
    }

    /// <summary>
    /// ViewModel cho trang danh sách CLB có hỗ trợ bộ lọc và chuyển đổi Card/Table
    /// </summary>
    public class ClubListViewModel
    {
        public List<ClubOverviewViewModel> Clubs { get; set; } = new();

        public string? SearchTerm { get; set; }

        public string? PhanLoaiFilter { get; set; }

        /// <summary>
        /// Chế độ hiển thị: "card" (Dạng Thẻ) hoặc "table" (Dạng Bảng)
        /// </summary>
        public string ViewMode { get; set; } = "card";

        // Thống kê nhanh trên đầu trang
        public int TongSoCLB => Clubs.Count;
        public int TongSoThanhVien => Clubs.Sum(c => c.SoThanhVienHienTai);
        public int TongSuKienThucTe { get; set; }
        public int SoSuKienDongToChuc { get; set; }
        public decimal TongKinhPhiThucTeToanTruong { get; set; }
        public int TongSoHoatDong => TongSuKienThucTe;
        public decimal TongKinhPhi => TongKinhPhiThucTeToanTruong;
    }
}
