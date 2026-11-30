using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.Entities
{
    /// <summary>
    /// Thực thể Sinh viên (SINH_VIEN) trong hệ thống UTC2
    /// </summary>
    public class SinhVien
    {
        [Required(ErrorMessage = "Vui lòng nhập mã sinh viên")]
        [StringLength(15, ErrorMessage = "Mã sinh viên không vượt quá 15 ký tự")]
        [Display(Name = "Mã sinh viên")]
        public string MaSV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ và tên sinh viên")]
        [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string HoTenSV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn giới tính")]
        [RegularExpression(@"^(Nam|Nữ)$", ErrorMessage = "Giới tính chỉ có thể là Nam hoặc Nữ")]
        [Display(Name = "Giới tính")]
        public string Phai { get; set; } = "Nam";

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(20, ErrorMessage = "Mã lớp không vượt quá 20 ký tự")]
        [Display(Name = "Lớp sinh hoạt")]
        public string? MaLop { get; set; }

        [StringLength(100, ErrorMessage = "Quê quán không vượt quá 100 ký tự")]
        [Display(Name = "Quê quán")]
        public string? QueQuan { get; set; }

        [StringLength(15, ErrorMessage = "Số điện thoại không vượt quá 15 ký tự")]
        [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0")]
        [Display(Name = "Số điện thoại")]
        public string? SDT { get; set; }

        [StringLength(100, ErrorMessage = "Email không vượt quá 100 ký tự")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng")]
        [Display(Name = "Email")]
        public string? Email { get; set; }
    }
}
