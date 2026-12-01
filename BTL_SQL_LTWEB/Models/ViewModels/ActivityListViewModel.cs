using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// Item hiển thị của từng Hoạt động sự kiện
    /// </summary>
    public class ActivityItemViewModel
    {
        public string MaHD { get; set; } = string.Empty;
        public string TenHD { get; set; } = string.Empty;
        public string? LoaiHD { get; set; }
        public string? DiaDiem { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string TrangThai { get; set; } = "Chờ duyệt";
        public string? CanBoDuyet { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public decimal? NganSachDuKien { get; set; }
        public decimal? NganSachThucTe { get; set; }
        public decimal? ChenhLechNganSach { get; set; }
        public int SoCLBToChuc { get; set; }
        public int SoLuotCoMat { get; set; }
        public string? DonViChuTri { get; set; }
        public bool CanQuyetToan { get; set; }

        public string TrangThaiHienThi => CanQuyetToan ? "Chờ quyết toán" : TrangThai;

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
                    "Đã duyệt" => "bg-success text-white",
                    "Chờ duyệt" => "bg-warning text-dark",
                    "Từ chối" => "bg-danger text-white",
                    "Sắp diễn ra" => "bg-info text-dark",
                    "Đang diễn ra" => "bg-primary text-white",
                    "Đã hoàn thành" => "bg-secondary text-white",
                    "Đã hủy" => "bg-dark text-white",
                    _ => "bg-light text-secondary border"
                };
            }
        }
    }

    /// <summary>
    /// ViewModel cho màn hình Danh sách & Bộ lọc Kế hoạch Hoạt động
    /// </summary>
    public class ActivityListViewModel
    {
        public List<ActivityItemViewModel> Activities { get; set; } = new();

        [DataType(DataType.Date)]
        [Display(Name = "Từ ngày")]
        public DateTime? TuNgay { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Đến ngày")]
        public DateTime? DenNgay { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }

        [Display(Name = "Từ khóa tìm kiếm")]
        public string? Keyword { get; set; }

        public int TongSoHoatDong => Activities.Count;
        public int SoChoDuyet => Activities.Count(x => x.TrangThai == "Chờ duyệt");
        public int SoDaDuyet => Activities.Count(x => x.TrangThai == "Sắp diễn ra" || x.TrangThai == "Đang diễn ra" || x.TrangThai == "Đã duyệt");
        public int SoHoanThanh => Activities.Count(x => x.TrangThai == "Đã hoàn thành");
    }
}
