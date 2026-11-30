using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel ánh xạ từng bản ghi từ View SQL `v_LichSinhHoatToanTruong`
    /// </summary>
    public class ScheduleWeeklyViewModel
    {
        public string ThuTrongTuan { get; set; } = string.Empty;
        public TimeSpan ThoiGianBatDau { get; set; }
        public TimeSpan ThoiGianKetThuc { get; set; }
        public string DiaDiem { get; set; } = string.Empty;
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = string.Empty;
        public string CanBoPhuTrach { get; set; } = string.Empty;
        public string? SDTCanBo { get; set; }

        /// <summary>
        /// Khung giờ hiển thị định dạng HH:mm - HH:mm
        /// </summary>
        public string KhungGio => $"{ThoiGianBatDau:hh\\:mm} - {ThoiGianKetThuc:hh\\:mm}";

        /// <summary>
        /// Chuỗi định dạng giờ bắt đầu (HH:mm:ss) phục vụ làm param truy vấn an toàn
        /// </summary>
        public string BatDauParam => ThoiGianBatDau.ToString(@"hh\:mm\:ss");

        /// <summary>
        /// Thứ tự sắp xếp trong tuần (Thứ 2 = 2, ..., Chủ nhật = 8)
        /// </summary>
        public int ThuIndex => ThuTrongTuan switch
        {
            "Thứ 2" => 2,
            "Thứ 3" => 3,
            "Thứ 4" => 4,
            "Thứ 5" => 5,
            "Thứ 6" => 6,
            "Thứ 7" => 7,
            "Chủ nhật" => 8,
            _ => 9
        };

        /// <summary>
        /// Màu sắc giao diện Bootstrap badge theo phân loại tổ chức
        /// </summary>
        public string BadgeClass => PhanLoai switch
        {
            "Câu lạc bộ" => "bg-primary",
            "Đội" => "bg-success",
            "Nhóm" => "bg-warning text-dark",
            _ => "bg-secondary"
        };
    }

    /// <summary>
    /// ViewModel tổng thể cho trang Danh sách / Thời khóa biểu tuần
    /// </summary>
    public class ScheduleIndexViewModel
    {
        public List<ScheduleWeeklyViewModel> Schedules { get; set; } = new();
        public string? ClubFilter { get; set; }
        public string? DayFilter { get; set; }
        public string ViewMode { get; set; } = "timetable"; // "timetable" hoặc "list"

        public List<SelectListItem> ClubList { get; set; } = new();
        public List<SelectListItem> DaysOfWeek { get; set; } = new();

        /// <summary>
        /// Nhóm lịch sinh hoạt theo từng Thứ trong tuần phục vụ ma trận Thời khóa biểu
        /// </summary>
        public IEnumerable<ScheduleWeeklyViewModel> GetSchedulesByDay(string dayName)
        {
            return Schedules
                .Where(s => s.ThuTrongTuan.Equals(dayName, StringComparison.OrdinalIgnoreCase))
                .OrderBy(s => s.ThoiGianBatDau);
        }
    }
}
