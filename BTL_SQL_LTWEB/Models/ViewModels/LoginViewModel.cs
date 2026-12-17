using System.ComponentModel.DataAnnotations;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel cho trang đăng nhập hệ thống (3 Portal phân quyền)
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [MaxLength(50)]
        [Display(Name = "Tên đăng nhập")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string MatKhau { get; set; } = string.Empty;

        [Display(Name = "Ghi nhớ đăng nhập")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }

        public bool IsDemoMode { get; set; }

        public List<DemoAccountItemViewModel> DemoAccounts { get; set; } = new();
    }

    public class DemoAccountItemViewModel
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public string? MaCLB { get; set; }
        public string? TenCLB { get; set; }
        public string? MaSV { get; set; }
    }
}

