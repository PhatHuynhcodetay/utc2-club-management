# Sơ Đồ Phân Rã Chức Năng (BFD), Luồng Hoạt Động & Use Case

Tài liệu tổng hợp dựa trên mã nguồn thực tế của hệ thống **Quản lý CLB – Đội – Nhóm UTC2**.

---

## 1. Sơ đồ phân rã chức năng (BFD)

```mermaid
flowchart TD
    Root["Hệ thống Quản lý CLB - Đội - Nhóm UTC2"]

    Root --> Auth["1. Xác thực & Tài khoản"]
    Auth --> Auth1["Đăng nhập / Đăng xuất (POST + CSRF)"]
    Auth --> Auth2["Đổi mật khẩu & Ép đổi MK tạm"]
    Auth --> Auth3["Demo QuickSwitch (khi DemoMode = true)"]

    Root --> Home["2. Dashboard 4 Portal"]
    Home --> H1["Admin: KPI toàn trường & Biểu đồ"]
    Home --> H2["BCN: KPI nội bộ CLB & Biểu đồ"]
    Home --> H3["Sinh viên: Thành tích & Lịch cá nhân"]
    Home --> H4["Khách: Giới thiệu CLB, SK & Lịch tuần"]

    Root --> Org["3. Quản lý Tổ chức & Nhân sự"]
    Org --> Org1["CLB / Đội / Nhóm (CRUD)"]
    Org --> Org2["Cán bộ phụ trách (CRUD - Admin)"]
    Org --> Org3["Lịch sinh hoạt tuần (CRUD + Thời khóa biểu)"]

    Root --> Mem["4. Sinh viên & Thành viên CLB"]
    Mem --> Mem1["Hồ sơ Sinh viên (CRUD + Details phân quyền)"]
    Mem --> Mem2["Tra cứu công khai (chặn Khách chưa login)"]
    Mem --> Mem3["Tiếp nhận / Tái gia nhập / Rời CLB"]
    Mem --> Mem4["Bổ nhiệm chức vụ & Đồng bộ TK Chủ nhiệm"]

    Root --> Act["5. Hoạt động, Điểm danh & Thi đua"]
    Act --> Act1["Kế hoạch Hoạt động (Tạo, Sửa, Duyệt, Hủy)"]
    Act --> Act2["Quyết toán kinh phí & Chờ quyết toán"]
    Act --> Act3["Điểm danh sự kiện theo ngày"]
    Act --> Act4["Khen thưởng / Kỷ luật (Xem, Ban hành)"]
    Act --> Act5["Báo cáo tổng kết (In A4 & Xuất Excel)"]
```

---

## 2. Luồng hoạt động nghiệp vụ chính

### 2.1. Luồng Hoạt động & Quyết toán

```mermaid
flowchart LR
    subgraph S1["Luồng Hoạt động & Quyết toán"]
        A1["BCN/Admin Tạo kế hoạch (Chờ duyệt)"] --> A2{"Admin Thẩm định"}
        A2 -->|"Từ chối"| A3["Từ chối (BCN sửa lại về Chờ duyệt)"]
        A2 -->|"Đã duyệt (chưa quá hạn)"| A4["Sắp diễn ra"]
        A4 -->|"Đến ngày bắt đầu"| A5["Đang diễn ra + Điểm danh"]
        A5 -->|"Quá ngày KT, chưa có NS thực tế"| A6["Chờ quyết toán (Admin/BCN thấy)"]
        A6 -->|"BCN/Admin nhập NS thực tế <= 150%"| A7["Đã hoàn thành (Ghi nhận KPI)"]
    end
```

### 2.2. Luồng Bổ nhiệm Chủ nhiệm & Đồng bộ Tài khoản

```mermaid
flowchart LR
    subgraph S2["Luồng Bổ nhiệm Chủ nhiệm & Tài khoản"]
        B1["Admin chọn Thành viên đang tham gia (Xếp loại != Kém)"] --> B2["Bổ nhiệm Chủ nhiệm"]
        B2 --> B3["Đóng Chủ nhiệm cũ (còn lại là Thành viên)"]
        B3 --> B4["Cập nhật/Tạo TAI_KHOAN (MK tạm = MaSV, BatBuocDoiMatKhau = 1)"]
        B4 --> B5["Chủ nhiệm mới Login -> Ép chuyển sang Đổi mật khẩu"]
    end
```

---

## 3. Bảng Use Case & Đánh giá (Ổn vs Chưa đủ)

### A. Nhóm chức năng đã ổn (Hoàn thiện & đã kiểm chứng)

| Vai trò | Use Case | Controller / View | Trạng thái |
|---|---|---|---|
| **Chung** | Đăng nhập (`PasswordHasher`), Đăng xuất (`POST` + CSRF), Đổi mật khẩu (kiểm tra độ mạnh, ép đổi MK tạm) | `AccountController`, `ManageController` | **Ổn** |
| **Admin** | Dashboard tổng hợp KPI trực tiếp từ `HOAT_DONG`, biểu đồ thống kê | `HomeController`, `_AdminDashboardPartial` | **Ổn** |
| **Admin** | Quản lý CLB, Cán bộ, Sinh viên (CRUD) | `ClubController`, `OfficerController`, `StudentController` | **Ổn** |
| **Admin** | Phê duyệt / Từ chối / Hủy hoạt động (chặn duyệt sự kiện quá hạn) | `ActivityController.Approve`, `Edit` | **Ổn** |
| **Admin** | Bổ nhiệm Chủ nhiệm duy nhất (`UX_ChucVu_ChuNhiem`) + đồng bộ tài khoản | `ClubMemberController.Appoint` | **Ổn** |
| **Admin & BCN** | Quản lý thành viên (tiếp nhận, tái gia nhập cùng nhiệm kỳ, rời CLB, bổ nhiệm cấp phó/ban), theo dõi `"Chờ quyết toán"` | `ClubMemberController`, `ActivityController` | **Ổn** |
| **Admin & BCN** | Điểm danh theo ngày (transaction, bỏ qua dòng chưa chọn), Quản lý lịch sinh hoạt tuần (Thứ 2 → Chủ nhật), Báo cáo A4 & Excel | `AttendanceController`, `ScheduleController`, `ReportController` | **Ổn** |
| **Sinh viên** | Xem Portal cá nhân (số SK tham gia khớp `Details`), xem hồ sơ bản thân, tra cứu công khai, xem sự kiện đang/sắp diễn ra | `HomeController`, `StudentController` | **Ổn** |
| **Khách** | Xem trang giới thiệu CLB, lịch sinh hoạt tuần, sự kiện còn hạn (không lộ thông tin nhạy cảm, tra cứu SV yêu cầu đăng nhập) | `HomeController`, `StudentController.PublicSearch` | **Ổn** |

### B. Nhóm chức năng chưa đủ / Còn hạn chế

| STT | Hạng mục chưa đủ / Hạn chế | Mô tả thực tế trong code | Mức độ |
|---|---|---|---|
| 1 | **Chưa có màn hình Quản lý Tài khoản cho Admin** | Chưa có UI để Admin xem danh sách `TAI_KHOAN`, tạo tài khoản thủ công, khóa tài khoản hoặc reset mật khẩu (hiện chỉ tự động qua bổ nhiệm Chủ nhiệm hoặc seed SQL). | Trung bình |
| 2 | **Sinh viên chưa tự đăng ký CLB / Đăng ký tham gia sự kiện** | Không có luồng sinh viên gửi đơn xin gia nhập CLB hay đăng ký tham gia sự kiện trực tuyến; BCN/Admin phải thêm thành viên thủ công. | Trung bình |
| 3 | **Khen thưởng / Kỷ luật thiếu Sửa & Xóa** | `RewardDisciplineController` mới chỉ có `Index` và `Create`, chưa có `Edit` hoặc `Delete`. | Nhỏ |
| 4 | **Hoạt động thiếu trang Chi tiết riêng (`Details`) & Xóa** | `ActivityController` có `Index`, `Create`, `Edit`, `Approve` (hủy qua `Edit`), chưa có action `Details` xem danh sách CLB đồng tổ chức/thống kê chi tiết và chưa có `Delete`. | Nhỏ |
| 5 | **Chưa phân trang server ở hầu hết danh sách** | Mới phân trang ở `Student/Index` và `Student/PublicSearch`; `Activity`, `ClubMember`, `Attendance`, `RewardDiscipline` vẫn tải toàn bộ dữ liệu. | Nhỏ |
| 6 | **8 CLB còn lại chưa có Chủ nhiệm & tài khoản `CHU_NHIEM`** | Mới chỉ bổ nhiệm Chủ nhiệm cho `GDT` (`bcn_gdt`), 8 CLB còn lại chưa có Chủ nhiệm đương nhiệm. | Cần xử lý dữ liệu |
| 7 | **Cookie Chủ nhiệm cũ còn hiệu lực tối đa 8 giờ** | Khi Admin thay Chủ nhiệm mới, cookie của Chủ nhiệm cũ chưa bị thu hồi tức thì mà hết hạn sau 8 giờ hoặc khi tự đăng xuất. | Đã ghi nhận |
| 8 | **Modal duyệt nhanh trên `Activity/Index.cshtml`** | Form modal `#approveModal` (dòng 309) dùng tên input `maHD`/`trangThai`, không khớp tham số `ApproveActivityViewModel` (`MaHoatDong`/`TrangThaiDuyet`) của `ActivityController.Approve`; luồng duyệt chính hiện đi qua trang `Activity/Approve` (hoạt động bình thường). | Nhỏ |
