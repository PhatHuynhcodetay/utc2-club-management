using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel tổng thể cho màn hình Điểm danh Sự kiện
    /// </summary>
    public class AttendanceViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn hoạt động sự kiện")]
        [Display(Name = "Hoạt động sự kiện")]
        public string MaHoatDong { get; set; } = string.Empty;

        // Alias thuận tiện tương thích
        public string MaHD { get => MaHoatDong; set => MaHoatDong = value; }

        public string TenHoatDong { get; set; } = string.Empty;
        public string? LoaiHD { get; set; }
        public string? DiaDiem { get; set; }
        public string? DonViChuTri { get; set; }

        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày điểm danh")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Ngày điểm danh")]
        public DateTime NgayDiemDanh { get; set; } = DateTime.Today;

        /// <summary>
        /// Danh sách các ngày diễn ra sự kiện tính từ NgayBatDau đến NgayKetThuc
        /// </summary>
        public List<DateTime> EventDates { get; set; } = new();

        /// <summary>
        /// Danh sách các ngày điểm danh hiển thị trong Dropdown thông minh kèm nhãn trạng thái
        /// </summary>
        public SelectList DanhSachNgayDiemDanh { get; set; } = new(new List<SelectListItem>());

        /// <summary>
        /// Ngày diễn ra sự kiện liền trước (null nếu đang ở ngày đầu tiên)
        /// </summary>
        public DateTime? PreviousDate { get; set; }

        /// <summary>
        /// Ngày diễn ra sự kiện liền sau (null nếu đang ở ngày cuối cùng)
        /// </summary>
        public DateTime? NextDate { get; set; }

        /// <summary>
        /// Danh sách hoạt động sự kiện đã duyệt để người dùng lựa chọn
        /// </summary>
        public List<SelectListItem> ActivityList { get; set; } = new();

        /// <summary>
        /// Danh sách sinh viên tham gia cần điểm danh
        /// </summary>
        public List<AttendanceRecordItemViewModel> DanhSachSinhVien { get; set; } = new();

        /// <summary>
        /// Cờ xác định ngày đang chọn đã có dữ liệu điểm danh trong CSDL hay chưa
        /// </summary>
        public bool DaDiemDanh { get; set; } = false;

        public int TongSinhVien { get; set; }
        public int TongSoSinhVien { get => TongSinhVien; set => TongSinhVien = value; }

        public int CoMat { get; set; }
        public int SoCoMat { get => CoMat; set => CoMat = value; }

        public int CoPhep { get; set; }
        public int SoCoPhep { get => CoPhep; set => CoPhep = value; }

        public int VangMat { get; set; }
        public int SoVangMat { get => VangMat; set => VangMat = value; }

        public int DaDiemDanhCount { get; set; }
    }
}
