using Microsoft.AspNetCore.Mvc.Rendering;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// Mục dữ liệu sinh viên công khai dành cho Khách (chỉ chứa 4 trường được phép công khai)
    /// </summary>
    public class PublicStudentLookupItem
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTenSV { get; set; } = string.Empty;
        public string? MaLop { get; set; }
        public List<string> ActiveClubs { get; set; } = new();
    }

    /// <summary>
    /// ViewModel trang Tra cứu Sinh viên công khai cho Khách / Sinh viên
    /// </summary>
    public class PublicStudentLookupViewModel
    {
        public string? SearchTerm { get; set; }
        public string? LopFilter { get; set; }
        public string? ClbFilter { get; set; }
        public List<string> DanhSachLop { get; set; } = new();
        public List<SelectListItem> DanhSachClb { get; set; } = new();
        public List<PublicStudentLookupItem> Results { get; set; } = new();
        public bool HasSearched { get; set; }

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / (PageSize > 0 ? PageSize : 10));
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
    }
}

