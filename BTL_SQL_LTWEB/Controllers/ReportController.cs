using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using ClosedXML.Excel;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    /// <summary>
    /// Controller phụ trách phân hệ Báo cáo Tổng kết CLB chuyên sâu (Task 6.2)
    /// Tích hợp Stored Procedure sp_BaoCaoTongKetCLB, xuất bản in A4 và xuất file Excel (.xlsx)
    /// </summary>
    [Authorize(Roles = "ADMIN,CHU_NHIEM")]
    public class ReportController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<ReportController> _logger;

        public ReportController(IDbHelper dbHelper, ILogger<ReportController> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: /Report hoặc /Report/Index?maClb=STKT
        public async Task<IActionResult> Index(string? maClb)
        {
            var viewModel = await GetReportDataAsync(maClb);
            return View(viewModel);
        }

        // GET: /Report/ExportExcel?maClb=STKT
        public async Task<IActionResult> ExportExcel(string? maClb)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !string.IsNullOrWhiteSpace(maClb)
                && !string.Equals(maClb.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            var viewModel = await GetReportDataAsync(maClb);
            if (string.IsNullOrEmpty(viewModel.Overview.MaCLB))
            {
                TempData["ErrorMessage"] = "Không tìm thấy dữ liệu câu lạc bộ để xuất Excel!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Báo Cáo Tổng Kết");

                // BẬT hiển thị đường lưới ô
                ws.ShowGridLines = true;

                // Cấu hình font chữ toàn sheet
                ws.Style.Font.FontName = "Segoe UI";
                ws.Style.Font.FontSize = 10;

                // Thiết lập chiều rộng cố định chuẩn cho 7 cột (A đến G) - Tránh lỗi dãn cột STT
                ws.Column(1).Width = 8;   // STT
                ws.Column(2).Width = 18;  // Mã SV / Tên HĐ / Số QĐ
                ws.Column(3).Width = 24;  // Họ và tên / Mã HĐ / Ngày BH
                ws.Column(4).Width = 18;  // Chức vụ / Vai trò / Phân loại
                ws.Column(5).Width = 22;  // Nhiệm kỳ / Thời gian / Cấp ban hành
                ws.Column(6).Width = 20;  // SĐT / Kinh phí thực tế / Hình thức
                ws.Column(7).Width = 32;  // Email / Trạng thái / Nội dung

                // Bảng màu nhận diện thương hiệu chuẩn
                var navyBlue = XLColor.FromHtml("#1B365D");
                var utcBlue = XLColor.FromHtml("#0072BC");
                var sectionBg = XLColor.FromHtml("#E9ECEF");
                var zebraBg = XLColor.FromHtml("#F8F9FA");
                var borderColor = XLColor.FromHtml("#D3D3D3");
                var warningBg = XLColor.FromHtml("#FFF3CD");
                var mutedGray = XLColor.FromHtml("#6C757D");

                // 1. HEADER VĂN BẢN QUỐC HIỆU & ĐƠN VỊ
                ws.Row(1).Height = 20;
                var orgHeader = ws.Range("A1:C1");
                orgHeader.Merge();
                orgHeader.Value = "TRƯỜNG ĐH GIAO THÔNG VẬN TẢI - PHÂN HIỆU TP.HCM";
                orgHeader.Style.Font.Bold = true;
                orgHeader.Style.Font.FontSize = 10;
                orgHeader.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                orgHeader.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                var countryHeader = ws.Range("E1:G1");
                countryHeader.Merge();
                countryHeader.Value = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM";
                countryHeader.Style.Font.Bold = true;
                countryHeader.Style.Font.FontSize = 10;
                countryHeader.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                countryHeader.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Row(2).Height = 20;
                var youthUnionHeader = ws.Range("A2:C2");
                youthUnionHeader.Merge();
                youthUnionHeader.Value = "ĐOÀN TNCS HỒ CHÍ MINH - HỘI SINH VIÊN";
                youthUnionHeader.Style.Font.Bold = true;
                youthUnionHeader.Style.Font.FontSize = 10;
                youthUnionHeader.Style.Font.FontColor = utcBlue;
                youthUnionHeader.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                youthUnionHeader.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                var mottoHeader = ws.Range("E2:G2");
                mottoHeader.Merge();
                mottoHeader.Value = "Độc lập - Tự do - Hạnh phúc";
                mottoHeader.Style.Font.Bold = true;
                mottoHeader.Style.Font.FontSize = 10;
                mottoHeader.Style.Font.Underline = XLFontUnderlineValues.Single;
                mottoHeader.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                mottoHeader.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Row(3).Height = 12;

                // 2. TIÊU ĐỀ BÁO CÁO
                ws.Row(4).Height = 28;
                var titleRange = ws.Range("A4:G4");
                titleRange.Merge();
                titleRange.Value = "BÁO CÁO TỔNG KẾT HOẠT ĐỘNG VÀ ĐÁNH GIÁ TỔ CHỨC";
                titleRange.Style.Font.Bold = true;
                titleRange.Style.Font.FontSize = 15;
                titleRange.Style.Font.FontColor = navyBlue;
                titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                titleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Row(5).Height = 22;
                var subTitleRange = ws.Range("A5:G5");
                subTitleRange.Merge();
                subTitleRange.Value = $"CÂU LẠC BỘ / ĐỘI / NHÓM: {viewModel.Overview.TenCLB.ToUpper()}";
                subTitleRange.Style.Font.Bold = true;
                subTitleRange.Style.Font.Italic = true;
                subTitleRange.Style.Font.FontSize = 12;
                subTitleRange.Style.Font.FontColor = utcBlue;
                subTitleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                subTitleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Row(6).Height = 20;
                var metaRange = ws.Range("A6:G6");
                metaRange.Merge();
                metaRange.Value = $"Mã CLB: {viewModel.Overview.MaCLB} | Ngày xuất báo cáo: {viewModel.NgayXuatBaoCao:dd/MM/yyyy HH:mm}";
                metaRange.Style.Font.Italic = true;
                metaRange.Style.Font.FontSize = 10;
                metaRange.Style.Font.FontColor = mutedGray;
                metaRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                metaRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Row(7).Height = 12;

                int currentRow = 8;

                // Helper kẻ tiêu đề phân mục (Sections)
                void WriteSectionHeader(string title)
                {
                    ws.Row(currentRow).Height = 26;
                    var secRange = ws.Range(currentRow, 1, currentRow, 7);
                    secRange.Merge();
                    secRange.Value = title;
                    secRange.Style.Font.Bold = true;
                    secRange.Style.Font.FontSize = 11;
                    secRange.Style.Font.FontColor = navyBlue;
                    secRange.Style.Fill.BackgroundColor = sectionBg;
                    secRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    secRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    secRange.Style.Alignment.Indent = 1;
                    secRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    secRange.Style.Border.OutsideBorderColor = borderColor;
                    currentRow++;
                }

                // Helper kẻ header bảng dữ liệu (Table Headers)
                void WriteTableHeaders(string[] headers)
                {
                    ws.Row(currentRow).Height = 25;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = ws.Cell(currentRow, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontSize = 10;
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Fill.BackgroundColor = navyBlue;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        cell.Style.Border.OutsideBorderColor = XLColor.White;
                    }
                    currentRow++;
                }

                // Helper áp dụng format dòng dữ liệu
                void ApplyDataRowStyle(int row, bool isEven)
                {
                    ws.Row(row).Height = 22;
                    var rowRange = ws.Range(row, 1, row, 7);
                    rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.OutsideBorderColor = borderColor;
                    rowRange.Style.Border.InsideBorderColor = borderColor;
                    if (isEven)
                    {
                        rowRange.Style.Fill.BackgroundColor = zebraBg;
                    }
                }

                // Helper thông báo khi bảng trống
                void WriteEmptyRow(string message)
                {
                    ws.Row(currentRow).Height = 22;
                    var emptyRange = ws.Range(currentRow, 1, currentRow, 7);
                    emptyRange.Merge();
                    emptyRange.Value = message;
                    emptyRange.Style.Font.Italic = true;
                    emptyRange.Style.Font.FontColor = mutedGray;
                    emptyRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    emptyRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    emptyRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    emptyRange.Style.Border.OutsideBorderColor = borderColor;
                    currentRow++;
                }

                // 3. PHẦN I: THÔNG TIN TỔNG QUAN & QUY MÔ TỔ CHỨC
                WriteSectionHeader("I. THÔNG TIN TỔNG QUAN & QUY MÔ TỔ CHỨC");

                void WriteInfoRow(string label1, object? val1, string label2, object? val2)
                {
                    ws.Row(currentRow).Height = 22;

                    // Label 1: Range(A:B)
                    var lbl1 = ws.Range(currentRow, 1, currentRow, 2);
                    lbl1.Merge();
                    lbl1.Value = label1;
                    lbl1.Style.Font.Bold = true;
                    lbl1.Style.Fill.BackgroundColor = zebraBg;
                    lbl1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    lbl1.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    lbl1.Style.Alignment.Indent = 1;

                    // Val 1: Range(C:D)
                    var v1 = ws.Range(currentRow, 3, currentRow, 4);
                    v1.Merge();
                    v1.Value = val1?.ToString() ?? "-";
                    v1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    v1.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    v1.Style.Alignment.Indent = 1;

                    // Label 2: Col E
                    var lbl2 = ws.Cell(currentRow, 5);
                    lbl2.Value = label2;
                    lbl2.Style.Font.Bold = true;
                    lbl2.Style.Fill.BackgroundColor = zebraBg;
                    lbl2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    lbl2.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    lbl2.Style.Alignment.Indent = 1;

                    // Val 2: Range(F:G)
                    var v2 = ws.Range(currentRow, 6, currentRow, 7);
                    v2.Merge();
                    v2.Value = val2?.ToString() ?? "-";
                    v2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    v2.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    v2.Style.Alignment.Indent = 1;

                    var fullRange = ws.Range(currentRow, 1, currentRow, 7);
                    fullRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    fullRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    fullRange.Style.Border.OutsideBorderColor = borderColor;
                    fullRange.Style.Border.InsideBorderColor = borderColor;

                    currentRow++;
                }

                WriteInfoRow("Tên tổ chức:", viewModel.Overview.TenCLB, "Mã định danh:", viewModel.Overview.MaCLB);
                WriteInfoRow("Phân loại mô hình:", viewModel.Overview.PhanLoai, "Trạng thái hoạt động:", viewModel.Overview.TrangThaiHoatDong);
                WriteInfoRow("Ngày thành lập:", viewModel.Overview.NgayThanhLap?.ToString("dd/MM/yyyy") ?? "-", "Cán bộ phụ trách:", $"{viewModel.Overview.CanBoPhuTrach} ({viewModel.Overview.ChucVuCB}) - {viewModel.Overview.SDTCB}");
                WriteInfoRow("Thành viên đang tham gia:", $"{viewModel.Overview.SoThanhVienDangThamGia} sinh viên", "Xếp loại Tích cực:", $"{viewModel.Overview.SoThanhVienTichCuc} thành viên");
                WriteInfoRow("Thành viên đã rời CLB:", $"{viewModel.Overview.SoThanhVienDaNghi} sinh viên", "Tổng kinh phí thực tế:", $"{viewModel.Overview.TongKinhPhiThucTe:N0} VNĐ");

                currentRow += 2;

                // 4. PHẦN II: BAN CHỦ NHIỆM ĐƯƠNG NHIỆM
                WriteSectionHeader("II. NHÂN SỰ BAN CHỦ NHIỆM ĐƯƠNG NHIỆM");
                WriteTableHeaders(new[] { "STT", "Mã SV", "Họ và tên", "Chức vụ", "Nhiệm kỳ", "Số điện thoại", "Email" });

                if (viewModel.ExecutiveBoard.Count > 0)
                {
                    int stt = 1;
                    foreach (var bcn in viewModel.ExecutiveBoard)
                    {
                        ws.Cell(currentRow, 1).Value = stt;
                        ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 2).Value = bcn.MaSV;
                        ws.Cell(currentRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 3).Value = bcn.HoTenSV;
                        ws.Cell(currentRow, 3).Style.Font.Bold = true;
                        ws.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        ws.Cell(currentRow, 3).Style.Alignment.Indent = 1;

                        ws.Cell(currentRow, 4).Value = bcn.ChucVu;
                        ws.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 5).Value = bcn.NhiemKy ?? "2024-2025";
                        ws.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 6).Value = bcn.SDT ?? "-";
                        ws.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 7).Value = bcn.Email ?? "-";
                        ws.Cell(currentRow, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        ws.Cell(currentRow, 7).Style.Alignment.Indent = 1;

                        ApplyDataRowStyle(currentRow, stt % 2 == 0);
                        stt++;
                        currentRow++;
                    }
                }
                else
                {
                    WriteEmptyRow("Chưa ghi nhận thông tin Ban chủ nhiệm đương nhiệm trong hệ thống.");
                }

                currentRow += 2;

                // 5. PHẦN III: CÁC HOẠT ĐỘNG, SỰ KIỆN ĐÃ THAM GIA TỔ CHỨC
                WriteSectionHeader("III. CÁC HOẠT ĐỘNG, SỰ KIỆN ĐÃ THAM GIA TỔ CHỨC");
                WriteTableHeaders(new[] { "STT", "Mã HĐ", "Tên hoạt động / sự kiện", "Vai trò tổ chức", "Thời gian", "Kinh phí thực tế", "Trạng thái" });

                if (viewModel.Activities.Count > 0)
                {
                    int stt = 1;
                    foreach (var act in viewModel.Activities)
                    {
                        ws.Cell(currentRow, 1).Value = stt;
                        ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 2).Value = act.MaHD;
                        ws.Cell(currentRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 3).Value = act.TenHD;
                        ws.Cell(currentRow, 3).Style.Font.Bold = true;
                        ws.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        ws.Cell(currentRow, 3).Style.Alignment.Indent = 1;

                        ws.Cell(currentRow, 4).Value = act.VaiTroToChuc ?? "Đơn vị phối hợp";
                        ws.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 5).Value = $"{act.NgayBatDau:dd/MM/yyyy} - {act.NgayKetThuc:dd/MM/yyyy}";
                        ws.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        var cellKp = ws.Cell(currentRow, 6);
                        cellKp.Value = act.NganSachThucTe ?? 0;
                        cellKp.Style.NumberFormat.Format = "#,##0 \"VNĐ\"";
                        cellKp.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                        ws.Cell(currentRow, 7).Value = act.TrangThai ?? "Đã duyệt";
                        ws.Cell(currentRow, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ApplyDataRowStyle(currentRow, stt % 2 == 0);
                        stt++;
                        currentRow++;
                    }

                    // Dòng tổng cộng kinh phí
                    ws.Row(currentRow).Height = 25;
                    var lblTotalRange = ws.Range(currentRow, 1, currentRow, 5);
                    lblTotalRange.Merge();
                    lblTotalRange.Value = "TỔNG CỘNG KINH PHÍ GIẢI NGÂN:";
                    lblTotalRange.Style.Font.Bold = true;
                    lblTotalRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    lblTotalRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    var cellTotalKp = ws.Cell(currentRow, 6);
                    cellTotalKp.Value = viewModel.Overview.TongKinhPhiThucTe;
                    cellTotalKp.Style.NumberFormat.Format = "#,##0 \"VNĐ\"";
                    cellTotalKp.Style.Font.Bold = true;
                    cellTotalKp.Style.Fill.BackgroundColor = warningBg;
                    cellTotalKp.Style.Font.FontColor = XLColor.FromHtml("#B02A37");
                    cellTotalKp.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    cellTotalKp.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell(currentRow, 7).Value = "";

                    var totalRange = ws.Range(currentRow, 1, currentRow, 7);
                    totalRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    totalRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    totalRange.Style.Border.OutsideBorderColor = borderColor;
                    totalRange.Style.Border.InsideBorderColor = borderColor;
                    currentRow++;
                }
                else
                {
                    WriteEmptyRow("Chưa tham gia tổ chức sự kiện nào trong học kỳ hiện tại.");
                }

                currentRow += 2;

                // 6. PHẦN IV: QUYẾT ĐỊNH KHEN THƯỞNG & KỶ LUẬT TẬP THỂ
                WriteSectionHeader("IV. QUYẾT ĐỊNH KHEN THƯỞNG & KỶ LUẬT TẬP THỂ");
                WriteTableHeaders(new[] { "STT", "Số quyết định", "Ngày ban hành", "Phân loại", "Cấp ban hành", "Hình thức", "Nội dung / Lý do" });

                if (viewModel.RewardsAndDisciplines.Count > 0)
                {
                    int stt = 1;
                    foreach (var rd in viewModel.RewardsAndDisciplines)
                    {
                        ws.Cell(currentRow, 1).Value = stt;
                        ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 2).Value = rd.SoQuyetDinh;
                        ws.Cell(currentRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 3).Value = rd.NgayCap.ToString("dd/MM/yyyy");
                        ws.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 4).Value = rd.LoaiQuyetDinh;
                        ws.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 5).Value = rd.CapBanHanh ?? "Đoàn trường";
                        ws.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 6).Value = rd.HinhThuc;
                        ws.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        ws.Cell(currentRow, 6).Style.Alignment.Indent = 1;

                        ws.Cell(currentRow, 7).Value = rd.LyDo ?? "-";
                        ws.Cell(currentRow, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        ws.Cell(currentRow, 7).Style.Alignment.Indent = 1;

                        ApplyDataRowStyle(currentRow, stt % 2 == 0);
                        stt++;
                        currentRow++;
                    }
                }
                else
                {
                    WriteEmptyRow("Tập thể chưa có quyết định khen thưởng hoặc kỷ luật nào phát sinh.");
                }

                currentRow += 2;

                // 7. KHỐI CHỮ KÝ XÁC NHẬN
                ws.Row(currentRow).Height = 22;
                var sign1Header = ws.Range(currentRow, 1, currentRow, 3);
                sign1Header.Merge();
                sign1Header.Value = "ĐẠI DIỆN BAN CHỦ NHIỆM";
                sign1Header.Style.Font.Bold = true;
                sign1Header.Style.Font.FontColor = navyBlue;
                sign1Header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sign1Header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                var sign2Header = ws.Range(currentRow, 5, currentRow, 7);
                sign2Header.Merge();
                sign2Header.Value = "XÁC NHẬN CỦA ĐOÀN TN - HỘI SINH VIÊN";
                sign2Header.Style.Font.Bold = true;
                sign2Header.Style.Font.FontColor = navyBlue;
                sign2Header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sign2Header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                currentRow++;

                ws.Row(currentRow).Height = 20;
                var sign1Sub = ws.Range(currentRow, 1, currentRow, 3);
                sign1Sub.Merge();
                sign1Sub.Value = "(Ký, ghi rõ họ tên)";
                sign1Sub.Style.Font.Italic = true;
                sign1Sub.Style.Font.FontSize = 9;
                sign1Sub.Style.Font.FontColor = mutedGray;
                sign1Sub.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sign1Sub.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                var sign2Sub = ws.Range(currentRow, 5, currentRow, 7);
                sign2Sub.Merge();
                sign2Sub.Value = "(Ký, đóng dấu và ghi rõ họ tên)";
                sign2Sub.Style.Font.Italic = true;
                sign2Sub.Style.Font.FontSize = 9;
                sign2Sub.Style.Font.FontColor = mutedGray;
                sign2Sub.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sign2Sub.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                currentRow++;

                // Cách 3 dòng trống để ký tên
                for (int s = 0; s < 3; s++)
                {
                    ws.Row(currentRow).Height = 18;
                    currentRow++;
                }

                // Dòng tên người ký
                ws.Row(currentRow).Height = 24;
                var sign1Name = ws.Range(currentRow, 1, currentRow, 3);
                sign1Name.Merge();
                sign1Name.Value = viewModel.ExecutiveBoard.FirstOrDefault(x => x.ChucVu == "Chủ nhiệm")?.HoTenSV 
                    ?? viewModel.ExecutiveBoard.FirstOrDefault()?.HoTenSV 
                    ?? "Chủ nhiệm CLB";
                sign1Name.Style.Font.Bold = true;
                sign1Name.Style.Font.FontSize = 11;
                sign1Name.Style.Font.FontColor = navyBlue;
                sign1Name.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sign1Name.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                var sign2Name = ws.Range(currentRow, 5, currentRow, 7);
                sign2Name.Merge();
                sign2Name.Value = viewModel.Overview.CanBoPhuTrach ?? "Cán bộ Phụ trách Đoàn - Hội";
                sign2Name.Style.Font.Bold = true;
                sign2Name.Style.Font.FontSize = 11;
                sign2Name.Style.Font.FontColor = navyBlue;
                sign2Name.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sign2Name.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                // BỎ HOÀN TOÀN lệnh ws.Columns().AdjustToContents(); để giữ nguyên tỷ lệ cột cố định chuẩn

                // Lưu ra Stream và trả về File
                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                string fileName = $"BaoCao_{viewModel.Overview.MaCLB}_{DateTime.Now:yyyyMMdd}.xlsx";
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi xuất file Excel báo cáo tổng kết CLB {MaCLB}", maClb);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index), new { maClb });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xuất file Excel báo cáo tổng kết CLB {MaCLB}", maClb);
                TempData["ErrorMessage"] = "Không thể xuất file Excel do xảy ra lỗi hệ thống. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index), new { maClb });
            }
        }

        private string? GetScopedClubId()
        {
            if (User.IsInRole("CHU_NHIEM"))
            {
                string? maClb = User.FindFirst("MaCLB")?.Value;
                return string.IsNullOrWhiteSpace(maClb) ? "__NONE__" : maClb.Trim();
            }
            return null;
        }

        // Helper nạp dữ liệu báo cáo tổng kết dùng chung
        private async Task<ClubReportViewModel> GetReportDataAsync(string? maClb)
        {
            var viewModel = new ClubReportViewModel();

            try
            {
                string? scopedMaClb = GetScopedClubId();

                // 1. Tải danh sách CLB / Đội / Nhóm cho Dropdown lựa chọn (Data Scoping theo MaCLB nếu là CHU_NHIEM)
                string clubsQuery = @"
                    SELECT MaCLB, TenCLB, PhanLoai
                    FROM CLB_DOI_NHOM
                    WHERE (@ScopedMaCLB IS NULL OR MaCLB = @ScopedMaCLB)
                    ORDER BY TenCLB ASC";
                var dtClubs = await _dbHelper.ExecuteQueryAsync(clubsQuery, new[]
                {
                    new SqlParameter("@ScopedMaCLB", (object?)scopedMaClb ?? DBNull.Value)
                });

                foreach (DataRow r in dtClubs.Rows)
                {
                    string id = r["MaCLB"].ToString()!;
                    string name = r["TenCLB"].ToString()!;
                    string cat = r["PhanLoai"].ToString()!;
                    viewModel.ClubList.Add(new SelectListItem
                    {
                        Value = id,
                        Text = $"{name} ({cat} - {id})"
                    });
                }

                // Nếu là CHU_NHIEM, ép báo cáo đúng CLB của mình; ngược lại chọn theo tham số hoặc CLB đầu tiên
                string selectedMaCLB = !string.IsNullOrEmpty(scopedMaClb)
                    ? scopedMaClb
                    : (string.IsNullOrWhiteSpace(maClb)
                        ? (viewModel.ClubList.Count > 0 ? viewModel.ClubList[0].Value : string.Empty)
                        : maClb.Trim());

                viewModel.SelectedMaCLB = selectedMaCLB;

                if (!string.IsNullOrEmpty(selectedMaCLB))
                {
                    // 2. Thực thi Stored Procedure sp_BaoCaoTongKetCLB nhận về DataSet 4 Tables
                    var spParam = new[] { new SqlParameter("@MaCLB", selectedMaCLB) };
                    var dataSet = await _dbHelper.ExecuteStoredProcedureDataSetAsync("sp_BaoCaoTongKetCLB", spParam);

                    // --- Table 0: Thông tin tổng quan CLB ---
                    if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {
                        var row0 = dataSet.Tables[0].Rows[0];
                        viewModel.Overview.MaCLB = row0["MaCLB"].ToString()!;
                        viewModel.Overview.TenCLB = row0["TenCLB"].ToString()!;
                        viewModel.Overview.PhanLoai = row0["PhanLoai"].ToString()!;
                        viewModel.Overview.NgayThanhLap = row0["NgayThanhLap"] != DBNull.Value 
                            ? Convert.ToDateTime(row0["NgayThanhLap"]) 
                            : null;
                        viewModel.Overview.TrangThaiHoatDong = row0["TrangThaiHoatDong"].ToString()!;
                        viewModel.Overview.CanBoPhuTrach = row0["CanBoPhuTrach"] != DBNull.Value 
                            ? row0["CanBoPhuTrach"].ToString() 
                            : null;
                        viewModel.Overview.ChucVuCB = row0["ChucVu"] != DBNull.Value 
                            ? row0["ChucVu"].ToString() 
                            : null;
                        viewModel.Overview.SDTCB = row0["SDT"] != DBNull.Value 
                            ? row0["SDT"].ToString() 
                            : null;
                    }

                    // --- Table 1: Thống kê số lượng thành viên ---
                    if (dataSet.Tables.Count > 1 && dataSet.Tables[1].Rows.Count > 0)
                    {
                        var row1 = dataSet.Tables[1].Rows[0];
                        viewModel.Overview.SoThanhVienDangThamGia = row1["DangThamGia"] != DBNull.Value 
                            ? Convert.ToInt32(row1["DangThamGia"]) 
                            : 0;
                        viewModel.Overview.SoThanhVienDaNghi = row1["DaNghi"] != DBNull.Value 
                            ? Convert.ToInt32(row1["DaNghi"]) 
                            : 0;
                        viewModel.Overview.SoThanhVienTichCuc = row1["SoThanhVienTichCuc"] != DBNull.Value 
                            ? Convert.ToInt32(row1["SoThanhVienTichCuc"]) 
                            : 0;
                    }

                    // --- Table 2: Các hoạt động đã tham gia tổ chức ---
                    decimal tongKinhPhi = 0;
                    if (dataSet.Tables.Count > 2)
                    {
                        foreach (DataRow r in dataSet.Tables[2].Rows)
                        {
                            decimal? tt = r["NganSachThucTe"] != DBNull.Value ? Convert.ToDecimal(r["NganSachThucTe"]) : null;
                            if (tt.HasValue) tongKinhPhi += tt.Value;

                            viewModel.Activities.Add(new ClubReportActivityViewModel
                            {
                                MaHD = r["MaHD"].ToString()!,
                                TenHD = r["TenHD"].ToString()!,
                                VaiTroToChuc = r["VaiTroToChuc"] != DBNull.Value ? r["VaiTroToChuc"].ToString() : null,
                                NgayBatDau = Convert.ToDateTime(r["NgayBatDau"]),
                                NgayKetThuc = Convert.ToDateTime(r["NgayKetThuc"]),
                                TrangThai = r["TrangThai"] != DBNull.Value ? r["TrangThai"].ToString() : null,
                                NganSachDuKien = r["NganSachDuKien"] != DBNull.Value ? Convert.ToDecimal(r["NganSachDuKien"]) : null,
                                NganSachThucTe = tt
                            });
                        }
                    }
                    viewModel.Overview.TongKinhPhiThucTe = tongKinhPhi;

                    // --- Table 3: Khen thưởng / Kỷ luật của CLB ---
                    if (dataSet.Tables.Count > 3)
                    {
                        foreach (DataRow r in dataSet.Tables[3].Rows)
                        {
                            viewModel.RewardsAndDisciplines.Add(new ClubReportRewardDisciplineViewModel
                            {
                                SoQuyetDinh = r["SoQuyetDinh"].ToString()!,
                                NgayCap = Convert.ToDateTime(r["NgayCap"]),
                                LoaiQuyetDinh = r["LoaiQuyetDinh"].ToString()!,
                                CapBanHanh = r["CapBanHanh"] != DBNull.Value ? r["CapBanHanh"].ToString() : null,
                                HinhThuc = r["HinhThuc"].ToString()!,
                                LyDo = r["LyDo"] != DBNull.Value ? r["LyDo"].ToString() : null
                            });
                        }
                    }

                    // 3. Tải danh sách Ban chủ nhiệm đương nhiệm của CLB
                    string leaderQuery = @"
                        SELECT lscv.MaSV, sv.HoTenSV, lscv.ChucVu, lscv.NhiemKy, sv.SDT, sv.Email
                        FROM LICH_SU_CHUC_VU lscv
                        JOIN SINH_VIEN sv ON lscv.MaSV = sv.MaSV
                        WHERE lscv.MaCLB = @MaCLB AND lscv.NgayKetThuc IS NULL AND lscv.ChucVu <> N'Thành viên'
                        ORDER BY 
                            CASE lscv.ChucVu
                                WHEN N'Chủ nhiệm' THEN 1
                                WHEN N'Phó chủ nhiệm' THEN 2
                                WHEN N'Trưởng ban' THEN 3
                                ELSE 4
                            END, sv.HoTenSV ASC";

                    var dtLeaders = await _dbHelper.ExecuteQueryAsync(leaderQuery, new[] { new SqlParameter("@MaCLB", selectedMaCLB) });
                    foreach (DataRow r in dtLeaders.Rows)
                    {
                        viewModel.ExecutiveBoard.Add(new ClubReportExecutiveMemberViewModel
                        {
                            MaSV = r["MaSV"].ToString()!,
                            HoTenSV = r["HoTenSV"].ToString()!,
                            ChucVu = r["ChucVu"].ToString()!,
                            NhiemKy = r["NhiemKy"] != DBNull.Value ? r["NhiemKy"].ToString() : null,
                            SDT = r["SDT"] != DBNull.Value ? r["SDT"].ToString() : null,
                            Email = r["Email"] != DBNull.Value ? r["Email"].ToString() : null
                        });
                    }
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tổng hợp báo cáo tổng kết CLB {MaCLB}", maClb);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tổng hợp báo cáo tổng kết CLB {MaCLB}", maClb);
                TempData["ErrorMessage"] = "Không thể tải báo cáo tổng kết do xảy ra lỗi hệ thống. Vui lòng liên hệ quản trị viên.";
            }

            return viewModel;
        }
    }
}
