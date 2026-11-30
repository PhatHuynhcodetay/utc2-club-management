using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel phục vụ tạo mới hoặc cập nhật kế hoạch hoạt động sự kiện
    /// </summary>
    public class ActivityFormViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mã hoạt động")]
        [StringLength(15, ErrorMessage = "Mã hoạt động không vượt quá 15 ký tự")]
        [Display(Name = "Mã hoạt động")]
        public string MaHD { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên hoạt động")]
        [StringLength(200, ErrorMessage = "Tên hoạt động không vượt quá 200 ký tự")]
        [Display(Name = "Tên hoạt động sự kiện")]
        public string TenHD { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại hoạt động")]
        [StringLength(100, ErrorMessage = "Loại hoạt động không vượt quá 100 ký tự")]
        [Display(Name = "Loại hoạt động")]
        public string LoaiHD { get; set; } = "Tình nguyện";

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

        [Display(Name = "Dự trù kinh phí (VNĐ)")]
        [Range(0, double.MaxValue, ErrorMessage = "Kinh phí dự kiến không được âm")]
        public decimal? NganSachDuKien { get; set; }

        [Display(Name = "Kinh phí thực tế / Quyết toán (VNĐ)")]
        [Range(0, double.MaxValue, ErrorMessage = "Kinh phí thực tế không được âm")]
        public decimal? NganSachThucTe { get; set; }

        [StringLength(200, ErrorMessage = "Nguồn kinh phí không vượt quá 200 ký tự")]
        [Display(Name = "Nguồn kinh phí")]
        public string? NguonKinhPhi { get; set; }

        [Display(Name = "Trạng thái phê duyệt / tiến độ")]
        public string TrangThai { get; set; } = "Chờ duyệt";

        [Required(ErrorMessage = "Vui lòng chọn CLB / Đội / Nhóm chủ trì")]
        [Display(Name = "Đơn vị chủ trì tổ chức")]
        public string MaCLBChuTri { get; set; } = string.Empty;

        [Display(Name = "Đơn vị phối hợp (nếu có)")]
        public string? MaCLBPhoiHop { get; set; }

        [Display(Name = "Cán bộ phê duyệt")]
        public string? MaCBDuyet { get; set; }

        [Display(Name = "Tên cán bộ phê duyệt")]
        public string? TenCBDuyet { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày phê duyệt")]
        public DateTime? NgayDuyet { get; set; }

        public List<SelectListItem> ClubList { get; set; } = new();

        public List<SelectListItem> TypeList { get; set; } = new()
        {
            new SelectListItem { Value = "Tình nguyện", Text = "Tình nguyện" },
            new SelectListItem { Value = "Học thuật", Text = "Học thuật" },
            new SelectListItem { Value = "Văn nghệ", Text = "Văn nghệ" },
            new SelectListItem { Value = "Thể thao", Text = "Thể thao" },
            new SelectListItem { Value = "Huấn luyện", Text = "Huấn luyện & Kỹ năng" },
            new SelectListItem { Value = "Tuyển sinh", Text = "Tuyển sinh & Tuyển thành viên" },
            new SelectListItem { Value = "Gây quỹ", Text = "Gây quỹ thiện nguyện" },
            new SelectListItem { Value = "Khác", Text = "Khác" }
        };

        public List<SelectListItem> StatusList { get; set; } = new()
        {
            new SelectListItem { Value = "Chờ duyệt", Text = "Chờ duyệt" },
            new SelectListItem { Value = "Đã duyệt", Text = "Đã duyệt" },
            new SelectListItem { Value = "Từ chối", Text = "Từ chối" },
            new SelectListItem { Value = "Sắp diễn ra", Text = "Sắp diễn ra" },
            new SelectListItem { Value = "Đang diễn ra", Text = "Đang diễn ra" },
            new SelectListItem { Value = "Đã hoàn thành", Text = "Đã hoàn thành" },
            new SelectListItem { Value = "Đã hủy", Text = "Đã hủy" }
        };
    }
}
