using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel phục vụ quy trình thẩm định và phê duyệt kế hoạch hoạt động sự kiện
    /// </summary>
    public class ApproveActivityViewModel
    {
        [Required(ErrorMessage = "Mã hoạt động không được để trống")]
        [Display(Name = "Mã hoạt động")]
        public string MaHoatDong { get; set; } = string.Empty;

        // Alias thuận tiện tương thích
        public string MaHD { get => MaHoatDong; set => MaHoatDong = value; }

        [Display(Name = "Tên hoạt động sự kiện")]
        public string TenHoatDong { get; set; } = string.Empty;

        public string? LoaiHD { get; set; }

        public string? DiaDiem { get; set; }

        [Display(Name = "Thời gian tổ chức")]
        public string? ThoiGianToChuc { get; set; }

        [Display(Name = "Đơn vị chủ trì")]
        public string? DonViChuTri { get; set; }

        [Display(Name = "Kinh phí dự kiến")]
        public decimal? NganSachDuKien { get; set; }

        [Display(Name = "Trạng thái hiện tại")]
        public string TrangThaiHienTai { get; set; } = "Chờ duyệt";

        [Required(ErrorMessage = "Vui lòng chọn cán bộ thực hiện phê duyệt")]
        [Display(Name = "Cán bộ Đoàn / Hội phê duyệt")]
        public string MaCanBo { get; set; } = string.Empty;

        // Alias thuận tiện tương thích
        public string MaCB { get => MaCanBo; set => MaCanBo = value; }

        [Required(ErrorMessage = "Vui lòng xác định kết quả phê duyệt")]
        [Display(Name = "Quyết định phê duyệt")]
        public string TrangThaiDuyet { get; set; } = "Đã duyệt"; // "Đã duyệt" hoặc "Từ chối"

        public string TrangThai { get => TrangThaiDuyet; set => TrangThaiDuyet = value; }

        public string? TenCanBoHienTai { get; set; }

        [Display(Name = "Ghi chú / Ý kiến thẩm định")]
        public string? GhiChuDuyet { get; set; }

        /// <summary>
        /// Danh sách cán bộ Đoàn / Hội từ bảng CAN_BO
        /// </summary>
        public List<SelectListItem> OfficerList { get; set; } = new();
    }
}
