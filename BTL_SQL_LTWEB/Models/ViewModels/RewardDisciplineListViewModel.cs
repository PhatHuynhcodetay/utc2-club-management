namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel đại diện cho 1 dòng quyết định Khen thưởng / Kỷ luật
    /// </summary>
    public class RewardDisciplineItemViewModel
    {
        public string SoQuyetDinh { get; set; } = string.Empty;
        public DateTime NgayCap { get; set; }
        public string LoaiQuyetDinh { get; set; } = "Khen thưởng";
        public string? CapBanHanh { get; set; }
        public string? HinhThuc { get; set; }
        public string? LyDo { get; set; }

        // Đối tượng cá nhân
        public string? MaSV { get; set; }
        public string? HoTenSV { get; set; }
        public string? MaLop { get; set; }

        // Đối tượng tập thể
        public string? MaCLB { get; set; }
        public string? TenCLB { get; set; }

        public bool IsCaNhan => !string.IsNullOrEmpty(MaSV);
        public bool IsTapThe => !string.IsNullOrEmpty(MaCLB);

        /// <summary>
        /// Hiển thị tên đối tượng thụ hưởng theo đúng format quy định
        /// </summary>
        public string TenDoiTuongDisplay
        {
            get
            {
                if (IsCaNhan)
                {
                    string lop = !string.IsNullOrEmpty(MaLop) ? $" ({MaLop})" : "";
                    return $"Cá nhân: [{MaSV}] {HoTenSV}{lop}";
                }
                if (IsTapThe)
                {
                    return $"Tập thể: [{MaCLB}] {TenCLB}";
                }
                return "Chưa xác định đối tượng";
            }
        }
    }

    /// <summary>
    /// ViewModel tổng thể cho màn hình Danh sách Khen thưởng & Kỷ luật
    /// </summary>
    public class RewardDisciplineListViewModel
    {
        // Danh sách quyết định
        public List<RewardDisciplineItemViewModel> DanhSachQuyetDinh { get; set; } = new();

        // Bộ lọc tìm kiếm
        public string? LoaiQuyetDinh { get; set; }
        public string? LoaiDoiTuong { get; set; }
        public string? SearchTerm { get; set; }

        // Thống kê nhanh
        public int TongSo => DanhSachQuyetDinh.Count;
        public int SoKhenThuong => DanhSachQuyetDinh.Count(x => x.LoaiQuyetDinh == "Khen thưởng");
        public int SoKyLuat => DanhSachQuyetDinh.Count(x => x.LoaiQuyetDinh == "Kỷ luật");
        public int SoCaNhan => DanhSachQuyetDinh.Count(x => x.IsCaNhan);
        public int SoTapThe => DanhSachQuyetDinh.Count(x => x.IsTapThe);
    }
}
