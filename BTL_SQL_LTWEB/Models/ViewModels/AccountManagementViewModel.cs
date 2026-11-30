namespace BTL_SQL_LTWEB.Models.ViewModels
{
    public class AccountItemViewModel
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public string? MaCLB { get; set; }
        public string? TenCLB { get; set; }
        public string? MaSV { get; set; }
        public string? MaCB { get; set; }
        public bool BatBuocDoiMatKhau { get; set; }
        public string? HashPrefix { get; set; }

        public string DefaultTempPassword => !string.IsNullOrWhiteSpace(MaSV)
            ? MaSV.Trim()
            : (!string.IsNullOrWhiteSpace(MaCB) ? MaCB.Trim() : "123456");
    }

    public class AccountManagementViewModel
    {
        public List<AccountItemViewModel> Accounts { get; set; } = new();

        public string? RoleFilter { get; set; }
        public string? PasswordStatusFilter { get; set; }
        public string? SearchTerm { get; set; }

        public int TotalAccounts { get; set; }
        public int AdminCount { get; set; }
        public int ChuNhiemCount { get; set; }
        public int SinhVienCount { get; set; }
        public int PendingResetCount { get; set; }

        public bool IsSensitiveUnlocked { get; set; }
        public DateTime? UnlockedUntil { get; set; }
    }
}
