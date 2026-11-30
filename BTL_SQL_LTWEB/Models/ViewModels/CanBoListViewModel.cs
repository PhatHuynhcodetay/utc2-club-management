using BTL_SQL_LTWEB.Models.Entities;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel hỗ trợ danh sách, tìm kiếm và lọc cán bộ
    /// </summary>
    public class CanBoListViewModel
    {
        public List<CanBo> CanBos { get; set; } = new();

        public string? SearchTerm { get; set; }

        public string? DonViFilter { get; set; }

        public List<string> DanhSachDonVi { get; set; } = new();

        public int TongSoCanBo => CanBos.Count;
    }
}
