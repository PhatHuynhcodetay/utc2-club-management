using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel phục vụ chức năng bổ nhiệm chức vụ Ban chủ nhiệm / Cán sự CLB
    /// </summary>
    public class AppointMemberViewModel
    {
        [Required(ErrorMessage = "Mã sinh viên không được để trống")]
        [Display(Name = "Mã sinh viên")]
        public string MaSV { get; set; } = string.Empty;

        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = string.Empty;

        [Display(Name = "Họ và tên")]
        public string HoTenSV 
        { 
            get => !string.IsNullOrEmpty(HoTen) ? HoTen : _hoTenSV; 
            set { _hoTenSV = value; if (string.IsNullOrEmpty(HoTen)) HoTen = value; } 
        }
        private string _hoTenSV = string.Empty;

        [Display(Name = "Trạng thái hoạt động")]
        public string TrangThai { get; set; } = "Đang tham gia";

        [Required(ErrorMessage = "Mã CLB không được để trống")]
        [Display(Name = "Mã CLB")]
        public string MaCLB { get; set; } = string.Empty;

        [Display(Name = "Tên CLB / Đội / Nhóm")]
        public string TenCLB { get; set; } = string.Empty;

        [Display(Name = "Chức vụ hiện tại")]
        public string ChucVuHienTai { get; set; } = "Thành viên";

        [Display(Name = "Xếp loại hoạt động")]
        public string? XepLoai { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chức vụ bổ nhiệm")]
        [Display(Name = "Chức vụ mới")]
        public string ChucVuMoi { get; set; } = "Ủy viên Ban chủ nhiệm";

        [Required(ErrorMessage = "Vui lòng nhập nhiệm kỳ")]
        [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "Nhiệm kỳ phải có định dạng YYYY-YYYY (ví dụ: 2026-2027)")]
        [Display(Name = "Nhiệm kỳ")]
        public string NhiemKy { get; set; } = $"{DateTime.Today.Year}-{DateTime.Today.Year + 1}";

        [Required(ErrorMessage = "Vui lòng chọn ngày bổ nhiệm")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày bổ nhiệm")]
        public DateTime NgayBoNhiem { get; set; } = DateTime.Today;

        /// <summary>
        /// Danh sách các chức vụ đề xuất trong Ban chủ nhiệm / Cán sự tổ chức
        /// </summary>
        public List<SelectListItem> RoleList { get; set; } = new()
        {
            new SelectListItem { Value = "Chủ nhiệm", Text = "Chủ nhiệm" },
            new SelectListItem { Value = "Phó chủ nhiệm", Text = "Phó chủ nhiệm" },
            new SelectListItem { Value = "Trưởng ban chuyên môn", Text = "Trưởng ban chuyên môn" },
            new SelectListItem { Value = "Phó ban chuyên môn", Text = "Phó ban chuyên môn" },
            new SelectListItem { Value = "Ủy viên Ban chủ nhiệm", Text = "Ủy viên Ban chủ nhiệm" },
            new SelectListItem { Value = "Thủ quỹ", Text = "Thủ quỹ" },
            new SelectListItem { Value = "Thành viên", Text = "Thành viên" }
        };
    }
}
