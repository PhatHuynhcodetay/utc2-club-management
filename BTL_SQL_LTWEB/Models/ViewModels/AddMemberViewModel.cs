using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel dùng cho form tiếp nhận sinh viên gia nhập CLB / Đội / Nhóm
    /// </summary>
    public class AddMemberViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn sinh viên")]
        [Display(Name = "Sinh viên")]
        public string MaSV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn Câu lạc bộ / Đội / Nhóm")]
        [Display(Name = "Câu lạc bộ / Đội / Nhóm")]
        public string MaCLB { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày gia nhập")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày gia nhập")]
        public DateTime NgayGiaNhap { get; set; } = DateTime.Today;

        // Danh sách lựa chọn cho Dropdown
        public List<SelectListItem> StudentList { get; set; } = new();
        public List<SelectListItem> ClubList { get; set; } = new();
    }
}
