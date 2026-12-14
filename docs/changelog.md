# NHẬT KÝ THAY ĐỔI (CHANGELOG)

Tất cả các thay đổi đáng chú ý của dự án **Hệ thống Quản lý CLB / Đội / Nhóm UTC2** sẽ được ghi lại trong tài liệu này.

Định dạng dựa trên [Keep a Changelog](https://keepachangelog.com/vi/1.0.0/), và dự án này tuân thủ theo [Semantic Versioning](https://semver.org/lang/vi/).

---

## [Chưa phát hành] - Kế hoạch các phiên bản tiếp theo

### Đã hoàn thành (Done)
- Nâng cấp UX danh sách sự kiện trên Dashboard & `/Activity`:
  + Tăng giới hạn widget Dashboard của `ADMIN` lên `TOP 20`, bổ sung `.dashboard-event-scroll` (`max-height: 360px; overflow-y: auto;` kèm sticky header) trong `_AdminDashboardPartial.cshtml`, `_ClubLeaderDashboardPartial.cshtml` và `wwwroot/css/site.css`.
  + Cập nhật nút điều hướng sang `/Activity?statusFilter=UPCOMING_PENDING`, hỗ trợ lọc nhóm `UPCOMING_PENDING` (`Chờ duyệt`, `Sắp diễn ra`, `Đang diễn ra`) trong `ActivityController.Index` và `Views/Activity/Index.cshtml`, đồng thời sửa `ActivityListViewModel.SoDaDuyet` đếm đúng các sự kiện `Sắp diễn ra`, `Đang diễn ra`, `Đã duyệt`.
- Giới hạn hiển thị tối đa 3 CLB tiêu biểu trên Trang chủ Khách tham quan (`Views/Home/_GuestLandingPartial.cshtml`) kèm nút `Xem tất cả CLB / Đội / Nhóm (@guest.FeaturedClubs.Count)` trỏ tới `/Club`.
- Tạo và thực thi `Database/Migration_10_SeedUpcomingEvents.sql` (UTF-8 BOM, idempotent): bổ sung 5 sự kiện công khai `Sắp diễn ra` (`HD12`–`HD16`, từ `12/12/2026` đến `17/01/2027`) kèm phân công `TO_CHUC`, giữ nguyên `10` sự kiện `Đã hoàn thành` và `155.700.000 đ`.
- Sửa lỗi Responsive màn hình nhỏ (`<= 991.98px`, `375px`) và hoạt động nút 3 gạch `#sidebarToggle` (`wwwroot/css/site.css`, `wwwroot/js/site.js`):
  + Đồng bộ class `sidebar-open` trên `#sidebar` (`z-index: 1045`) và `#sidebarOverlay` (`z-index: 1040`) cho mobile/tablet, `sidebar-collapsed` cho desktop (`>= 992px`), kèm dọn dẹp trạng thái khi `window.resize`.
  + Triệt tiêu tràn ngang trên màn hình `375px`: `overflow-x: hidden` toàn trang, rút gọn tiêu đề `.utc-brand-text` bằng `text-overflow: ellipsis`, ẩn `.utc-sub-title` dưới `576px`, và bổ sung `min-width: 0` cho `.utc-main-content`, `.row > *`, thẻ KPI và `<canvas>` Chart.js.
- Tinh chỉnh UI/UX phân tách nhãn điều hướng theo vai trò (`Views/Shared/_Layout.cshtml`, `Views/Home/Index.cshtml`, `Views/Home/_GuestLandingPartial.cshtml`): hiển thị `CỔNG THÔNG TIN CLB - ĐỘI - NHÓM UTC2` và ngôn ngữ cổng thông tin cho Sinh viên & Khách, ẩn cụm `SINH VIÊN & THÀNH VIÊN` / `Tra cứu Sinh viên`, gỡ nút `Tra cứu thành viên CLB` trên Hero Banner và siết quyền `[Authorize(Roles = "ADMIN,CHU_NHIEM")]` cho `StudentController.PublicSearch`.
- Tự kiểm toán giao diện và xuất tài liệu `docs/UI_UX_AUDIT.md` (kiến trúc 4 Portal, bảng ánh xạ UI Pattern cho toàn bộ màn hình, từ khóa tham chiếu và checklist tự kiểm thử).
- Tạo và thực thi `Database/Migration_09_EnrichMockData.sql` (UTF-8 BOM, idempotent): cập nhật mô tả chi tiết cho 9 CLB/Đội/Nhóm; phân bổ toàn bộ `814` sinh viên chưa tham gia vào `THAM_GIA` (`929` lượt, đưa số sinh viên chưa tham gia CLB về `0`), bổ sung `929` dòng `LICH_SU_CHUC_VU` (giữ nguyên `9` Chủ nhiệm đương nhiệm) và `295` lượt `DIEM_DANH` cho `HD01`–`HD10` (`35` lượt/sự kiện), giữ nguyên `57` tài khoản `TAI_KHOAN` và `10` sự kiện hoàn thành (`155.700.000 đ`).
- Nâng cấp mục thống kê kinh phí & hoạt động bằng biểu đồ tương tác trên Dashboard (`HomeController.GetBudgetAnalytics`, `GetBudgetDrilldown`, `ExportBudgetAnalyticsExcel`, `_BudgetAnalyticsPartial.cshtml`, `wwwroot/js/site.js`, `wwwroot/css/site.css`):
  + Phân quyền `[Authorize(Roles = "ADMIN,CHU_NHIEM")]`, khóa phạm vi CLB của `CHU_NHIEM` theo Claim `MaCLB`, tính số liệu toàn trường trực tiếp trên `HOAT_DONG` (chống trùng sự kiện đồng tổ chức).
  + Bộ lọc đa chiều (khung thời gian `year2026`/`thisQuarter`/`thisMonth`/`all`/`custom`, CLB, loại hình, trạng thái), tự động gom nhóm theo ngày (`<= 31 ngày`) hoặc tháng (`> 31 ngày`) theo múi giờ `UTC+7` và so sánh kỳ liền trước.
  + Biểu đồ kết hợp Chart.js (2 trục tung, tooltip chi tiết tỷ trọng `%` & lượt điểm danh), 4 thẻ KPI đối chiếu nhanh, drill-down modal khi click cột, xuất ảnh `.PNG` và xuất Excel `.XLSX` 2 sheet qua `ClosedXML`.
- Lọc động dropdown CLB theo đúng CLB sinh viên đang tham gia (`RewardDisciplineController.GetStudentClubs`, `Views/RewardDiscipline/Create.cshtml`, `wwwroot/js/site.js`) và hỗ trợ áp dụng kỷ luật đồng loạt cho `ALL` CLB đang tham gia trong `ExecuteTransactionAsync`.
- Chống trùng địa điểm và khoảng ngày tổ chức giữa các sự kiện (`ActivityController.FindConflictingActivityAsync`) tại cả 3 action `Create`, `Edit` và `Approve`.
- Bổ sung xác thực lại mật khẩu Admin (Step-up Authentication lưu Session 10 phút) tại `AccountManagementController` (`VerifyAdminPassword`, `LockSensitiveView`, kiểm tra bắt buộc khi `ResetPassword`) và che/mở thông tin mật khẩu trên `Views/AccountManagement/Index.cshtml`.
- Bổ sung phân hệ Quản lý Tài khoản cho `ADMIN` (`AccountManagementController`, `AccountManagementViewModel`, `Views/AccountManagement/Index.cshtml`, `Views/Shared/_Layout.cshtml`, `wwwroot/js/site.js`): thống kê tài khoản theo vai trò và trạng thái đổi mật khẩu, lọc đa chiều, và chức năng Đặt lại mật khẩu (chặn tự reset, băm bằng `IPasswordService`, đặt `BatBuocDoiMatKhau = 1`).
- Viết lại tài liệu tổng quan `docs/PROJECT_OVERVIEW.md` dựa trên truy vấn trực tiếp metadata SQL Server (`sys.check_constraints`, `sys.triggers`, `sys.objects`, `sys.indexes`) và mã nguồn hiện hành, bổ sung mục Hạn chế đã biết & Hướng mở rộng phát triển.
- Đồng bộ quyết định Kỷ luật cá nhân với trạng thái thành viên (`RewardDisciplineController`, `Views/RewardDiscipline/Create.cshtml`, `wwwroot/js/site.js`): hỗ trợ chọn CLB áp dụng kỷ luật; tự động gọi `sp_CapNhatRoiCLB` trong transaction khi buộc thôi sinh hoạt / buộc rời / khai trừ, hoặc đóng `LICH_SU_CHUC_VU` và chuyển `THAM_GIA.TrangThaiHoatDong = N'Tạm nghỉ'` khi đình chỉ.
- Bổ sung `Edit` (GET/POST) và `Delete` (POST) cho phân hệ Khen thưởng - Kỷ luật (`RewardDisciplineController`, `Views/RewardDiscipline/Edit.cshtml`, `Views/RewardDiscipline/Index.cshtml`).
- Khóa quyền sửa 4 trường quản trị gốc CLB (`MaCB`, `PhanLoai`, `TrangThaiHoatDong`, `NgayThanhLap`) đối với `CHU_NHIEM` ở cả giao diện (`Views/Club/Edit.cshtml`) và server-side (`ClubController.Edit` POST).
- Tự động sinh số hiệu văn bản `MMyyyy/BC-<MaCLB>` trên Báo cáo tổng kết A4 (`Views/Report/Index.cshtml`).
- Bổ sung kiểm tra trùng địa điểm giữa Lịch sinh hoạt tuần và Sự kiện (`HOAT_DONG`) trong `ScheduleController.Create` và `ScheduleController.Edit`.
- Bổ sung trang Chi tiết (`ActivityController.Details`, `Views/Activity/Details.cshtml` ẩn ngân sách với Sinh viên/Khách) và Xóa (`ActivityController.Delete`, modal trên `Views/Activity/Index.cshtml`).
- Tạo DbHelper hỗ trợ gọi Stored Procedure và bẫy SqlException.
- Thiết kế giao diện _Layout.cshtml và site.css chuẩn nhận diện UTC2 (#211747, #F7B928, #0072BC), hỗ trợ sidebar responsive và flash message TempData.
- Tách toàn bộ tương tác giao diện client-side sang `wwwroot/js/site.js` và cấm inline CSS/JS trong các file `.cshtml` theo quy tắc dự án mới.
- Hoàn thiện CRUD và tìm kiếm cho phân hệ Quản lý Cán bộ (CAN_BO).
- Hoàn thiện CRUD Sinh viên với tính năng phân trang, lọc theo Mã/Tên/Lớp và validate email/SĐT.
- Hoàn thiện phân hệ CLB/Đội/Nhóm với 2 chế độ Card/Table, tích hợp view thống kê v_ThongKeTongQuanCLB và liên kết cán bộ phụ trách.
- Hoàn thiện phân hệ Thời khóa biểu sinh hoạt với view v_LichSinhHoatToanTruong và đầy đủ chức năng Thêm/Sửa/Xóa.
- Tạo ClubMemberController, hiển thị danh sách thành viên chi tiết từ view v_DanhSachThanhVienChiTiet kèm bộ lọc đa chiều.
- Triển khai nghiệp vụ Tiếp nhận thành viên mới qua Stored Procedure sp_ThemThanhVienCLB và bẫy lỗi trùng lặp tham gia.
- Triển khai nghiệp vụ Cho thành viên rời CLB qua Stored Procedure sp_CapNhatRoiCLB và chốt lịch sử chức vụ.
- Khắc phục lỗi xung đột giữa Stored Procedure sp_CapNhatRoiCLB và Trigger TRG_KiemTraDieuKienBoNhiem khi cho thành viên rời CLB (ghi nhận vào troubleshooting.md).
- Hoàn thiện chức năng Bổ nhiệm Ban chủ nhiệm, xử lý lịch sử chức vụ và bẫy lỗi xếp loại từ trigger TRG_KiemTraDieuKienBoNhiem.
- Hoàn thiện ActivityController: Danh sách, lọc theo function fn_DanhSachHoatDongTrongKhoang, lập kế hoạch và bẫy lỗi Trigger thời gian/kinh phí.
- Triển khai quy trình phê duyệt/từ chối kế hoạch hoạt động qua Stored Procedure sp_DuyetHoatDong.
- Hoàn thiện AttendanceController: Điểm danh sự kiện theo ngày, gọi sp_GhiNhanDiemDanh và bẫy lỗi Trigger TRG_KiemTraNgayDiemDanh.
- Tối ưu UX chọn ngày điểm danh: thay thế tab ngày bằng Dropdown thông minh kèm bộ điều hướng Previous/Next.
- Sửa lỗi logic điểm danh: phân biệt rõ ngày chưa điểm danh (trạng thái rỗng, đếm 0) và ngày đã điểm danh.
- Bổ sung thống kê trạng thái Có phép và chuẩn hóa bộ đếm tiến độ điểm danh theo sinh viên.
- Hoàn thiện phân hệ Khen thưởng - Kỷ luật: hiển thị danh sách đa đối tượng, form ban hành quyết định với toggle Cá nhân/Tập thể và bẫy lỗi Check Constraint.
- Hoàn thiện trang Portfolio sinh viên (/Student/Details) với timeline hoạt động và tích hợp hàm fn_LichSuSinhVienToanDien, fn_DanhGiaTichCucSinhVien.
- Khắc phục lỗi font tiếng Việt hiển thị dấu hỏi (Hi?n t?i) trên dòng thời gian hoạt động do hàm ISNULL ép kiểu non-Unicode VARCHAR trong SQL Server.
- Hoàn thiện Dashboard trang chủ (/Home/Index): 4 thẻ KPI, biểu đồ Chart.js cơ cấu CLB và danh sách sự kiện/lịch sinh hoạt.
- Đồng bộ nhãn hiển thị số liệu thành viên: phân định rõ 55 lượt thành viên hoạt động, 52 sinh viên thực tế và 62 hồ sơ lịch sử.
- Hoàn thiện ReportController: tích hợp Stored Procedure sp_BaoCaoTongKetCLB đọc 4 tập DataSet và giao diện in ấn A4.
- Bổ sung chức năng xuất báo cáo tổng kết CLB ra file Excel (.xlsx) sử dụng ClosedXML.
- Thiết kế lại toàn diện layout file Excel báo cáo: cố định tỷ lệ cột, kẻ viền thẩm mỹ, đồng bộ màu sắc và căn chỉnh dữ liệu chuyên nghiệp.
- Nghiệm thu toàn diện hệ thống: 100% CSDL (Views, SP, Functions, Triggers) đã tích hợp hoàn chỉnh và vượt qua các ca kiểm thử biên.
- Biên soạn Sách Hướng dẫn sử dụng & Đặc tả chức năng hệ thống hoàn chỉnh tại `docs/user_guide.md` (gồm 8 chương bao quát 100% quy trình vận hành và ma trận CSDL).
- Nâng cấp nghiệp vụ lưu vết lý do rời CLB (Tự nguyện xin rút & Buộc thôi sinh hoạt): bổ sung cột `HinhThucRoi`, `LyDoRoi`, `NguoiQuyetDinhRoi` vào bảng `THAM_GIA`, cập nhật View `v_DanhSachThanhVienChiTiet` và Stored Procedure `sp_CapNhatRoiCLB` (vẫn giữ đúng thứ tự chốt `LICH_SU_CHUC_VU` trước khi cập nhật `THAM_GIA`), nâng cấp Modal Quick Tags và Tooltip hiển thị lý do trên `/ClubMember`.
- Tạo script làm giàu dữ liệu sinh viên đa ngành đa khóa (`BTL_SQL_LTWEB/Database/Seed_SinhVien_MultiClasses.sql`) gồm 770 sinh viên thuộc 12 lớp tiêu biểu từ Khóa 63 đến Khóa 67 với cú pháp phòng vệ `IF NOT EXISTS`, bảo toàn nguyên vẹn dữ liệu thành viên CLB và 3 chỉ số KPI chuẩn.
- Triển khai Phân quyền 3 Portal người dùng (`ADMIN`, `CHU_NHIEM`, `SINH_VIEN`) qua Cookie Authentication và bảng `TAI_KHOAN`:
  + Bổ sung bảng `TAI_KHOAN` và 3 tài khoản mẫu (`admin_doan`, `bcn_gdt`, `sv_phat`) vào `QuanLyCLB_Doi_Nhom_UTC2_HuynhTanPhat.sql`.
  + Cấu hình Cookie Authentication trong `Program.cs`, tạo `AccountController.cs` (Login, Logout, AccessDenied và `QuickSwitch` 1-Click) kèm Views.
  + Áp dụng `[Authorize]` và Data Scoping theo `MaCLB` / `MaSV` trên `OfficerController`, `ClubMemberController`, `ActivityController`, `AttendanceController`, `ReportController`, `ClubController`, `ScheduleController`, `RewardDisciplineController`, `StudentController`.
  + Tích hợp thanh Role Switcher Demo 1-Click lên Top Header, phân quyền Sidebar trong `_Layout.cshtml` và ẩn nút thao tác theo vai trò trên các Razor Views.
- Tinh chỉnh trải nghiệm cổng công khai cho `SINH_VIEN` / Khách: ẩn số liệu kinh phí tài chính trên Dashboard & Chart.js, thay thế thông tin kinh phí trên Card CLB bằng đoạn giới thiệu mục đích + Modal `Xem giới thiệu CLB`, bổ sung trang `/Student/PublicSearch` cho Khách tra cứu sinh viên (chỉ hiển thị MSSV, Họ tên, Lớp, CLB đang tham gia; không tự động đăng nhập tài khoản SV), và chuyển `/RewardDiscipline` thành `Bảng Vàng Biểu Dương Khen Thưởng` (ẩn quyết định kỷ luật).
- Nâng cấp Trang chủ (`/Home/Index`) phân tách hoàn toàn 4 không gian trải nghiệm theo đúng vai trò người dùng (Portals):
  + **Portal Admin Đoàn - Hội (`_AdminDashboardPartial.cshtml`)**: Giữ nguyên Dashboard thống kê & điều hành vĩ mô toàn trường (4 KPI lớn, 2 biểu đồ Chart.js cơ cấu/quy mô, sự kiện sắp diễn ra kèm trạng thái Chờ duyệt và lịch sinh hoạt hôm nay).
  + **Portal Ban Chủ Nhiệm CLB (`_ClubLeaderDashboardPartial.cshtml`)**: Điều hành nội bộ độc quyền CLB quản lý (Data Scoping theo `MaCLB`), hiển thị 4 KPI nội bộ (Thành viên hoạt động, Nhân sự BCN, Sự kiện CLB, Kinh phí thực tế qua hàm `fn_TongKinhPhiThucTeCLB`), 2 biểu đồ Chart.js nội bộ (`bcnXepLoaiChart` và `bcnDiemDanhChart`), danh sách sự kiện CLB kèm nút Điểm danh nhanh và lịch sinh hoạt tuần của riêng CLB.
  + **Portal Sinh viên (`_StudentPortalPartial.cshtml`)**: Không gian cá nhân hóa theo `MaSV`, gồm Welcome Banner (Họ tên, MSSV, Lớp, Huy hiệu `fn_DanhGiaTichCucSinhVien`, nút xem Portfolio), 3 chỉ số cá nhân (CLB đang sinh hoạt, Buổi sự kiện có mặt qua `fn_DemSoBuoiCoMatSinhVien`, Khen thưởng đạt được), danh sách CLB của tôi và sự kiện/lịch sinh hoạt sắp tới chỉ thuộc các CLB mà sinh viên đang tham gia.
  + **Portal Khách tham quan (`_GuestLandingPartial.cshtml`)**: Landing Page công khai chuẩn nhận diện UTC2 (#211747, #F7B928, #0072BC), Hero Banner giới thiệu phong trào, form tìm kiếm CLB nhanh, lưới giới thiệu các CLB tiêu biểu (không lộ kinh phí/thành viên), khối sự kiện và lịch sinh hoạt công khai toàn trường.
  + Bổ sung logic khởi tạo an toàn biểu đồ Chart.js nội bộ trong `site.js` bằng `safeJsonParse` và styles nhận diện thương hiệu trong `site.css`.
- Tinh chỉnh giao diện và phân quyền dữ liệu cho Khách tham quan (`GUEST`) và Sinh viên (`SINH_VIEN`) trên 3 phân hệ:
  + **Tra cứu Sinh viên (`/Student/PublicSearch`)**: Khách tham quan thấy thẻ Empty-state / Alert bảo mật thân thiện với icon ổ khóa, hướng dẫn đăng nhập và 2 nút CTA `[Đăng nhập tài khoản]` & `[Trải nghiệm Sinh viên Demo]`; người dùng đăng nhập vẫn sử dụng bình thường.
  + **Hoạt động & Sự kiện (`/Activity`)**: Với Khách và Sinh viên, cập nhật subtitle, ẩn toàn bộ 4 thẻ KPI, ẩn bộ lọc nâng cao ngày/trạng thái và chỉ hiện 1 ô tìm kiếm sự kiện theo tên; ẩn cột ngân sách kinh phí và tên cán bộ duyệt nội bộ, chỉ lấy các sự kiện công khai (`Sắp diễn ra`, `Đã duyệt`, `Đang diễn ra`, `Đã hoàn thành`).
  + **Bảng vàng Khen thưởng (`/RewardDiscipline`)**: Đổi tiêu đề thành "Bảng Vàng Vinh Danh Cá Nhân Tiêu Biểu", ẩn toàn bộ 3 thẻ KPI và bộ lọc tìm kiếm; SQL chỉ lấy các quyết định khen thưởng dành cho Cá nhân Sinh viên (`LoaiQuyetDinh = N'Khen thưởng' AND MaSV IS NOT NULL`), ẩn hoàn toàn quyết định Kỷ luật và khen thưởng Tập thể. Quản trị viên (Admin/BCN) giữ nguyên đầy đủ quyền và bộ lọc.
- Tối ưu hóa UX điều hướng CLB trên Dashboard và tinh chỉnh phạm vi hiển thị sự kiện:
  + **Khắc phục UX nút xem CLB trên Dashboard (`/Home/Index`)**: Thay thế link điều hướng chuyển trang chung `/Club` (gây hiểu nhầm và trùng lặp với nút "Xem toàn bộ (9) ➔") bằng nút "Xem giới thiệu" tích hợp Modal Popup `#clubIntroModal` trực tiếp trên Dashboard, cho phép khách xem tôn chỉ, cán bộ phụ trách, năm thành lập của đúng CLB được chọn mà không bị gián đoạn trải nghiệm.
  + **Lọc sự kiện công khai trên `/Activity`**: Điều chỉnh bộ lọc CSDL cho Khách tham quan và Sinh viên chỉ hiển thị các hoạt động đang và sắp diễn ra (`TrangThai IN (N'Đang diễn ra', N'Sắp diễn ra')`), loại bỏ hoàn toàn các sự kiện `Đã hoàn thành` khỏi danh sách công khai.
- Nâng cấp Footer toàn trang theo đúng chuẩn nhận diện website gốc UTC2 (`utc2.edu.vn`):
  + Footer thiết kế tràn màn hình (full-bleed 100% width, không bo góc), giữ nguyên đường viền điểm nhấn màu vàng đặc trưng (`border-top: 3px solid var(--utc-accent)` / `#F7B928`).
  + Đổi toàn bộ màu chữ sang tông màu trắng chuẩn web trường (`#FFFFFF` và `rgba(255, 255, 255, 0.85)` cho nội dung phụ/liên kết).
  + Tích hợp logo phân hiệu trường (`~/images/logo-utc2.png`) đặt cạnh tiêu đề "TRƯỜNG ĐẠI HỌC GIAO THÔNG VẬN TẢI - PHÂN HIỆU TẠI TP. HỒ CHÍ MINH".
  + Tái hiện đầy đủ 3 khối thông tin theo layout gốc:
    * Khối 1: Logo, Tên trường, Địa chỉ (450-451 Lê Văn Việt) và số hotline các bộ phận (Tổ chức hành chính, Tuyển sinh, Chăm sóc người học).
    * Khối 2: Huy hiệu đảm bảo chất lượng Dun & Bradstreet, menu Tuyển sinh (Đại học, Sau đại học, Liên thông), mạng xã hội Follow us (Youtube, Instagram, Tiktok, Facebook) và Truy cập nhanh.
    * Khối 3: Bản quyền chính thức UTC2 cùng các liên kết Điều kiện & Chính sách bảo mật.
- Khắc phục triệt để lỗi tên cột CSDL và bố cục Dashboard trên Portal Sinh viên & Ban Chủ Nhiệm:
  + **Sửa lỗi tên cột SQL trong `HomeController.cs`**:
    * Sửa `KHEN_THUONG_KY_LUAT.PhanLoai` thành `LoaiQuyetDinh = N'Khen thưởng'` (đúng chuẩn schema CSDL).
    * Sửa `v_DanhSachThanhVienChiTiet.NgayThamGia` thành `NgayGiaNhap` (đúng chuẩn view).
    * Sửa bảng `HOAT_DONG_SU_KIEN` thành `HOAT_DONG` (đúng tên bảng quan hệ).
    * Sửa cột `hd.KinhPhiDuKien`, `hd.KinhPhiThucTe` thành `hd.NganSachDuKien AS KinhPhiDuKien`, `hd.NganSachThucTe AS KinhPhiThucTe`.
    * Sửa `tc.VaiTro` thành `tc.VaiTroToChuc` trên bảng `TO_CHUC`.
    * Sửa lỗi SQL Server `ORDER BY items must appear in the select list if SELECT DISTINCT is specified` trong `mySchedulesQuery` bằng cách đưa biểu thức thứ tự ngày vào danh sách SELECT (`CASE v.ThuTrongTuan ... END AS ThuThuTu`).
  + **Chỉnh sửa vị trí khối hiển thị & Footer (`_Layout.cshtml`, `_StudentPortalPartial.cshtml`, `site.css`)**:
    * Chuyển toàn bộ nội dung trang (Alerts + `@RenderBody()`) vào trong `.utc-page-body` với `flex: 1 0 auto; padding: 1.75rem;`.
    * Loại bỏ các thuộc tính margin âm (`margin: -1.75rem;`) trên `.utc-footer` để Footer tự nhiên nằm ở chân trang, tràn viền chuẩn nhận diện UTC2.
    * Đưa 2 ô "Sự kiện sắp tới" và "Lịch sinh hoạt tuần" hiển thị đúng vị trí bên trong trang Dashboard cá nhân của sinh viên, ngay trên Footer với khoảng cách `mb-4` chuẩn mực.
- Tối ưu hệ thống Bước 1 (Modal duyệt nhanh & Đồng bộ 9 Chủ nhiệm CLB):
  + **Đồng bộ Modal duyệt nhanh `#approveModal` (`Views/Activity/Index.cshtml`, `wwwroot/js/site.js`)**: Chuẩn hóa tên input (`MaHoatDong`, `TenHoatDong`, `NganSachDuKien`, `TrangThaiDuyet`, `GhiChuDuyet`) khớp hoàn toàn với `ApproveActivityViewModel`, bổ sung sự kiện `show.bs.modal` trong `site.js` để nạp dữ liệu tự động khi bấm nút duyệt nhanh.
  + **Bổ nhiệm Chủ nhiệm & Đồng bộ tài khoản `CHU_NHIEM` cho 8 CLB còn lại (`Database/Migration_07_BoNhiem8ChuNhiem.sql`, `QuanLyCLB_Doi_Nhom_UTC2_HuynhTanPhat.sql`)**: Bổ nhiệm Chủ nhiệm đương nhiệm nhiệm kỳ `2026-2027` cho cả 8 CLB (`CTV`, `CTXH`, `GUITAR`, `HANDMADE`, `KYNANG`, `STKT`, `TA`, `THETHAO`) và tạo tài khoản `cn_*` tương ứng với mật khẩu đã băm chuẩn ASP.NET Core Identity `PasswordHasher` V3.
- Gỡ bỏ thanh chuyển nhanh trên Navbar để chuẩn hóa giao diện vận hành; tích hợp Dropdown chọn nhanh tài khoản phân nhóm theo vai trò tại trang Đăng nhập (`Views/Shared/_Layout.cshtml`, `wwwroot/css/site.css`, `Controllers/AccountController.cs`, `Views/Account/Login.cshtml`, `wwwroot/js/site.js`).
- Siết chặt `DemoMode` (mặc định `false` khi thiếu cấu hình) và giới hạn danh sách Dropdown Login theo mảng 11 tài khoản `DemoAccounts`; tạo `Database/Migration_08_TaoTaiKhoanConLai.sql` cấp tài khoản cho toàn bộ sinh viên đang tham gia CLB và cán bộ còn lại (băm mật khẩu qua `AccountSeeder`, `BatBuocDoiMatKhau = 1`) và đồng bộ quy ước tên tài khoản Chủ nhiệm trong `ClubMemberController.Appoint`.



---

## [0.1.0] - 2026-10-09

### Đã thêm (Added)
- **Cơ sở dữ liệu hoàn chỉnh**: Tích hợp script SQL Server hoàn chỉnh `QuanLyCLB_Doi_Nhom_UTC2_HuynhTanPhat.sql` đặt tại thư mục `Database/`:
  - **10 Bảng quan hệ**: `CAN_BO`, `SINH_VIEN`, `CLB_DOI_NHOM`, `HOAT_DONG`, `LICH_SINH_HOAT`, `THAM_GIA`, `TO_CHUC`, `DIEM_DANH`, `LICH_SU_CHUC_VU`, `KHEN_THUONG_KY_LUAT`.
  - **5 Views nghiệp vụ**: `v_ThongKeTongQuanCLB`, `v_DanhSachThanhVienChiTiet`, `v_TheoDoiHoatDongSuKien`, `v_HoSoThanhTichSinhVien`, `v_LichSinhHoatToanTruong`.
  - **5 Functions tính toán & tra cứu**: `fn_DemThanhVienHienTai`, `fn_TongKinhPhiThucTeCLB`, `fn_DanhGiaTichCucSinhVien`, `fn_DanhSachHoatDongTrongKhoang`, `fn_LichSuSinhVienToanDien`.
  - **5 Stored Procedures**: `sp_ThemThanhVienCLB`, `sp_CapNhatRoiCLB`, `sp_DuyetHoatDong`, `sp_GhiNhanDiemDanh`, `sp_BaoCaoTongKetCLB`.
  - **5 Triggers kiểm soát toàn vẹn**: `TRG_KiemTraNgayDiemDanh`, `TRG_KiemTraNgayGiaNhapCLB`, `TRG_KiemTraDieuKienBoNhiem`, `TRG_DongBoTrangThaiThamGia`, `TRG_KiemTraNganSachHoatDong`.
  - Bộ dữ liệu mẫu đầy đủ cho tất cả các bảng phục vụ demo và kiểm thử.
- **Khởi tạo Web Project**:
  - Tạo cấu trúc dự án ASP.NET Core MVC trên nền tảng .NET 10 (`BTL_SQL_LTWEB.csproj`).
  - Thiết lập chuỗi kết nối `DefaultConnection` trỏ tới cơ sở dữ liệu `QuanLyCLB_UTC2` trong `appsettings.json`.
- **Hệ thống Quy tắc & Tài liệu (Documentation)**:
  - `agents/rules/project_rule.md`: Xây dựng bộ quy tắc phát triển, phong cách viết mã C#, quy chuẩn tương tác CSDL, an toàn thông tin và trải nghiệm người dùng.
  - `docs/roadmap.md`: Thiết lập bản đồ lộ trình chi tiết qua 6 giai đoạn phát triển, kèm ma trận ánh xạ 100% đối tượng CSDL vào các màn hình Web.
  - `docs/troubleshooting.md`: Tạo sổ tay tổng hợp các lỗi điển hình liên quan đến kết nối SQL Server, xử lý ngoại lệ từ Trigger/Procedure, kiểu dữ liệu ngày giờ và giải pháp khắc phục.
  - `docs/changelog.md`: Khởi tạo nhật ký theo dõi thay đổi chuẩn hóa.

---

### Hướng dẫn cập nhật phiên bản tiếp theo
Mỗi khi có cập nhật hoặc tính năng mới, thêm mục theo định dạng:
```markdown
## [x.y.z] - YYYY-MM-DD
### Đã thêm (Added)
- ...
### Đã sửa (Fixed)
- ...
### Thay đổi (Changed)
- ...
```

## 2026-12-08 — Tinh gọn giao diện & Phân quyền Điểm danh
- **Activity Details (`/Activity/Details/{id}`)**: Ẩn card `Danh Sách Điểm Danh Tham Gia` và không truy vấn `DIEM_DANH` đối với Khách & Sinh viên; giữ nguyên cho `ADMIN` và `CHU_NHIEM`.
- **Trang cá nhân Sinh viên (`/Attendance/MyAttendance`)**: Tạo mới action `MyAttendance` trong `AttendanceController.cs` (lấy `MaSV` từ Claim, hỗ trợ lọc `statusFilter` & `keyword`, 4 thẻ KPI chuyên cần), View `Views/Attendance/MyAttendance.cshtml`, và liên kết `Lịch sử điểm danh` trong nhóm `CÁ NHÂN` trên `_Layout.cshtml`.
- **Làm sạch tên đối tượng CSDL**: Gỡ bỏ toàn bộ tên hàm/SP/trigger (`fn_`, `sp_`, `TRG_`) khỏi `Views/Student/Details.cshtml` và các View khác.

## 2026-12-08 — Gom nhóm Lịch sử Điểm danh & Giấy chứng nhận tham gia
- **Database (`Database/Migration_11_ActivityCertificate.sql`)**: Bổ sung `CapChungNhan` (`BIT DEFAULT 1`) và `SoBuoiToiThieu` (`INT NULL`, `CHECK >= 1`) vào bảng `HOAT_DONG`; cập nhật `HD03` với `SoBuoiToiThieu = 2`.
- **Quản lý Hoạt động (`ActivityController.cs`, `ActivityFormViewModel.cs`, `Create.cshtml`, `Edit.cshtml`)**: Bổ sung cấu hình `CapChungNhan` và `SoBuoiToiThieu` kèm validate `1 <= SoBuoiToiThieu <= tongSoBuoi`.
- **Lịch sử Điểm danh gom nhóm (`/Attendance/MyAttendance`)**: Gom 1 sự kiện / 1 dòng, hiển thị tiến độ chuyên cần, điều kiện cấp chứng nhận và bảng con xổ chi tiết từng ngày.
- **Giấy chứng nhận điện tử (`/Attendance/Certificate/{id}`)**: Kiểm soát điều kiện & chống IDOR từ Claim `MaSV`, thiết kế mẫu in A4 Landscape chuẩn màu UTC2 (`#211747`, `#F7B928`).

## 2026-12-08 — Sửa tương tác đóng/mở chi tiết buổi trên `/Attendance/MyAttendance`
- **Gỡ collapse khỏi `<tr>` (`Views/Attendance/MyAttendance.cshtml`)**: Chỉ gắn `data-bs-toggle="collapse"` vào nút mũi tên + `Mã HĐ` và nút `Chi tiết buổi`, giúp link Tên hoạt động và nút `In Chứng nhận` hoạt động độc lập.
- **Xoay mũi tên & đồng bộ `aria-expanded` (`wwwroot/css/site.css`, `wwwroot/js/site.js`)**: Thêm `.attendance-chevron` và lắng nghe `shown.bs.collapse` / `hidden.bs.collapse` trên `.attendance-detail-collapse`.

## 2026-12-08 — Sửa lỗi trễ xoay mũi tên & ngoại lệ `/Attendance/Certificate/{id}`
- **Đồng bộ xoay mũi tên tức thì (`wwwroot/js/site.js`)**: Đổi `shown.bs.collapse` / `hidden.bs.collapse` sang `show.bs.collapse` / `hide.bs.collapse` để class `.is-expanded` và `aria-expanded` cập nhật ngay khi bấm nút.
- **Sửa lỗi SQL trong `Certificate` (`Controllers/AttendanceController.cs`)**: Gỡ bỏ cột không tồn tại `sv.Khoa` khỏi câu truy vấn bảng `SINH_VIEN`.

## 2026-12-08 — Tối ưu hiệu ứng đóng/mở vùng chi tiết điểm danh
- **Cấu trúc HTML (`Views/Attendance/MyAttendance.cshtml`)**: Chuyển `.collapse.attendance-detail-collapse` vào thẻ `<div>` bên trong `<td colspan="6" class="p-0 border-0">` để tránh giữ khoảng trống padding của `<td>` khi thu gọn.
- **Đồng bộ CSS/JS (`wwwroot/css/site.css`, `wwwroot/js/site.js`)**: Đồng bộ `0.25s ease` cho `.attendance-chevron` và `.attendance-detail-collapse.collapsing`, cập nhật `collapseEl.closest('tr').previousElementSibling`.

## 2026-12-08 — Chuẩn hóa tên gọi trên thanh điều hướng & tiêu đề trang
- **Sidebar (`Views/Shared/_Layout.cshtml`)**: Đổi `Hồ sơ Sinh viên` thành `Danh mục Sinh viên` và `Thành viên chi tiết` thành `Thành viên & Chức vụ CLB`.
- **Tiêu đề & phụ đề (`Views/Student/Index.cshtml`, `Views/ClubMember/Index.cshtml`)**: Cập nhật thành `Danh Mục Hồ Sơ Sinh Viên` và `Quản Lý Thành Viên & Chức Vụ CLB` kèm phụ đề phân biệt rõ 2 phân hệ.

## 2026-12-08 — Dọn dẹp bộ lọc trạng thái & tên ràng buộc SQL trên giao diện
- **Bộ lọc `/Activity` (`Views/Activity/Index.cshtml`)**: Gỡ bỏ `<option value="Đã duyệt">Đã duyệt</option>` bị trùng lặp trong dropdown trạng thái.
- **Làm sạch tên ràng buộc SQL (`Views/Activity/Create.cshtml`, `Views/Activity/Edit.cshtml`, `Views/RewardDiscipline/Create.cshtml`)**: Gỡ bỏ `CK_NgayToChuc` và `CK_DoiTuongKhenThuong` khỏi văn bản hiển thị.

## 2026-12-08 — Phân nhóm dropdown lọc Trạng thái tại `/Activity`
- **Sắp xếp & phân nhóm (`Views/Activity/Index.cshtml`)**: Phân nhóm các `<option>` bằng `<optgroup>` theo tiến độ, vòng đời sự kiện và trạng thái dừng/không duyệt.

## 2026-12-08 — Phân quyền & bố cục 3 vai trò trên `/RewardDiscipline`
- **Khách & Sinh viên**: Tiêu đề `Bảng Vàng Vinh Danh & Thành Tích UTC2`, 2 tab `Cá nhân Tiêu biểu` (`tab=ca-nhan`) & `Tập thể CLB / Đội / Nhóm` (`tab=tap-the`), phân trang `pageSize = 10`, loại bỏ hoàn toàn dữ liệu `Kỷ luật`.
- **Ban Chủ nhiệm (`CHU_NHIEM`)**: Tiêu đề `Thi Đua & Khen Thưởng – Kỷ Luật CLB`, 4 thẻ KPI theo `MaCLB` trong Claim, 2 tab `Hồ sơ Nội bộ CLB` (`tab=noi-bo`) & `Bảng vàng Khen thưởng Toàn trường` (`tab=toan-truong`, che chắn Kỷ luật của CLB khác), chỉ xem (ẩn Tạo/Sửa/Xóa).
- **Admin (`ADMIN`)**: Giữ nguyên toàn quyền quản trị toàn trường, 4 KPI, bộ lọc Phân loại/Đối tượng/Từ khóa và các nút thao tác.

## 2026-12-14 — Xây dựng phân hệ Bảng tin & Thông báo Chi tiết CLB (`THONG_BAO_CLB`)
- **Database (`BTL_SQL_LTWEB/Database/Migration_12_ClubAnnouncement.sql`)**: Tạo bảng `THONG_BAO_CLB` (UTF-8-SIG, idempotent) và nạp sẵn 7 bản ghi dữ liệu mẫu.
- **Backend (`AnnouncementController.cs`, `AnnouncementViewModel.cs`)**: Phân trang công khai **5 tin/trang** (`OFFSET/FETCH NEXT`), trang chi tiết `/Announcement/Details/{id}`, quản lý (`Manage`, `Create`, `Edit`, `Delete`) khóa phạm vi `MaCLB` cho `CHU_NHIEM`, upload poster `.jpg/.jpeg/.png/.webp` ≤ 5MB, đồng bộ `CLB_DOI_NHOM.TrangThai = N'Tạm ngưng'`.
- **Dashboard Khách & Sinh viên (`HomeController.cs`, `_GuestLandingPartial.cshtml`, `_StudentPortalPartial.cshtml`)**: Hiển thị tối đa 4 thông báo gần đây nhất (ưu tiên CLB đang tham gia với `SINH_VIEN`), bấm vào từng thẻ dẫn thẳng tới `/Announcement/Details/{MaTB}`.
- **Điều hướng (`_Layout.cshtml`)**: Thêm `Bảng tin CLB` (Khách/SV) và `Quản lý Thông báo` (Admin/BCN).

## 2026-12-14 — Skill `/validation-auditor` & Vá toàn diện Validate phân hệ Thông báo
- **Skill `/validation-auditor`**: Tạo `.agents/skills/validation-auditor/SKILL.md` (và bản global tại `~/.gemini/antigravity/skills/validation-auditor/SKILL.md`) quy định quy trình kiểm toán 4 lớp (SQL Schema, ViewModel/DataAnnotations, Controller, Razor View).
- **Báo cáo kiểm toán (`docs/VALIDATION_AUDIT.md`)**: Tổng hợp các lỗ hổng validate trên toàn dự án.
- **Vá Validate `Announcement` (`AnnouncementViewModel.cs`, `AnnouncementController.cs`, `Create.cshtml`, `Edit.cshtml`)**: Bổ sung `IValidatableObject` chặn dữ liệu rác/toàn số cho `TieuDe`, `TomTat`, `ThoiGianDienRa`, `DiaDiem`, `LoiIchThamDu`, `ThongTinLienHe`, `NoiDungChiTiet`; kiểm tra tồn tại `MaCLB` & `MaHDLienKet` trong CSDL; gắn `maxlength`, `asp-validation-for` và `_ValidationScriptsPartial`.

## 2026-12-14 — Bộ kiểm tra văn bản dùng chung `TextValidationHelper`
- **Tạo `TextValidationHelper.cs`**: Kiểm tra `IsMeaningfulPhrase` (chữ cái, chặn lặp ký tự >= 4, kiểm tra nguyên âm tiếng Việt & chặn cụm phụ âm >= 5), `IsValidLocation` và `IsValidContact` (SĐT VN / Email / URL).
- **Áp dụng đồng bộ**: Cập nhật `AnnouncementFormViewModel`, `ActivityFormViewModel`, `RewardDisciplineFormViewModel`, `.agents/skills/validation-auditor/SKILL.md` và `docs/VALIDATION_AUDIT.md`.

## 2026-12-14 — Chặn ngày quá khứ & kiểm tra khớp thứ trong tuần
- **Hoạt động (`ActivityController.cs`, `Views/Activity/Create.cshtml`)**: Chặn `NgayBatDau < DateTime.Today` khi tạo/sửa sự kiện chưa hoàn thành (trừ `ADMIN` tạo mới trạng thái `Đã hoàn thành`); gắn `min` trên input ngày cho `CHU_NHIEM`.
- **Thông báo (`TextValidationHelper.cs`, `AnnouncementViewModel.cs`)**: Bổ sung `ValidateEmbeddedDateAndWeekday` kiểm tra ngày tồn tại trên lịch, chặn ngày quá khứ cho sự kiện sắp tới và đối chiếu thứ trong tuần với `DayOfWeek` thực tế.
