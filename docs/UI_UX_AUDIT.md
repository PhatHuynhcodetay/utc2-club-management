# BÁO CÁO KIỂM TOÁN GIAO DIỆN & TRẢI NGHIỆM NGƯỜI DÙNG (UI/UX AUDIT)
**Dự án**: Hệ thống Quản lý / Cổng thông tin CLB – Đội – Nhóm UTC2 (`BTL_SQL_LTWEB`)

---

## 1. Tổng quan kiến trúc giao diện (4 Portal & Layout)

### 1.1. Bảng màu & Typography (`wwwroot/css/site.css`)
- **Font chữ**: `Be Vietnam Pro` (Google Fonts), tối ưu hiển thị dấu tiếng Việt.
- **Màu chủ đạo (`:root`)**:
  - `--utc-primary`: `#211747` (Tím than UTC2 — Topbar, Sidebar, tiêu đề chính).
  - `--utc-accent`: `#F7B928` (Vàng UTC2 — Điểm nhấn KPI, nút CTA nổi bật, đường line biểu đồ).
  - `--utc-blue`: `#0072BC` (Xanh dương UTC2 — Nút hành động chính, biểu đồ cột dự kiến).
  - `--utc-bg-body`: `#F4F6F9` (Nền nội dung dịu mắt), `--utc-card-bg`: `#FFFFFF`, `--utc-border-color`: `#E2E8F0`.
- **Kích thước khung (`_Layout.cshtml`)**: Topbar cố định `64px` (`--utc-header-height`), Sidebar `260px` (`--utc-sidebar-width`) có nút `#sidebarToggle` thu gọn trên desktop và trượt kèm `#sidebarOverlay` trên mobile.

### 1.2. Hệ thống lưới & Component dùng chung
- **Grid**: Bootstrap 5 (`row g-3`, `g-4`, responsive breakpoints `col-6`, `col-md-*`, `col-lg-*`, `col-xl-*`).
- **4 Portal phân tách ngôn ngữ**:
  - `ADMIN` & `CHU_NHIEM`: Header `QUẢN LÝ CLB - ĐỘI - NHÓM UTC2`, Sidebar quản trị (`TỔNG QUAN` -> `Dashboard Thống kê`, `QUẢN LÝ TỔ CHỨC`, `SINH VIÊN & THÀNH VIÊN`, `HOẠT ĐỘNG & SỰ KIỆN`, `THI ĐUA & BÁO CÁO`).
  - `SINH_VIEN` & `GUEST`: Header `CỔNG THÔNG TIN CLB - ĐỘI - NHÓM UTC2`, Sidebar cổng thông tin (`KHÁM PHÁ` -> `Trang chủ`, `CỘNG ĐỒNG CLB` -> `Danh sách CLB / Đội / Nhóm`, `Lịch sinh hoạt chung`, `HOẠT ĐỘNG & SỰ KIỆN` -> `Sự kiện & Hoạt động`, `VINH DANH & THÀNH TÍCH` -> `Bảng vàng Vinh danh`; ẩn toàn bộ cụm `SINH VIÊN & THÀNH VIÊN` / `Tra cứu Sinh viên`).
- **Component tái sử dụng**:
  - **Flash Alert (`TempData`)**: `SuccessMessage` / `ErrorMessage` đầu trang nội dung chính.
  - **Filter Bar**: Thanh lọc đa chiều dạng card phẳng (`form method="get"` hoặc AJAX `fetch` ở Dashboard Analytics).
  - **Confirmation Modal**: Bootstrap Modal (`#approveModal`, `#deleteActivityModal`, `#deleteRewardModal`, `#resetPasswordModal`, `#budgetDrilldownModal`) gắn dữ liệu qua `data-*` và xử lý tập trung tại `wwwroot/js/site.js`.
  - **Pagination & Table**: `table-responsive`, `table-hover align-middle`, phân trang `OFFSET / FETCH NEXT` (`Student/Index`).
  - **Print A4**: Mẫu báo cáo tổng kết CLB (`Views/Report/Index.cshtml`) tối ưu `@media print`.

---

## 2. Danh mục màn hình & Mẫu thiết kế (UI Pattern Mapping)

| Phân hệ / Route | Tệp View | Đối tượng sử dụng | Mẫu UI/UX đang áp dụng |
| :--- | :--- | :--- | :--- |
| **Trang chủ Admin** (`/`) | `Home/Index.cshtml`, `_AdminDashboardPartial.cshtml`, `_BudgetAnalyticsPartial.cshtml` | `ADMIN` | **Executive Analytics Dashboard**: 4 KPI Cards, Doughnut + Bar Chart, Combo Chart (Dual Y-axis) + Drill-down Modal + Export PNG/XLSX |
| **Trang chủ Ban Chủ Nhiệm** (`/`) | `Home/Index.cshtml`, `_ClubLeaderDashboardPartial.cshtml`, `_BudgetAnalyticsPartial.cshtml` | `CHU_NHIEM` | **Scoped Operational Dashboard**: KPI nội bộ CLB, biểu đồ xếp loại & chuyên cần, Combo Chart kinh phí khóa theo `MaCLB` |
| **Trang chủ Sinh viên** (`/`) | `Home/Index.cshtml`, `_StudentPortalPartial.cshtml` | `SINH_VIEN` | **Personal Student Portal**: Thẻ thành viên CLB đang tham gia, lịch sinh hoạt liên quan, thành tích cá nhân |
| **Trang chủ Khách** (`/`) | `Home/Index.cshtml`, `_GuestLandingPartial.cshtml` | Khách chưa đăng nhập | **Campus Community Landing Page**: Hero Banner (`Khám phá các CLB`, `Đăng nhập Sinh viên`), Showcase CLB tiêu biểu, sự kiện công khai |
| **Đăng nhập & Đổi MK** (`/Account/Login`, `/Manage/ChangePassword`) | `Account/Login.cshtml`, `Manage/ChangePassword.cshtml` | Tất cả | **Split/Centered Auth Card**: Card đăng nhập kèm Demo Portal selector (môi trường Dev), form đổi mật khẩu bắt buộc lần đầu |
| **Quản lý Tài khoản** (`/AccountManagement`) | `AccountManagement/Index.cshtml` | `ADMIN` | **RBAC User Directory + Step-up Auth Gate**: 4 stat cards, thanh xác thực lại mật khẩu Admin (Session 10 phút), che/mở thông tin MK & Reset Modal |
| **CLB / Đội / Nhóm** (`/Club`, `/Club/Create`, `/Club/Edit`) | `Club/Index.cshtml`, `Create.cshtml`, `Edit.cshtml` | Tất cả (xem) / `ADMIN`, `CHU_NHIEM` (sửa) | **Dual-View Directory (Card / Table Toggle)**: Chế độ lưới thẻ & bảng tổng quan, khóa trường quản trị gốc khi `CHU_NHIEM` chỉnh sửa |
| **Lịch sinh hoạt tuần** (`/Schedule`, `/Create`, `/Edit`) | `Schedule/Index.cshtml`, `Create.cshtml`, `Edit.cshtml` | Tất cả (xem) / `ADMIN`, `CHU_NHIEM` | **Weekly Timetable Grid + List View**: Thời khóa biểu theo thứ trong tuần, cảnh báo xung đột phòng/sự kiện |
| **Cán bộ phụ trách** (`/Officer`, `/Create`, `/Edit`) | `Officer/Index.cshtml`, `Create.cshtml`, `Edit.cshtml` | `ADMIN` | **Standard CRUD Data Table**: Tìm kiếm, thêm/sửa thông tin cán bộ Đoàn – Hội |
| **Hồ sơ Sinh viên & Chi tiết** (`/Student`, `/Student/Details`, `/Student/PublicSearch`) | `Student/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `PublicSearch.cshtml` | `ADMIN`, `CHU_NHIEM` (riêng `Details` mở cho chủ tài khoản `SINH_VIEN`) | **Paginated Searchable Directory + Student 360° Timeline**: Bảng phân trang 10 dòng/trang và hồ sơ quá trình tham gia – chức vụ – thành tích |
| **Thành viên CLB** (`/ClubMember`, `/Create`, `/Appoint`) | `ClubMember/Index.cshtml`, `Create.cshtml`, `Appoint.cshtml` | `ADMIN`, `CHU_NHIEM` | **Membership Lifecycle Management**: Tiếp nhận thành viên (`sp_ThemThanhVienCLB`), bổ nhiệm chức vụ, modal cho rời CLB (`sp_CapNhatRoiCLB`) |
| **Hoạt động & Sự kiện** (`/Activity`, `/Details`, `/Create`, `/Edit`, `/Approve`) | `Activity/Index.cshtml`, `Details.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Approve.cshtml` | Tất cả (xem công khai) / `ADMIN`, `CHU_NHIEM` | **Workflow Status Table + Detail Sheet + Approval Modal**: Lọc theo khoảng ngày/trạng thái, ẩn ngân sách với Khách/SV, modal phê duyệt nhanh |
| **Điểm danh Sự kiện** (`/Attendance`) | `Attendance/Index.cshtml` | `ADMIN`, `CHU_NHIEM` | **Date-Stepped Attendance Sheet**: Dropdown chọn ngày + nút Trước/Sau, bảng trạng thái `Có mặt`/`Có phép`/`Vắng mặt` |
| **Khen thưởng – Kỷ luật** (`/RewardDiscipline`, `/Create`, `/Edit`) | `RewardDiscipline/Index.cshtml`, `Create.cshtml`, `Edit.cshtml` | Tất cả (Vinh danh) / `ADMIN` (quản trị) | **Honor Roll / Decision Ledger**: Bảng vàng công khai cho SV/Khách; form XOR (Cá nhân/Tập thể) + dropdown CLB động theo sinh viên (`ALL` hoặc 1 CLB) |
| **Báo cáo Tổng kết A4** (`/Report`) | `Report/Index.cshtml` | `ADMIN`, `CHU_NHIEM` | **Printable A4 Official Report**: Bố cục Quốc hiệu – Tiêu ngữ, số hiệu văn bản tự động `MMyyyy/BC-<MaCLB>`, bảng tổng hợp in ấn |

---

## 3. Từ khóa tham chiếu (Benchmark Keywords & Reference Webs)

- **Dashboard & Biểu đồ tài chính**:
  - `University Club Management Dashboard UI`
  - `Financial Combo Chart Dual Axis Drilldown UX`
  - `SaaS Budget vs Actual Analytics Dashboard`
- **Cổng thông tin Sinh viên & Danh bạ CLB**:
  - `University Student Portal Landing Page UI`
  - `Campus Club Directory Card Grid View`
  - `Student Activity Timeline Profile UI`
- **Quản trị phân quyền & Bảo mật**:
  - `RBAC User Management Table Step-up Authentication UX`
  - `Admin Password Reveal Confirm Modal Pattern`
  - `Multi-step Event Approval Workflow Table`
- **Nền tảng tham chiếu gợi ý**: Dribbble, Behance, Mobbin (Web SaaS & EdTech patterns), Tailwind/Bootstrap Admin Dashboards.

---

## 4. Bộ Checklist tự kiểm thử UI/UX (Self-Test Guide)

1. **Nhất quán ngôn ngữ theo 4 vai trò**:
   - Đăng nhập `ADMIN` / `CHU_NHIEM`: Header hiển thị `QUẢN LÝ CLB - ĐỘI - NHÓM UTC2`; Sidebar hiển thị `Dashboard Thống kê`, `Kế hoạch Hoạt động`, `SINH VIÊN & THÀNH VIÊN`.
   - Đăng nhập `SINH_VIEN` hoặc ở chế độ Khách: Header hiển thị `CỔNG THÔNG TIN CLB - ĐỘI - NHÓM UTC2`; Sidebar hiển thị `Trang chủ`, `Danh sách CLB / Đội / Nhóm`, `Lịch sinh hoạt chung`, `Sự kiện & Hoạt động`, `Bảng vàng Vinh danh`; không xuất hiện `Dashboard Thống kê`, `Tra cứu Sinh viên`, hay nút `Tra cứu thành viên CLB`.
2. **Phân cấp thị giác & Thao tác trên Dashboard Analytics (`ADMIN`, `CHU_NHIEM`)**:
   - Kiểm tra 4 thẻ KPI cập nhật đồng bộ khi đổi preset (`Năm 2026`, `Quý này`, `Tháng này`, `Tất cả`, `Từ ngày – Đến ngày`).
   - Kiểm tra tooltip hiển thị đủ Dự kiến, Thực tế, Chênh lệch, Lượt điểm danh và Tỷ trọng `%`.
   - Nhấp vào 1 cột trên biểu đồ -> mở `#budgetDrilldownModal` đúng sự kiện trong tháng/ngày đó, nút `Chi tiết` dẫn tới `/Activity/Details/{MaHD}`.
   - Kiểm tra nút tải `.PNG` và xuất `.XLSX` hoạt động bình thường.
3. **Trạng thái Loading, Empty & Step-up Auth**:
   - Chọn khoảng ngày không có sự kiện (ví dụ năm 2020) -> spinner ẩn đi sau khi tải, canvas ẩn và hiện thông báo *"Không có hoạt động nào trong khoảng thời gian và điều kiện đã chọn"* cùng nút *"Đặt lại bộ lọc"*.
   - Vào `/AccountManagement` khi chưa xác thực mật khẩu Admin -> cột thông tin MK hiển thị `••••••••` và nút Reset bị khóa; nhập đúng mật khẩu Admin -> mở khóa trong 10 phút, bấm *Khóa lại* -> che mờ ngay lập tức.
4. **Kiểm tra Responsive (Desktop >= 1280px & Mobile <= 576px, mốc 375px iPhone SE)**:
   - Bấm nút 3 gạch `#sidebarToggle` trên desktop để bật/tắt `sidebar-collapsed`; trên mobile (`< 992px`) kiểm tra `#sidebar` trượt mượt (`sidebar-open`, `z-index: 1045`) kèm `#sidebarOverlay` (`z-index: 1040`) và tự dọn dẹp khi `window.resize`.
   - Tại mốc `375px`: ẩn `.utc-sub-title`, thu gọn `.utc-main-title` (`0.95rem`, `text-overflow: ellipsis`), kiểm tra không phát sinh thanh cuộn ngang ở Topbar, thẻ KPI, bộ lọc và `<canvas>` Chart.js.

### Cập nhật 2026-12-08
- [x] Ẩn `Danh Sách Điểm Danh Tham Gia` trên `/Activity/Details/{id}` đối với Khách và `SINH_VIEN`.
- [x] Bổ sung `/Attendance/MyAttendance` cho `SINH_VIEN` & `CHU_NHIEM` kèm menu `Lịch sử điểm danh` trong `_Layout.cshtml`.
- [x] Gỡ bỏ toàn bộ ghi chú kỹ thuật lộ tên đối tượng SQL (`fn_`, `sp_`, `TRG_`) khỏi `Views/`.
- [x] Bổ sung `CapChungNhan`, `SoBuoiToiThieu` vào `HOAT_DONG` và form Tạo/Sửa hoạt động.
- [x] Nâng cấp `/Attendance/MyAttendance` theo dạng gom nhóm 1 sự kiện / 1 dòng có xổ chi tiết từng ngày.
- [x] Tạo trang mẫu Giấy chứng nhận điện tử `/Attendance/Certificate/{id}` chuẩn in A4 Landscape.
- [x] Tối ưu hóa phân quyền và bố cục `/RewardDiscipline` theo 3 vai trò (`ADMIN`, `CHU_NHIEM`, `Khách/SINH_VIEN`).
