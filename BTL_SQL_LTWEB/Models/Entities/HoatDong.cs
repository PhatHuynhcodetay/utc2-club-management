using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.Entities
{
    /// <summary>
    /// Thực thể Hoạt động sự kiện (HOAT_DONG) trong hệ thống UTC2
    /// </summary>
    public class HoatDong
    {
        [Required(ErrorMessage = "Vui lòng nhập mã hoạt động")]
        [StringLength(15, ErrorMessage = "Mã hoạt động không vượt quá 15 ký tự")]
        [Display(Name = "Mã hoạt động")]
        public string MaHD { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên hoạt động")]
        [StringLength(200, ErrorMessage = "Tên hoạt động không vượt quá 200 ký tự")]
        [Display(Name = "Tên hoạt động sự kiện")]
        public string TenHD { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Loại hoạt động không vượt quá 100 ký tự")]
        [Display(Name = "Loại hoạt động")]
        public string? LoaiHD { get; set; }

        [StringLength(200, ErrorMessage = "Địa điểm không vượt quá 200 ký tự")]
        [Display(Name = "Địa điểm tổ chức")]
        public string? DiaDiem { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày bắt đầu")]
        public DateTime NgayBatDau { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày kết thúc")]
        public DateTime NgayKetThuc { get; set; } = DateTime.Today;

        [Display(Name = "Ngân sách dự kiến (VNĐ)")]
        [Range(0, double.MaxValue, ErrorMessage = "Ngân sách dự kiến không được âm")]
        public decimal? NganSachDuKien { get; set; }

        [Display(Name = "Ngân sách thực tế (VNĐ)")]
        [Range(0, double.MaxValue, ErrorMessage = "Ngân sách thực tế không được âm")]
        public decimal? NganSachThucTe { get; set; }

        [StringLength(200, ErrorMessage = "Nguồn kinh phí không vượt quá 200 ký tự")]
        [Display(Name = "Nguồn kinh phí")]
        public string? NguonKinhPhi { get; set; }

        [Display(Name = "Cán bộ phê duyệt")]
        public string? MaCBDuyet { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày phê duyệt")]
        public DateTime? NgayDuyet { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        [Display(Name = "Trạng thái hoạt động")]
        public string TrangThai { get; set; } = "Chờ duyệt";
    }
}
