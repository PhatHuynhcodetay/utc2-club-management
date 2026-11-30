using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.Entities
{
    /// <summary>
    /// Thực thể Quyết định Khen thưởng - Kỷ luật (KHEN_THUONG_KY_LUAT) trong hệ thống UTC2
    /// </summary>
    public class KhenThuongKyLuat
    {
        [Required(ErrorMessage = "Vui lòng nhập số quyết định")]
        [StringLength(50, ErrorMessage = "Số quyết định không vượt quá 50 ký tự")]
        [Display(Name = "Số quyết định")]
        public string SoQuyetDinh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày ban hành / cấp")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày cấp / ban hành")]
        public DateTime NgayCap { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Vui lòng chọn loại quyết định (Khen thưởng / Kỷ luật)")]
        [StringLength(50, ErrorMessage = "Loại quyết định không vượt quá 50 ký tự")]
        [Display(Name = "Loại quyết định")]
        public string LoaiQuyetDinh { get; set; } = "Khen thưởng";

        [StringLength(100, ErrorMessage = "Cấp ban hành không vượt quá 100 ký tự")]
        [Display(Name = "Cấp ban hành")]
        public string? CapBanHanh { get; set; }

        [StringLength(200, ErrorMessage = "Hình thức không vượt quá 200 ký tự")]
        [Display(Name = "Hình thức")]
        public string? HinhThuc { get; set; }

        [StringLength(15, ErrorMessage = "Mã sinh viên không vượt quá 15 ký tự")]
        [Display(Name = "Mã sinh viên")]
        public string? MaSV { get; set; }

        [StringLength(15, ErrorMessage = "Mã CLB không vượt quá 15 ký tự")]
        [Display(Name = "Mã câu lạc bộ")]
        public string? MaCLB { get; set; }

        [Display(Name = "Lý do / Nội dung quyết định")]
        public string? LyDo { get; set; }
    }
}
