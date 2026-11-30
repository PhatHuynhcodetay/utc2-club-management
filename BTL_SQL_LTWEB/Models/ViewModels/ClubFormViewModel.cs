using Microsoft.AspNetCore.Mvc.Rendering;
using BTL_SQL_LTWEB.Models.Entities;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel hỗ trợ form Thêm mới và Chỉnh sửa CLB/Đội/Nhóm
    /// </summary>
    public class ClubFormViewModel
    {
        public ClbDoiNhom Club { get; set; } = new();

        /// <summary>
        /// Danh sách Cán bộ phụ trách nạp từ bảng CAN_BO (dạng "Mã CB - Họ tên (Chức vụ)")
        /// </summary>
        public List<SelectListItem> OfficerList { get; set; } = new();

        /// <summary>
        /// Danh sách Phân loại: Câu lạc bộ, Đội, Nhóm
        /// </summary>
        public List<SelectListItem> PhanLoaiList { get; set; } = new()
        {
            new SelectListItem("Câu lạc bộ", "Câu lạc bộ"),
            new SelectListItem("Đội", "Đội"),
            new SelectListItem("Nhóm", "Nhóm")
        };

        /// <summary>
        /// Danh sách Trạng thái: Đang hoạt động, Tạm ngưng, Đã giải thể
        /// </summary>
        public List<SelectListItem> TrangThaiList { get; set; } = new()
        {
            new SelectListItem("Đang hoạt động", "Đang hoạt động"),
            new SelectListItem("Tạm ngưng", "Tạm ngưng"),
            new SelectListItem("Đã giải thể", "Đã giải thể")
        };
    }
}
