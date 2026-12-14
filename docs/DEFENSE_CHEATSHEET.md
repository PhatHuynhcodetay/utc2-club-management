# TÀI LIỆU ÔN TẬP & BẢO VỆ ĐỒ ÁN: HỆ THỐNG QUẢN LÝ CLB – ĐỘI – NHÓM UTC2 (`BTL_SQL_LTWEB`)

---

## PHẦN 1: CẤU TRÚC CƠ SỞ DỮ LIỆU HIỆN TẠI (`QuanLyCLB_UTC2`)

### 1.1. Danh sách 11 bảng thực thể

| STT | Tên bảng | Khóa chính (PK) | Khóa ngoại (FK) | Các cột chính & Kiểu dữ liệu | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| 1 | `CAN_BO` | `MaCB` | — | `MaCB` (`VARCHAR(20)`), `HoTen` (`NVARCHAR(100)`), `ChucVu`, `DonVi`, `SDT`, `Email` | Lưu thông tin cán bộ Đoàn – Hội phụ trách, thẩm định & duyệt hoạt động |
| 2 | `CLB_DOI_NHOM` | `MaCLB` | `MaCBPhuTrach` → `CAN_BO(MaCB)` | `MaCLB` (`VARCHAR(20)`), `TenCLB`, `PhanLoai` (`Câu lạc bộ`/`Đội`/`Nhóm`), `NgayThanhLap`, `MucDich`, `TrangThai` (`Đang hoạt động`/`Tạm ngưng`/`Giải thể`), `MaCBPhuTrach` | Quản lý các tổ chức CLB – Đội – Nhóm trực thuộc UTC2 |
| 3 | `SINH_VIEN` | `MaSV` | — | `MaSV` (`VARCHAR(20)`), `HoTenSV`, `Phai` (`Nam`/`Nữ`), `NgaySinh`, `MaLop`, `QueQuan`, `SDT`, `Email` | Lưu hồ sơ định danh gốc của sinh viên UTC2 |
| 4 | `TAI_KHOAN` | `TenDangNhap` | `MaSV` → `SINH_VIEN(MaSV)` (`NULL`), `MaCB` → `CAN_BO(MaCB)` (`NULL`) | `TenDangNhap` (`VARCHAR(50)`), `MatKhauHash` (`NVARCHAR(256)`), `VaiTro` (`ADMIN`/`CHU_NHIEM`/`SINH_VIEN`), `TrangThai` (`BIT`), `BatBuocDoiMatKhau` (`BIT`), `NgayTao` | Quản lý tài khoản đăng nhập, phân quyền RBAC và cờ ép đổi mật khẩu lần đầu |
| 5 | `THAM_GIA` | `(MaSV, MaCLB, NgayGiaNhap)` | `MaSV` → `SINH_VIEN(MaSV)`, `MaCLB` → `CLB_DOI_NHOM(MaCLB)` | `NgayGiaNhap` (`DATE`), `NgayRoiDi` (`DATE NULL`), `TrangThaiHoatDong` (`Đang tham gia`/`Tạm nghỉ`/`Đã nghỉ`), `XepLoai`, `HinhThucRoi`, `LyDoRoi`, `NguoiQuyetDinhRoi` | Lưu lịch sử gia nhập, xếp loại, tạm nghỉ/rời CLB (hỗ trợ tái gia nhập nhiều lần) |
| 6 | `LICH_SU_CHUC_VU` | `(MaSV, MaCLB, NhiemKy)` | `MaSV` → `SINH_VIEN(MaSV)`, `MaCLB` → `CLB_DOI_NHOM(MaCLB)` | `NhiemKy` (`VARCHAR(20)`), `ChucVu`, `NgayBoNhiem` (`DATE`), `NgayKetThuc` (`DATE NULL`) | Lưu lịch sử bổ nhiệm và kết thúc chức vụ theo từng nhiệm kỳ |
| 7 | `LICH_SINH_HOAT` | `MaLich` | `MaCLB` → `CLB_DOI_NHOM(MaCLB)` | `MaLich` (`INT IDENTITY`), `ThuTrongTuan`, `GioBatDau`, `GioKetThuc`, `DiaDiem`, `NoiDung` | Quản lý lịch sinh hoạt định kỳ hàng tuần của từng CLB |
| 8 | `HOAT_DONG` | `MaHD` | `MaCBDuyet` → `CAN_BO(MaCB)` | `MaHD` (`VARCHAR(20)`), `TenHD`, `LoaiHD`, `DiaDiem`, `NgayBatDau`, `NgayKetThuc`, `NganSachDuKien`, `NganSachThucTe`, `NguonKinhPhi`, `TrangThai`, `NgayDuyet`, **`CapChungNhan`** (`BIT DEFAULT 1`), **`SoBuoiToiThieu`** (`INT NULL`) | Lưu kế hoạch sự kiện, trạng thái duyệt, kinh phí quyết toán và cấu hình cấp giấy chứng nhận |
| 9 | `TO_CHUC` | `(MaCLB, MaHD)` | `MaCLB` → `CLB_DOI_NHOM(MaCLB)`, `MaHD` → `HOAT_DONG(MaHD)` | `VaiTroToChuc` (`Trưởng ban tổ chức` / `Đồng tổ chức`) | Bảng trung gian M-N cho phép nhiều CLB đồng tổ chức 1 sự kiện |
| 10 | `DIEM_DANH` | `(MaSV, MaHD, NgayDiemDanh)` | `MaSV` → `SINH_VIEN(MaSV)`, `MaHD` → `HOAT_DONG(MaHD)` | `NgayDiemDanh` (`DATE`), `VaiTroSuKien`, `TrangThaiDiemDanh` (`Có mặt`/`Có phép`/`Vắng mặt`) | Ghi nhận chuyên cần của sinh viên theo từng ngày diễn ra sự kiện |
| 11 | `KHEN_THUONG_KY_LUAT` | `MaKTKL` | `MaSV` → `SINH_VIEN(MaSV)` (`NULL`), `MaCLB` → `CLB_DOI_NHOM(MaCLB)` (`NULL`) | `MaKTKL` (`INT IDENTITY`), `SoQuyetDinh` (`UNIQUE`), `NgayCap`, `LoaiQuyetDinh` (`Khen thưởng`/`Kỷ luật`), `CapBanHanh`, `HinhThuc`, `LyDo` | Lưu quyết định khen thưởng / kỷ luật cá nhân hoặc tập thể (ràng buộc XOR) |

---

### 1.2. Cơ chế toàn vẹn dữ liệu ở tầng SQL Server

#### A. CHECK Constraints & UNIQUE Constraints
- **CHECK**:
  - `CK_NgayToChuc` (`HOAT_DONG`): `NgayKetThuc >= NgayBatDau`.
  - `CK_HoatDong_SoBuoiToiThieu` (`HOAT_DONG`): `SoBuoiToiThieu IS NULL OR SoBuoiToiThieu >= 1`.
  - `CK_ThoiGianSinhHoat` (`LICH_SINH_HOAT`): `GioKetThuc > GioBatDau`.
  - `CK_NgayThamGia` (`THAM_GIA`): `NgayRoiDi IS NULL OR NgayRoiDi >= NgayGiaNhap`.
  - `CK_HinhThucRoi` (`THAM_GIA`): kiểm soát hình thức rời hợp lệ (`Tự nguyện`, `Buộc rời`, `Khai trừ`, `Tốt nghiệp`...).
  - `CK_DoiTuongKhenThuong` (`KHEN_THUONG_KY_LUAT`): Ràng buộc **XOR** `(MaSV IS NOT NULL AND MaCLB IS NULL) OR (MaSV IS NULL AND MaCLB IS NOT NULL)`.
  - Các `CHECK` miền giá trị cho `PhanLoai`, `TrangThai`, `TrangThaiHoatDong`, `XepLoai`, `TrangThaiDiemDanh`, `LoaiQuyetDinh`, `VaiTro`, `Phai`, `ThuTrongTuan`.
- **UNIQUE**: `SoQuyetDinh` trên `KHEN_THUONG_KY_LUAT`.

#### B. Filtered Unique Indexes
| Tên Index | Bảng | Điều kiện lọc | Tác dụng nghiệp vụ |
|---|---|---|---|
| `UX_ThamGia_Dang` | `THAM_GIA` | `WHERE TrangThaiHoatDong = N'Đang tham gia'` | Một sinh viên chỉ có tối đa **1 bản ghi đang tham gia** tại cùng 1 CLB (cho phép tái gia nhập sau khi đã nghỉ) |
| `UX_ChucVu_ChuNhiem` | `LICH_SU_CHUC_VU` | `WHERE ChucVu = N'Chủ nhiệm' AND NgayKetThuc IS NULL` | Mỗi CLB tại một thời điểm chỉ có **duy nhất 01 Chủ nhiệm đương nhiệm** |

#### C. Triggers (5), Stored Procedures (6), Functions (5), Views (5)
- **Triggers (5)**:
  1. `TRG_KiemTraNgayGiaNhapCLB` (`THAM_GIA`): Chặn ngày gia nhập trước ngày thành lập CLB.
  2. `TRG_KiemTraDieuKienBoNhiem` (`LICH_SU_CHUC_VU`): Chỉ cho bổ nhiệm thành viên đang tham gia và đạt chuẩn xếp loại.
  3. `TRG_DongBoTrangThaiThamGia` (`THAM_GIA`): Tự động đóng chức vụ mở khi thành viên chuyển sang `Đã nghỉ` / `Tạm nghỉ`.
  4. `TRG_KiemTraNganSachHoatDong` (`HOAT_DONG`): Kiểm tra ngân sách không âm; khi hoàn thành phải có kinh phí thực tế.
  5. `TRG_KiemTraNgayDiemDanh` (`DIEM_DANH`): Bắt buộc `NgayDiemDanh` nằm trong `[NgayBatDau, NgayKetThuc]` của `HOAT_DONG`.
- **Stored Procedures (6)**:
  1. `sp_ThemThanhVienCLB`: Tiếp nhận thành viên mới vào `THAM_GIA` và khởi tạo chức vụ mặc định.
  2. `sp_CapNhatRoiCLB`: Cập nhật ngày rời, hình thức rời, đóng chức vụ đương nhiệm.
  3. `sp_DuyetHoatDong`: Admin phê duyệt hoặc từ chối kế hoạch sự kiện (`Chờ duyệt` → `Sắp diễn ra` / `Từ chối`).
  4. `sp_CapNhatTrangThaiHoatDong`: Tự động chuyển `Sắp diễn ra` → `Đang diễn ra` theo ngày hiện tại.
  5. `sp_GhiNhanDiemDanh`: Ghi nhận/cập nhật điểm danh (`MERGE` hoặc `UPDATE/INSERT`) cho từng ngày sự kiện.
  6. `sp_BaoCaoTongKetCLB`: Tổng hợp số liệu phục vụ báo cáo tổng kết CLB.
- **Functions (5)**:
  1. `fn_DemThanhVienHienTai(@MaCLB)`: Đếm số thành viên đang tham gia.
  2. `fn_TongKinhPhiThucTeCLB(@MaCLB)`: Tổng hợp kinh phí thực tế của CLB.
  3. `fn_DanhGiaTichCucSinhVien(@MaSV)`: Đánh giá mức độ tích cực của sinh viên.
  4. `fn_DanhSachHoatDongTrongKhoang(@TuNgay, @DenNgay)`: Inline TVF lọc hoạt động theo khoảng ngày.
  5. `fn_LichSuSinhVienToanDien(@MaSV)`: TVF tổng hợp dòng thời gian tham gia CLB, chức vụ, sự kiện, khen thưởng của sinh viên.
- **Views (5)**: `v_ThongKeTongQuanCLB`, `v_DanhSachThanhVienChiTiet`, `v_LichSinhHoatToanTruong`, `v_TheoDoiHoatDongSuKien`, `v_HoSoThanhTichSinhVien`.

---

## PHẦN 2: KIẾN TRÚC HỆ THỐNG & CƠ CHẾ BẢO MẬT 5 LỚP

### 2.1. Luồng xử lý Request (ADO.NET thuần)
```text
Browser (Razor View .cshtml + site.css/site.js)
   │  HTTP GET / POST (+ AntiForgeryToken)
   ▼
Controller (RBAC [Authorize] + ModelState Validation + Data Scoping theo MaCLB/MaSV)
   │  SqlParameter[] (chống SQL Injection)
   ▼
IDbHelper / DbHelper.cs (ExecuteQueryAsync / ExecuteNonQueryAsync / ExecuteStoredProcedure / ExecuteTransactionAsync)
   │  Microsoft.Data.SqlClient
   ▼
SQL Server (QuanLyCLB_UTC2: Tables, Views, SPs, Functions, Triggers, Constraints)
```

### 2.2. 5 Lớp bảo mật thực tế trong mã nguồn
1. **Băm mật khẩu PBKDF2 (`PasswordService`)**: Không lưu mật khẩu dạng rõ; sử dụng muối ngẫu nhiên (salt) và PBKDF2-SHA256 để băm và xác thực mật khẩu.
2. **Cookie Authentication & Ép đổi mật khẩu lần đầu (`BatBuocDoiMatKhau`)**: Sau khi đăng nhập với mật khẩu mặc định hoặc vừa được Admin reset, hệ thống bắt buộc chuyển hướng về `/Manage/ChangePassword` trước khi truy cập các chức năng khác.
3. **Phân quyền 4 vai trò (RBAC)**: `ADMIN` (Đoàn – Hội toàn trường), `CHU_NHIEM` (chỉ quản lý trong phạm vi `MaCLB` từ Claim), `SINH_VIEN` (chỉ xem dữ liệu cá nhân & công khai), `Khách` (chỉ xem trang công khai, ẩn kinh phí & danh sách điểm danh).
4. **Xác thực bước 2 (`Step-up Auth` 10 phút ở `AccountManagementController`)**: Khi Admin thực hiện thao tác nhạy cảm (khóa/mở khóa, đặt lại mật khẩu tài khoản), hệ thống yêu cầu nhập lại mật khẩu Admin và lưu phiên xác thực tạm thời 10 phút.
5. **Chống SQL Injection, CSRF & Anti-IDOR**:
   - Mọi truy vấn SQL đều dùng `SqlParameter` (không cộng chuỗi).
   - Mọi form POST đều gắn `[ValidateAntiForgeryToken]`.
   - **Anti-IDOR**: Tại `/Attendance/MyAttendance` và `/Attendance/Certificate/{id}`, `MaSV` được lấy trực tiếp từ Claim `User.FindFirst("MaSV")`, tuyệt đối không nhận từ query string; tại `ClubMemberController`, `CHU_NHIEM` bị khóa phạm vi theo `MaCLB` trong Claim.

---

## PHẦN 3: CÁC LUỒNG NGHIỆP VỤ KHÉP KÍN (END-TO-END)

1. **Luồng Tài khoản & Xác thực**:
   `Account/Login` → Kiểm tra `TrangThai = 1` và `PasswordService.Verify` → Nếu `BatBuocDoiMatKhau = 1` ép sang `Manage/ChangePassword` → Điều hướng theo vai trò (`ADMIN` / `CHU_NHIEM` / `SINH_VIEN`). Admin vào `AccountManagement` xác thực mật khẩu bước 2 (10 phút) để khóa/mở khóa hoặc reset mật khẩu tạm.
2. **Luồng Nhân sự CLB & Nhiệm kỳ**:
   `ClubMember/Create` gọi `sp_ThemThanhVienCLB` (kiểm tra `UX_ThamGia_Dang` & `TRG_KiemTraNgayGiaNhapCLB`) → `ClubMember/Appoint` bổ nhiệm chức vụ (kiểm soát `UX_ChucVu_ChuNhiem` chỉ 1 Chủ nhiệm đương nhiệm & `TRG_KiemTraDieuKienBoNhiem`) → `ClubMember/Leave` gọi `sp_CapNhatRoiCLB` (kích hoạt `TRG_DongBoTrangThaiThamGia` tự đóng chức vụ mở).
3. **Luồng Sự kiện, Kiểm tra trùng lịch 3 lớp & Quyết toán**:
   `Activity/Create` đề xuất sự kiện (`Chờ duyệt`, chọn CLB chủ trì + phối hợp lưu vào `HOAT_DONG` + `TO_CHUC` trong 1 Transaction) → Kiểm tra trùng địa điểm & ngày → `Activity/Approve` (`sp_DuyetHoatDong`) chuyển sang `Sắp diễn ra` → Sau khi kết thúc, `Activity/Edit` cập nhật `NganSachThucTe` (ràng buộc `<= 150%` dự kiến) và chuyển `Đã hoàn thành`.
4. **Luồng Điểm danh & Cấp Giấy chứng nhận điểm rèn luyện**:
   `Attendance/Index` (`ADMIN`/`CHU_NHIEM`) chặn điểm danh sự kiện chưa diễn ra (`NgayBatDau > Today`) và gọi `sp_GhiNhanDiemDanh` (`TRG_KiemTraNgayDiemDanh`) → Sinh viên vào `Attendance/MyAttendance` xem bảng gom nhóm 1 sự kiện / 1 dòng, bấm mũi tên/nút `Chi tiết buổi` để xổ từng ngày → Khi `CapChungNhan = 1`, `TrangThai = N'Đã hoàn thành'` và `SoBuoiCoMat >= SoBuoiToiThieu`, nút `In Chứng nhận` mở `/Attendance/Certificate/{id}` hiển thị mẫu A4 Landscape với mã `GCN-{Nam}-{MaHD}-{MaSV}`.
5. **Luồng Thi đua Khen thưởng – Kỷ luật & Đồng bộ trạng thái**:
   `RewardDiscipline/Create` (`ADMIN`) lập quyết định cá nhân/tập thể (ràng buộc XOR `CK_DoiTuongKhenThuong`). Nếu kỷ luật có hình thức đình chỉ/buộc rời (1 CLB hoặc `ALL` CLB), Transaction tự động chuyển `THAM_GIA` sang `Tạm nghỉ`/`Đã nghỉ` và đóng chức vụ mở → Trên `/RewardDiscipline`, Khách/SV chỉ thấy 2 tab khen thưởng (`ca-nhan`, `tap-the`); `CHU_NHIEM` thấy 2 tab (`noi-bo` của CLB mình, `toan-truong` chỉ `Khen thưởng`); `ADMIN` thấy toàn quyền.
6. **Luồng Thống kê Dashboard & Báo cáo Tổng kết**:
   `Home/Index` hiển thị 4 thẻ KPI (khử trùng sự kiện đồng tổ chức bằng cách tính trực tiếp trên `HOAT_DONG`), biểu đồ Combo Chart + Drill-down Modal → `Report/Index` kết xuất mẫu in A4 chuẩn Đoàn – Hội và xuất file Excel `.xlsx` qua `ClosedXML`.

---

## PHẦN 4: BẢNG ĐẶC TẢ USE CASE THEO 4 TÁC NHÂN

| Tác nhân | Mã UC | Tên Use Case | Điều kiện tiên quyết | Luồng chính & Ràng buộc kiểm tra |
|---|---|---|---|---|
| **Admin Đoàn – Hội** | `UC-AD01` | Quản lý CLB & Cán bộ | Đăng nhập vai trò `ADMIN` | Thêm/sửa/xóa `CLB_DOI_NHOM`, `CAN_BO`; gán cán bộ phụ trách |
| **Admin Đoàn – Hội** | `UC-AD02` | Quản lý Tài khoản & Step-up Auth | Đăng nhập `ADMIN` + Xác thực MK bước 2 | Khóa/mở khóa tài khoản, reset mật khẩu tạm & bật `BatBuocDoiMatKhau` |
| **Admin Đoàn – Hội** | `UC-AD03` | Thẩm định & Duyệt Sự kiện | Có sự kiện `Chờ duyệt` | Kiểm tra trùng địa điểm/ngày, gọi `sp_DuyetHoatDong` duyệt/từ chối |
| **Admin Đoàn – Hội** | `UC-AD04` | Ban hành Khen thưởng – Kỷ luật | Đăng nhập `ADMIN` | Lập QĐ cá nhân/tập thể (XOR); kỷ luật tự động cập nhật `THAM_GIA` & đóng chức vụ |
| **Admin Đoàn – Hội** | `UC-AD05` | Thống kê Dashboard & Xuất Báo cáo | Đăng nhập `ADMIN` | Xem Combo Chart, Drill-down, in báo cáo A4 & xuất Excel `.xlsx` |
| **Ban Chủ nhiệm CLB** | `UC-BCN01` | Quản lý Thành viên & Chức vụ CLB | Đăng nhập `CHU_NHIEM` (`MaCLB`) | Tiếp nhận (`sp_ThemThanhVienCLB`), bổ nhiệm (1 Chủ nhiệm), cập nhật rời CLB (`sp_CapNhatRoiCLB`) |
| **Ban Chủ nhiệm CLB** | `UC-BCN02` | Quản lý Lịch sinh hoạt & Đề xuất Sự kiện | Đăng nhập `CHU_NHIEM` | Tạo lịch tuần (`LICH_SINH_HOAT`), đề xuất sự kiện (`Chờ duyệt`), quyết toán kinh phí (`<= 150%`) |
| **Ban Chủ nhiệm CLB** | `UC-BCN03` | Điểm danh Sự kiện CLB | Sự kiện đã duyệt & `NgayBatDau <= Today` | Ghi nhận `Có mặt`/`Có phép`/`Vắng mặt` theo từng ngày (`sp_GhiNhanDiemDanh`) |
| **Ban Chủ nhiệm CLB** | `UC-BCN04` | Theo dõi Thi đua & Báo cáo CLB | Đăng nhập `CHU_NHIEM` | Xem tab `Hồ sơ Nội bộ CLB` & `Bảng vàng Toàn trường` (chỉ xem), xuất báo cáo CLB |
| **Sinh viên** | `UC-SV01` | Xem Hồ sơ cá nhân & Đổi mật khẩu | Đăng nhập `SINH_VIEN` | Xem dòng thời gian cá nhân (`fn_LichSuSinhVienToanDien`), đổi mật khẩu |
| **Sinh viên** | `UC-SV02` | Xem Lịch sử Điểm danh & In Chứng nhận | Đăng nhập `SINH_VIEN` (`MaSV` Claim) | Xem `/Attendance/MyAttendance` gom nhóm theo sự kiện, in `/Attendance/Certificate/{id}` khi đủ điều kiện |
| **Khách tham quan** | `UC-KH01` | Tra cứu CLB, Sự kiện & Bảng vàng | Không cần đăng nhập | Xem DS CLB, lịch sinh hoạt, sự kiện công khai (ẩn kinh phí/điểm danh), Bảng vàng khen thưởng |

---

## PHẦN 5: KỊCH BẢN DEMO 5 PHÚT & CÂU HỎI PHẢN BIỆN

### 5.1. Kịch bản Demo 5 phút (theo thứ tự tài khoản)
1. **Khách tham quan** (1 phút): Mở trang chủ, `/Club`, `/Activity/Details/HD12` (chứng minh ẩn kinh phí & ẩn danh sách điểm danh), `/RewardDiscipline` (chứng minh chỉ thấy 2 tab khen thưởng, không thấy kỷ luật).
2. **Sinh viên (`sv_phat` – `6551071062`)** (1.5 phút): Đăng nhập → vào `Lịch sử điểm danh` (`/Attendance/MyAttendance`) → bấm `Chi tiết buổi` trên `HD03` (xổ 3 ngày, mũi tên xoay mượt) → bấm `In Chứng nhận` (`/Attendance/Certificate/HD03`) hiển thị mã `GCN-2026-HD03-6551071062` → thử truy cập `/Attendance/Certificate/HD12` bị chặn.
3. **Ban Chủ nhiệm (`bcn_gdt` – CLB GDT)** (1 phút): Đăng nhập → vào `/RewardDiscipline` (thấy 4 KPI nội bộ CLB GDT, tab `Hồ sơ Nội bộ CLB` và tab `Bảng vàng Khen thưởng Toàn trường`, không thấy kỷ luật CLB khác, không có nút Thêm/Sửa/Xóa).
4. **Admin Đoàn – Hội (`admin_doan`)** (1.5 phút): Đăng nhập → Dashboard KPI + Combo Chart + Drill-down Modal → `/Activity/Approve` duyệt sự kiện → `/AccountManagement` (Step-up Auth) → `/Report` xuất báo cáo A4 & Excel.

### 5.2. Bộ câu hỏi phản biện thường gặp
1. **Tại sao CSDL đạt chuẩn 3NF?**
   - Mọi thuộc tính không khóa đều phụ thuộc hoàn toàn vào khóa chính và không có phụ thuộc bắc cầu (ví dụ: thông tin sinh viên tách khỏi `THAM_GIA`, thông tin CLB tách khỏi `HOAT_DONG` qua `TO_CHUC`).
2. **Tại sao `THAM_GIA` dùng khóa chính tổ hợp `(MaSV, MaCLB, NgayGiaNhap)` thay vì `(MaSV, MaCLB)`?**
   - Để hỗ trợ nghiệp vụ **tái gia nhập**: một sinh viên rời CLB rồi quay lại sinh hoạt ở thời điểm khác vẫn lưu được đầy đủ lịch sử từng giai đoạn mà không ghi đè dữ liệu cũ.
3. **Làm sao đảm bảo 1 sinh viên không thể có 2 trạng thái `Đang tham gia` cùng lúc ở 1 CLB, và 1 CLB chỉ có 1 Chủ nhiệm?**
   - Nhờ 2 **Filtered Unique Index**: `UX_ThamGia_Dang` (`WHERE TrangThaiHoatDong = N'Đang tham gia'`) và `UX_ChucVu_ChuNhiem` (`WHERE ChucVu = N'Chủ nhiệm' AND NgayKetThuc IS NULL`).
4. **Quan hệ nhiều-nhiều (M-N) giữa CLB và Hoạt động được xử lý thế nào? Làm sao tránh đếm trùng kinh phí/sự kiện khi đồng tổ chức?**
   - Tách qua bảng trung gian `TO_CHUC (MaCLB, MaHD, VaiTroToChuc)`. Khi thống kê tổng toàn trường (Dashboard, `/Club`), hệ thống truy vấn trực tiếp trên bảng gốc `HOAT_DONG` thay vì cộng dồn từ `TO_CHUC` nên không bị nhân đôi sự kiện đồng tổ chức.
5. **Ràng buộc XOR trên `KHEN_THUONG_KY_LUAT` là gì?**
   - `CK_DoiTuongKhenThuong` bắt buộc mỗi quyết định chỉ được gắn với **hoặc** `MaSV` (cá nhân) **hoặc** `MaCLB` (tập thể), không thể đồng thời cả hai cùng có giá trị hoặc cùng `NULL`.
6. **Hệ thống dùng Transaction ở đâu?**
   - Dùng `ExecuteTransactionAsync` tại `Activity/Create` & `Activity/Edit` (đồng bộ `HOAT_DONG` + `TO_CHUC`), và `RewardDiscipline/Create` (ghi `KHEN_THUONG_KY_LUAT` + cập nhật `THAM_GIA` + đóng `LICH_SU_CHUC_VU` khi kỷ luật đình chỉ/buộc rời).
7. **Hệ thống chống IDOR (xem chéo dữ liệu người khác) bằng cách nào?**
   - Tại `/Attendance/MyAttendance` và `/Attendance/Certificate/{id}`, Controller lấy `MaSV` trực tiếp từ Claim `User.FindFirst("MaSV")` đã ký trong Cookie, không nhận `maSV` từ URL/QueryString.
8. **Tại sao chọn ADO.NET (`DbHelper`) thay vì Entity Framework?**
   - Để làm chủ hoàn toàn câu lệnh SQL, gọi trực tiếp Stored Procedure, Function, View, Trigger của SQL Server và kiểm soát chặt chẽ `SqlParameter` + `SqlTransaction`.
