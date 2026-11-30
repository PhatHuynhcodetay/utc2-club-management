using BTL_SQL_LTWEB.Models.Entities;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel quản lý danh sách sinh viên, lọc dữ liệu và thông tin phân trang
    /// </summary>
    public class SinhVienListViewModel
    {
        public List<SinhVien> SinhViens { get; set; } = new();

        public string? SearchTerm { get; set; }

        public string? LopFilter { get; set; }

        public List<string> DanhSachLop { get; set; } = new();

        // Thuộc tính phục vụ phân trang (Pagination)
        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalRecords { get; set; }

        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / (PageSize > 0 ? PageSize : 10));

        public bool HasPreviousPage => PageIndex > 1;

        public bool HasNextPage => PageIndex < TotalPages;
    }
}
