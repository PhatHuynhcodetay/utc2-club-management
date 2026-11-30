using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.Entities
{
    /// <summary>
    /// Thực thể Cán bộ (CAN_BO) trong hệ thống UTC2
    /// </summary>
    public class CanBo
    {
        [Required(ErrorMessage = "Vui lòng nhập mã cán bộ")]
        [StringLength(10, ErrorMessage = "Mã cán bộ không được vượt quá 10 ký tự")]
        [Display(Name = "Mã cán bộ")]
        public string MaCB { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ và tên cán bộ")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Chức vụ không được vượt quá 50 ký tự")]
        [Display(Name = "Chức vụ")]
        public string? ChucVu { get; set; }

        [StringLength(100, ErrorMessage = "Đơn vị không được vượt quá 100 ký tự")]
        [Display(Name = "Đơn vị công tác")]
        public string? DonVi { get; set; }

        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        [RegularExpression(@"^[0-9\-\+\s\(\)]*$", ErrorMessage = "Số điện thoại không đúng định dạng")]
        [Display(Name = "Số điện thoại")]
        public string? SDT { get; set; }
    }
}
