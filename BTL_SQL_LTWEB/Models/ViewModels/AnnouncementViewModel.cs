using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    public class AnnouncementListViewModel
    {
        public string? MaCLB { get; set; }
        public string? Loai { get; set; }
        public string? Keyword { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 5;
        public int TotalItems { get; set; }
        public int TotalPages => PageSize > 0 ? Math.Max(1, (int)Math.Ceiling((double)TotalItems / PageSize)) : 1;

        public List<AnnouncementItemViewModel> Items { get; set; } = new();
        public List<SelectListItem> ClubList { get; set; } = new();
        public List<string> LoaiList { get; } = new()
        {
            "Tuyển thành viên",
            "Tọa đàm / Workshop",
            "Sự kiện phong trào",
            "Tạm ngưng sinh hoạt",
            "Thông báo chung"
        };
    }

    public class AnnouncementItemViewModel
    {
        public int MaTB { get; set; }
        public string? MaCLB { get; set; }
        public string TenCLB { get; set; } = "Đoàn – Hội UTC2";
        public string LoaiThongBao { get; set; } = string.Empty;
        public string TieuDe { get; set; } = string.Empty;
        public string? TomTat { get; set; }
        public string NoiDungChiTiet { get; set; } = string.Empty;
        public string? ThoiGianDienRa { get; set; }
        public string? DiaDiem { get; set; }
        public string? LoiIchThamDu { get; set; }
        public string? ThongTinLienHe { get; set; }
        public string? AnhPosterUrl { get; set; }
        public string? MaHDLienKet { get; set; }
        public string? TenHDLienKet { get; set; }
        public bool GhimTin { get; set; }
        public bool HienThi { get; set; } = true;
        public DateTime NgayDang { get; set; }
        public string? NguoiDang { get; set; }
    }

    public class AnnouncementFormViewModel : IValidatableObject
    {
        public int MaTB { get; set; }

        [Display(Name = "Đơn vị đăng tin")]
        public string? MaCLB { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chuyên mục thông báo")]
        [Display(Name = "Chuyên mục")]
        public string LoaiThongBao { get; set; } = "Thông báo chung";

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề thông báo")]
        [StringLength(200)]
        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Tóm tắt ngắn")]
        public string? TomTat { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung chi tiết")]
        [Display(Name = "Nội dung chi tiết")]
        public string NoiDungChiTiet { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Thời gian diễn ra")]
        public string? ThoiGianDienRa { get; set; }

        [StringLength(150)]
        [Display(Name = "Địa điểm")]
        public string? DiaDiem { get; set; }

        [StringLength(1000)]
        [Display(Name = "Lợi ích tham dự")]
        public string? LoiIchThamDu { get; set; }

        [StringLength(300)]
        [Display(Name = "Thông tin liên hệ")]
        public string? ThongTinLienHe { get; set; }

        public string? AnhPosterUrl { get; set; }

        [Display(Name = "Ảnh Poster (.jpg, .png, .webp ≤ 5MB)")]
        public IFormFile? PosterFile { get; set; }

        [Display(Name = "Gắn với hoạt động / sự kiện")]
        public string? MaHDLienKet { get; set; }

        [Display(Name = "Ghim tin lên đầu bảng tin")]
        public bool GhimTin { get; set; }

        [Display(Name = "Hiển thị công khai")]
        public bool HienThi { get; set; } = true;

        [Display(Name = "Đồng bộ trạng thái CLB sang Tạm ngưng")]
        public bool SyncClubPause { get; set; }

        public List<SelectListItem> ClubList { get; set; } = new();
        public List<SelectListItem> ActivityList { get; set; } = new();
        public List<string> LoaiList { get; } = new()
        {
            "Tuyển thành viên",
            "Tọa đàm / Workshop",
            "Sự kiện phong trào",
            "Tạm ngưng sinh hoạt",
            "Thông báo chung"
        };

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            string tieuDe = TieuDe?.Trim() ?? string.Empty;
            if (tieuDe.Length < 10 || tieuDe.Length > 200 || !TextValidationHelper.IsMeaningfulPhrase(tieuDe, minWords: 3))
            {
                yield return new ValidationResult("Tiêu đề phải từ 10 đến 200 ký tự và có ít nhất 3 từ có nghĩa.", new[] { nameof(TieuDe) });
            }

            if (!LoaiList.Contains(LoaiThongBao))
            {
                yield return new ValidationResult("Chuyên mục thông báo không hợp lệ.", new[] { nameof(LoaiThongBao) });
            }

            if (!string.IsNullOrWhiteSpace(TomTat))
            {
                string tomTat = TomTat.Trim();
                if (tomTat.Length < 15 || tomTat.Length > 500 || !TextValidationHelper.IsMeaningfulPhrase(tomTat, minWords: 3))
                {
                    yield return new ValidationResult("Tóm tắt nếu nhập phải từ 15 đến 500 ký tự và có ít nhất 3 từ có nghĩa.", new[] { nameof(TomTat) });
                }
            }

            string thoiGian = ThoiGianDienRa?.Trim() ?? string.Empty;
            bool validTime = thoiGian.Length >= 5 && thoiGian.Length <= 150 &&
                             TextValidationHelper.IsMeaningfulPhrase(thoiGian, minWords: 1) &&
                             (Regex.IsMatch(thoiGian, @"\d") || Regex.IsMatch(thoiGian, @"(thứ|chủ nhật|ngày|tháng|năm|tuần|học kỳ|từ|đến)", RegexOptions.IgnoreCase));
            if (!validTime)
            {
                yield return new ValidationResult("Thời gian diễn ra phải từ 5–150 ký tự và nêu rõ mốc ngày/giờ hoặc thời gian hợp lệ (ví dụ: 14:00 – 17:00, Thứ Bảy 19/12/2026).", new[] { nameof(ThoiGianDienRa) });
            }
            else
            {
                bool isUpcomingType = LoaiThongBao is "Tuyển thành viên" or "Tọa đàm / Workshop" or "Sự kiện phong trào";
                if (!TextValidationHelper.ValidateEmbeddedDateAndWeekday(thoiGian, isUpcomingType, out string? dateErr) && !string.IsNullOrEmpty(dateErr))
                {
                    yield return new ValidationResult(dateErr, new[] { nameof(ThoiGianDienRa) });
                }
            }

            if (!string.IsNullOrWhiteSpace(DiaDiem))
            {
                string diaDiem = DiaDiem.Trim();
                if (diaDiem.Length > 150 || !TextValidationHelper.IsValidLocation(diaDiem))
                {
                    yield return new ValidationResult("Địa điểm nếu nhập phải từ 4 đến 150 ký tự, có chữ cái và không chứa chuỗi gõ phím vô nghĩa.", new[] { nameof(DiaDiem) });
                }
            }

            if (!string.IsNullOrWhiteSpace(LoiIchThamDu))
            {
                string loiIch = LoiIchThamDu.Trim();
                if (loiIch.Length < 10 || loiIch.Length > 1000 || !TextValidationHelper.IsMeaningfulPhrase(loiIch, minWords: 3))
                {
                    yield return new ValidationResult("Lợi ích tham dự nếu nhập phải từ 10 đến 1000 ký tự và có ít nhất 3 từ có nghĩa.", new[] { nameof(LoiIchThamDu) });
                }
            }

            if (!TextValidationHelper.IsValidContact(ThongTinLienHe))
            {
                yield return new ValidationResult("Thông tin liên hệ phải từ 8–300 ký tự và chứa ít nhất 1 SĐT hợp lệ (03/05/07/08/09...), Email hoặc đường dẫn http(s)://.", new[] { nameof(ThongTinLienHe) });
            }

            string noiDung = NoiDungChiTiet?.Trim() ?? string.Empty;
            if (noiDung.Length < 20 || !TextValidationHelper.IsMeaningfulPhrase(noiDung, minWords: 5))
            {
                yield return new ValidationResult("Nội dung chi tiết phải có ít nhất 20 ký tự và 5 từ có nghĩa.", new[] { nameof(NoiDungChiTiet) });
            }
        }
    }
}
