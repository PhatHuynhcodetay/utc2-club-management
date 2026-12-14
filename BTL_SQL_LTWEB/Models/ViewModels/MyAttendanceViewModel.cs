namespace BTL_SQL_LTWEB.Models.ViewModels
{
    public class MyAttendanceViewModel
    {
        public string MaSV { get; set; } = string.Empty;
        public string? StatusFilter { get; set; }
        public string? Keyword { get; set; }

        public int TotalRecords { get; set; }
        public int PresentCount { get; set; }
        public int ExcusedCount { get; set; }
        public int AbsentCount { get; set; }
        public double AttendanceRate { get; set; }

        public List<MyAttendanceEventGroupViewModel> Events { get; set; } = new();
    }

    public class MyAttendanceEventGroupViewModel
    {
        public string MaHD { get; set; } = string.Empty;
        public string TenHD { get; set; } = string.Empty;
        public string? OrganizingUnit { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string TrangThaiHoatDong { get; set; } = string.Empty;
        public bool CapChungNhan { get; set; }
        public int TongSoBuoi { get; set; }
        public int SoBuoiYeuCau { get; set; }
        public int SoBuoiCoMat { get; set; }
        public int SoBuoiCoPhep { get; set; }
        public int SoBuoiVangMat { get; set; }
        public bool AutoExpand { get; set; }

        public bool IsEligibleForCertificate =>
            CapChungNhan &&
            TrangThaiHoatDong == "Đã hoàn thành" &&
            SoBuoiCoMat >= SoBuoiYeuCau;

        public List<MyAttendanceDayDetailViewModel> Days { get; set; } = new();
    }

    public class MyAttendanceDayDetailViewModel
    {
        public DateTime NgayDiemDanh { get; set; }
        public string ThuTrongTuan { get; set; } = string.Empty;
        public string? VaiTroSuKien { get; set; }
        public string TrangThaiDiemDanh { get; set; } = "Chưa điểm danh";
    }

    public class CertificateViewModel
    {
        public string CertificateCode { get; set; } = string.Empty;
        public string MaSV { get; set; } = string.Empty;
        public string HoTenSV { get; set; } = string.Empty;
        public string? MaLop { get; set; }
        public string? Khoa { get; set; }
        public string MaHD { get; set; } = string.Empty;
        public string TenHD { get; set; } = string.Empty;
        public string? OrganizingUnit { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string VaiTroThamGia { get; set; } = "Thành viên tham gia";
        public int SoBuoiCoMat { get; set; }
        public int TongSoBuoi { get; set; }
        public DateTime NgayCap { get; set; } = DateTime.Today;
    }
}
