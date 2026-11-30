using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.Entities
{
    /// <summary>
    /// Thực thể Câu lạc bộ / Đội / Nhóm (CLB_DOI_NHOM) trong hệ thống UTC2
    /// </summary>
    public class ClbDoiNhom
    {
        [Required(ErrorMessage = "Vui lòng nhập mã tổ chức")]
        [StringLength(15, ErrorMessage = "Mã tổ chức không vượt quá 15 ký tự")]
        [Display(Name = "Mã CLB / Đội / Nhóm")]
        public string MaCLB { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên CLB/Đội/Nhóm")]
        [StringLength(150, ErrorMessage = "Tên tổ chức không vượt quá 150 ký tự")]
        [Display(Name = "Tên CLB / Đội / Nhóm")]
        public string TenCLB { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại hình tổ chức")]
        [RegularExpression(@"^(Câu lạc bộ|Đội|Nhóm)$", ErrorMessage = "Phân loại chỉ có thể là 'Câu lạc bộ', 'Đội' hoặc 'Nhóm'")]
        [Display(Name = "Phân loại")]
        public string PhanLoai { get; set; } = "Câu lạc bộ";

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày thành lập")]
        public DateTime? NgayThanhLap { get; set; }

        [Display(Name = "Mục đích hoạt động")]
        public string? MucDich { get; set; }

        [Display(Name = "Cán bộ phụ trách")]
        public string? MaCB { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        [RegularExpression(@"^(Đang hoạt động|Tạm ngưng|Đã giải thể)$", ErrorMessage = "Trạng thái chỉ có thể là 'Đang hoạt động', 'Tạm ngưng' hoặc 'Đã giải thể'")]
        [Display(Name = "Trạng thái hoạt động")]
        public string TrangThaiHoatDong { get; set; } = "Đang hoạt động";
    }
}
