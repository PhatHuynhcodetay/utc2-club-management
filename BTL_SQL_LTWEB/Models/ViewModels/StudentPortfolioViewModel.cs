namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel tổng hợp toàn diện cho trang Hồ sơ Thành tích Sinh viên (Student Portfolio)
    /// Kết hợp từ View v_HoSoThanhTichSinhVien, hàm fn_DanhGiaTichCucSinhVien và fn_LichSuSinhVienToanDien
    /// </summary>
    public class StudentPortfolioViewModel
    {
        // Thông tin cá nhân sinh viên
        public string MaSV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? Phai { get; set; }
        public string? Lop { get; set; }
        public string? Email { get; set; }
        public string? SDT { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? QueQuan { get; set; }

        // Số liệu thống kê từ View v_HoSoThanhTichSinhVien
        public int SoClbThamGia { get; set; }
        public int SoSuKienCoMat { get; set; }
        public int SoKhenThuong { get; set; }
        public int SoKyLuat { get; set; }

        /// <summary>
        /// Mức độ đánh giá tích cực trả về từ Scalar Function dbo.fn_DanhGiaTichCucSinhVien
        /// Các giá trị thường gặp: 'Rất tích cực', 'Xuất sắc', 'Tích cực', 'Bình thường', 'Cần cải thiện'
        /// </summary>
        public string HuyHieuDanhGia { get; set; } = "Bình thường";

        /// <summary>
        /// Danh sách dòng thời gian hoạt động từ Table-Valued Function dbo.fn_LichSuSinhVienToanDien
        /// </summary>
        public List<StudentTimelineItemViewModel> LichSuHoatDong { get; set; } = new();

        // Helper tiện ích giao diện
        public string AvatarInitial
        {
            get
            {
                if (string.IsNullOrWhiteSpace(HoTen)) return "SV";
                var parts = HoTen.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return parts.Length > 0 ? parts[^1][0].ToString().ToUpper() : "SV";
            }
        }

        public string HuyHieuBadgeClass => HuyHieuDanhGia switch
        {
            "Rất tích cực" or "Xuất sắc" => "bg-warning-subtle text-warning-emphasis border border-warning",
            "Tích cực" => "bg-success-subtle text-success border border-success-subtle",
            "Cần cải thiện" => "bg-danger-subtle text-danger border border-danger-subtle",
            _ => "bg-primary-subtle text-primary border border-primary-subtle"
        };

        public string HuyHieuIcon => HuyHieuDanhGia switch
        {
            "Rất tích cực" or "Xuất sắc" => "bi-star-fill text-warning",
            "Tích cực" => "bi-check-circle-fill text-success",
            "Cần cải thiện" => "bi-exclamation-triangle-fill text-danger",
            _ => "bi-hand-thumbs-up-fill text-primary"
        };
    }
}
