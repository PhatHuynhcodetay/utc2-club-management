namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel đại diện cho 1 mốc hoạt động trên dòng thời gian (Timeline) của sinh viên
    /// Ánh xạ từ hàm Table-Valued Function dbo.fn_LichSuSinhVienToanDien
    /// </summary>
    public class StudentTimelineItemViewModel
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTenSV { get; set; } = string.Empty;

        /// <summary>
        /// Phân loại: 'Câu lạc bộ', 'Hoạt động sự kiện', 'Khen thưởng', 'Kỷ luật'
        /// </summary>
        public string LoaiThongTin { get; set; } = string.Empty;

        /// <summary>
        /// Tên CLB, Tên hoạt động sự kiện hoặc Số quyết định
        /// </summary>
        public string TenDoiTuong { get; set; } = string.Empty;

        /// <summary>
        /// Chức vụ trong CLB, Vai trò trong sự kiện, hoặc Cấp ban hành quyết định
        /// </summary>
        public string VaiTroHoacChucVu { get; set; } = string.Empty;

        /// <summary>
        /// Khoảng thời gian hoặc ngày diễn ra (vd: "26/03/2026 -> Hiện tại", "15/11/2025")
        /// </summary>
        public string ThoiGian { get; set; } = string.Empty;

        /// <summary>
        /// Trạng thái tham gia, trạng thái điểm danh hoặc hình thức khen/phạt
        /// </summary>
        public string TrangThaiHoacHinhThuc { get; set; } = string.Empty;

        // Helper tiện ích cho hiển thị icon và badge màu
        public string BadgeClass => LoaiThongTin switch
        {
            "Câu lạc bộ" => "bg-primary-subtle text-primary border border-primary-subtle",
            "Hoạt động sự kiện" => "bg-success-subtle text-success border border-success-subtle",
            "Khen thưởng" => "bg-warning-subtle text-warning-emphasis border border-warning-subtle",
            "Kỷ luật" => "bg-danger-subtle text-danger border border-danger-subtle",
            _ => "bg-secondary-subtle text-secondary border border-secondary-subtle"
        };

        public string IconClass => LoaiThongTin switch
        {
            "Câu lạc bộ" => "bi-people-fill text-primary",
            "Hoạt động sự kiện" => "bi-calendar-check-fill text-success",
            "Khen thưởng" => "bi-trophy-fill text-warning",
            "Kỷ luật" => "bi-exclamation-triangle-fill text-danger",
            _ => "bi-clock-history text-secondary"
        };
    }
}
