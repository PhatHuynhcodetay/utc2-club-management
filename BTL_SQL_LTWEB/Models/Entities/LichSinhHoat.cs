using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.Entities
{
    /// <summary>
    /// Thực thể Lịch sinh hoạt định kỳ (LICH_SINH_HOAT) của CLB / Đội / Nhóm tại UTC2
    /// </summary>
    public class LichSinhHoat
    {
        [Required(ErrorMessage = "Vui lòng chọn Câu lạc bộ")]
        [StringLength(15, ErrorMessage = "Mã CLB không vượt quá 15 ký tự")]
        [Display(Name = "Mã CLB / Đội / Nhóm")]
        public string MaCLB { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn Thứ trong tuần")]
        [RegularExpression(@"^(Thứ 2|Thứ 3|Thứ 4|Thứ 5|Thứ 6|Thứ 7|Chủ nhật)$", ErrorMessage = "Thứ trong tuần phải là: Thứ 2, Thứ 3, Thứ 4, Thứ 5, Thứ 6, Thứ 7 hoặc Chủ nhật")]
        [Display(Name = "Thứ trong tuần")]
        public string ThuTrongTuan { get; set; } = "Thứ 2";

        [Required(ErrorMessage = "Vui lòng chọn thời gian bắt đầu")]
        [Display(Name = "Thời gian bắt đầu")]
        public TimeSpan ThoiGianBatDau { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian kết thúc")]
        [Display(Name = "Thời gian kết thúc")]
        public TimeSpan ThoiGianKetThuc { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa điểm sinh hoạt")]
        [StringLength(200, ErrorMessage = "Địa điểm không vượt quá 200 ký tự")]
        [Display(Name = "Địa điểm sinh hoạt")]
        public string DiaDiem { get; set; } = string.Empty;
    }
}
