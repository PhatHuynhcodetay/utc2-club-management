namespace BTL_SQL_LTWEB.Models.ViewModels
{
    /// <summary>
    /// ViewModel ánh xạ từng bản ghi từ View SQL `v_DanhSachThanhVienChiTiet`
    /// </summary>
    public class ClubMemberDetailViewModel
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTenSV { get; set; } = string.Empty;
        public string Phai { get; set; } = "Nam";
        public string MaLop { get; set; } = string.Empty;
        public string? SDT { get; set; }
        public string? Email { get; set; }
        public string MaCLB { get; set; } = string.Empty;
        public string TenCLB { get; set; } = string.Empty;
        public string PhanLoai { get; set; } = string.Empty;
        public DateTime NgayGiaNhap { get; set; }
        public DateTime? NgayRoiDi { get; set; }
        public string TrangThaiHoatDong { get; set; } = "Đang tham gia";
        public string? XepLoai { get; set; }
        public string ChucVuHienTai { get; set; } = "Thành viên";
        public string? NhiemKy { get; set; }

        // Thông tin lưu vết lý do rời CLB
        public string? HinhThucRoi { get; set; }
        public string? LyDoRoi { get; set; }
        public string? NguoiQuyetDinhRoi { get; set; }

        /// <summary>
        /// Nội dung hiển thị trong Bootstrap Tooltip khi thành viên ở trạng thái Đã nghỉ
        /// </summary>
        public string LeaveTooltipText
        {
            get
            {
                if (string.IsNullOrWhiteSpace(HinhThucRoi) && string.IsNullOrWhiteSpace(LyDoRoi))
                {
                    return "Đã nghỉ (Chưa ghi nhận lý do chi tiết)";
                }

                string hinhThuc = string.IsNullOrWhiteSpace(HinhThucRoi) ? "Rời CLB" : HinhThucRoi;
                string lyDo = string.IsNullOrWhiteSpace(LyDoRoi) ? "Không có mô tả" : LyDoRoi;
                string nguoiDuyet = string.IsNullOrWhiteSpace(NguoiQuyetDinhRoi) ? "Ban Chủ Nhiệm CLB" : NguoiQuyetDinhRoi;

                return $"{hinhThuc} - {lyDo} (Duyệt bởi: {nguoiDuyet})";
            }
        }

        /// <summary>
        /// Class màu sắc Bootstrap Badge cho Trạng thái hoạt động
        /// </summary>
        public string TrangThaiBadgeClass => TrangThaiHoatDong switch
        {
            "Đang tham gia" => "bg-success",
            "Tạm nghỉ" => "bg-warning text-dark",
            "Đã nghỉ" => "bg-secondary",
            _ => "bg-light text-dark border"
        };

        /// <summary>
        /// Class màu sắc Bootstrap Badge cho Xếp loại hoạt động
        /// </summary>
        public string XepLoaiBadgeClass => XepLoai switch
        {
            "Tích cực" => "bg-primary",
            "Khá" => "bg-info text-dark",
            "Trung bình" => "bg-warning text-dark",
            "Kém" => "bg-danger",
            _ => "bg-secondary"
        };

        /// <summary>
        /// Class màu sắc Bootstrap Badge cho Chức vụ
        /// </summary>
        public string ChucVuBadgeClass => ChucVuHienTai switch
        {
            "Chủ nhiệm" => "bg-danger",
            "Phó chủ nhiệm" => "bg-warning text-dark",
            "Trưởng ban" => "bg-primary",
            "Thành viên" => "bg-light text-dark border",
            _ => "bg-info text-dark"
        };
    }
}
