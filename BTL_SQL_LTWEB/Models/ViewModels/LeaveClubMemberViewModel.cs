using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel phục vụ biểu mẫu cho thành viên rời CLB (Tự nguyện xin rút hoặc Buộc thôi sinh hoạt)
    /// </summary>
    public class LeaveClubMemberViewModel
    {
        [Required(ErrorMessage = "Thiếu thông tin mã sinh viên")]
        public string MaSV { get; set; } = string.Empty;

        public string? HoTenSV { get; set; }

        [Required(ErrorMessage = "Thiếu thông tin mã CLB")]
        public string MaCLB { get; set; } = string.Empty;

        public string? TenCLB { get; set; }

        public DateTime? NgayGiaNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn hình thức rời CLB")]
        [MaxLength(50, ErrorMessage = "Hình thức rời CLB không vượt quá 50 ký tự")]
        public string HinhThucRoi { get; set; } = "Tự nguyện xin rút";

        [Required(ErrorMessage = "Vui lòng nhập lý do rời CLB")]
        [MaxLength(500, ErrorMessage = "Lý do rời CLB không vượt quá 500 ký tự")]
        public string LyDoRoi { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "Người quyết định không vượt quá 100 ký tự")]
        public string? NguoiQuyetDinhRoi { get; set; } = "Ban Chủ Nhiệm CLB";
    }
}

