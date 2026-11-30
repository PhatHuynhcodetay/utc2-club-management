namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel đại diện cho 1 dòng điểm danh sinh viên trong hoạt động sự kiện
    /// </summary>
    public class AttendanceRecordItemViewModel
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? MaLop { get; set; }
        public string? Phai { get; set; }

        /// <summary>
        /// Trạng thái điểm danh: 'Có mặt', 'Vắng mặt', 'Có phép'
        /// </summary>
        public string TrangThaiDiemDanh { get; set; } = "Có mặt";

        /// <summary>
        /// Vai trò hoặc ghi chú trong sự kiện (ví dụ: Thành viên tham gia, Ban tổ chức, Chiến sĩ, Thí sinh...)
        /// </summary>
        public string VaiTroSuKien { get; set; } = "Thành viên tham gia";

        // Ghi chú thêm
        public string? GhiChu { get; set; }
    }
}
