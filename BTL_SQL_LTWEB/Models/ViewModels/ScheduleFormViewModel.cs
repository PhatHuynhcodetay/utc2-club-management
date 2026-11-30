using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel dùng cho form Thêm mới và Chỉnh sửa Lịch sinh hoạt định kỳ
    /// </summary>
    public class ScheduleFormViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Vui lòng chọn Câu lạc bộ / Đội / Nhóm")]
        [StringLength(15, ErrorMessage = "Mã CLB không vượt quá 15 ký tự")]
        [Display(Name = "Câu lạc bộ / Đội / Nhóm")]
        public string MaCLB { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn Thứ trong tuần")]
        [RegularExpression(@"^(Thứ 2|Thứ 3|Thứ 4|Thứ 5|Thứ 6|Thứ 7|Chủ nhật)$", ErrorMessage = "Thứ trong tuần phải là: Thứ 2, Thứ 3, Thứ 4, Thứ 5, Thứ 6, Thứ 7 hoặc Chủ nhật")]
        [Display(Name = "Thứ trong tuần")]
        public string ThuTrongTuan { get; set; } = "Thứ 2";

        [Required(ErrorMessage = "Vui lòng chọn giờ bắt đầu")]
        [Display(Name = "Thời gian bắt đầu")]
        public TimeSpan ThoiGianBatDau { get; set; } = new TimeSpan(18, 0, 0);

        [Required(ErrorMessage = "Vui lòng chọn giờ kết thúc")]
        [Display(Name = "Thời gian kết thúc")]
        public TimeSpan ThoiGianKetThuc { get; set; } = new TimeSpan(20, 0, 0);

        [Required(ErrorMessage = "Vui lòng nhập địa điểm sinh hoạt")]
        [StringLength(200, ErrorMessage = "Địa điểm không vượt quá 200 ký tự")]
        [Display(Name = "Địa điểm / Phòng sinh hoạt")]
        public string DiaDiem { get; set; } = string.Empty;

        // Các trường phục vụ xác định bản ghi cũ khi thực hiện Cập nhật (Edit)
        public bool IsEdit { get; set; } = false;
        public string OriginalMaCLB { get; set; } = string.Empty;
        public string OriginalThuTrongTuan { get; set; } = string.Empty;
        public string OriginalThoiGianBatDau { get; set; } = string.Empty;

        // Danh sách lựa chọn cho Dropdown
        public List<SelectListItem> ClubList { get; set; } = new();
        public List<SelectListItem> DaysOfWeek { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ThoiGianKetThuc <= ThoiGianBatDau)
            {
                yield return new ValidationResult(
                    "Thời gian kết thúc phải lớn hơn thời gian bắt đầu (theo quy định của nhà trường).",
                    new[] { nameof(ThoiGianKetThuc) }
                );
            }
            else if ((ThoiGianKetThuc - ThoiGianBatDau).TotalMinutes < 30)
            {
                yield return new ValidationResult(
                    "Một buổi sinh hoạt định kỳ phải kéo dài ít nhất 30 phút.",
                    new[] { nameof(ThoiGianKetThuc) }
                );
            }
        }
    }
}
