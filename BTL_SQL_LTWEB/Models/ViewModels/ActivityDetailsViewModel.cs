namespace BTL_SQL_LTWEB.Models.ViewModels
{
    public class ActivityDetailsOrganizerViewModel
    {
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string? PhanLoai { get; set; }
        public string? VaiTroToChuc { get; set; }
    }

    public class ActivityDetailsAttendanceViewModel
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTenSV { get; set; } = string.Empty;
        public string? MaLop { get; set; }
        public DateTime? NgayDiemDanh { get; set; }
        public string? VaiTroSuKien { get; set; }
        public string? TrangThaiDiemDanh { get; set; }
    }

    public class ActivityDetailsViewModel
    {
        public string MaHD { get; set; } = string.Empty;
        public string TenHD { get; set; } = string.Empty;
        public string? LoaiHD { get; set; }
        public string? DiaDiem { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string? NguonKinhPhi { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string? CanBoDuyet { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public decimal? NganSachDuKien { get; set; }
        public decimal? NganSachThucTe { get; set; }
        public decimal? ChenhLechNganSach { get; set; }

        public List<ActivityDetailsOrganizerViewModel> OrganizingClubs { get; set; } = new();
        public List<ActivityDetailsAttendanceViewModel> AttendanceList { get; set; } = new();
    }
}
