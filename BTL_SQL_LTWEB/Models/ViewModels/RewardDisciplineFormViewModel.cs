using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel phục vụ form ban hành quyết định Khen thưởng / Kỷ luật mới
    /// </summary>
    public class RewardDisciplineFormViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Vui lòng nhập số quyết định")]
        [StringLength(50, ErrorMessage = "Số quyết định không vượt quá 50 ký tự")]
        [Display(Name = "Số quyết định")]
        public string SoQuyetDinh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày ban hành quyết định")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày ban hành")]
        public DateTime NgayBanHanh { get; set; } = DateTime.Today;

        // Alias tương thích NgayCap
        public DateTime NgayCap { get => NgayBanHanh; set => NgayBanHanh = value; }

        [Required(ErrorMessage = "Vui lòng chọn loại quyết định")]
        [Display(Name = "Phân loại quyết định")]
        public string LoaiQuyetDinh { get; set; } = "Khen thưởng";

        // Alias tương thích Loai
        public string Loai { get => LoaiQuyetDinh; set => LoaiQuyetDinh = value; }

        [Required(ErrorMessage = "Vui lòng nhập cấp / đơn vị ban hành")]
        [StringLength(100, ErrorMessage = "Cấp ban hành không vượt quá 100 ký tự")]
        [Display(Name = "Cấp / Đơn vị ban hành")]
        public string CapBanHanh { get; set; } = "Đoàn trường";

        // Alias tương thích DonViCap
        public string DonViCap { get => CapBanHanh; set => CapBanHanh = value; }

        [Required(ErrorMessage = "Vui lòng nhập hình thức quyết định")]
        [StringLength(200, ErrorMessage = "Hình thức không vượt quá 200 ký tự")]
        [Display(Name = "Hình thức khen thưởng / kỷ luật")]
        public string HinhThuc { get; set; } = "Giấy khen";

        [Required(ErrorMessage = "Vui lòng nhập lý do / nội dung chi tiết quyết định")]
        [Display(Name = "Lý do / Nội dung quyết định")]
        public string LyDo { get; set; } = string.Empty;

        // Alias tương thích NoiDung
        public string NoiDung { get => LyDo; set => LyDo = value; }

        /// <summary>
        /// Phân loại đối tượng thụ hưởng: 'CaNhan' (Cá nhân sinh viên) hoặc 'TapThe' (Tập thể CLB/Đội/Nhóm)
        /// </summary>
        [Required(ErrorMessage = "Vui lòng chọn đối tượng thụ hưởng")]
        [Display(Name = "Đối tượng thụ hưởng")]
        public string LoaiDoiTuong { get; set; } = "CaNhan";

        [Display(Name = "Cá nhân sinh viên")]
        public string? MaSV { get; set; }

        [Display(Name = "Tập thể CLB / Đội / Nhóm")]
        public string? MaCLB { get; set; }

        [Display(Name = "CLB áp dụng kỷ luật (nếu buộc rời / đình chỉ)")]
        public string? MaCLBKyluat { get; set; }

        public string? OriginalSoQuyetDinh { get; set; }
        public string? TargetDisplay { get; set; }

        /// <summary>
        /// Danh sách sinh viên nạp vào SelectList định dạng: "Mã SV - Họ tên SV (Lớp)"
        /// </summary>
        public List<SelectListItem> SinhVienList { get; set; } = new();

        /// <summary>
        /// Danh sách câu lạc bộ nạp vào SelectList định dạng: "Mã CLB - Tên CLB"
        /// </summary>
        public List<SelectListItem> ClbList { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!TextValidationHelper.IsMeaningfulPhrase(LyDo, minWords: 2))
            {
                yield return new ValidationResult("Lý do / Nội dung quyết định phải có ít nhất 2 từ có nghĩa.", new[] { nameof(LyDo) });
            }
        }
    }
}
