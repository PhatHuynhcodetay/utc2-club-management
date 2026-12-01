# TỔNG QUAN DỰ ÁN: HỆ THỐNG QUẢN LÝ CLB / ĐỘI / NHÓM UTC2 (`BTL_SQL_LTWEB`)

## 1. Giới thiệu & Kiến trúc hệ thống
- **Nền tảng**: ASP.NET Core MVC (.NET 10), kết nối SQL Server (`QuanLyCLB_UTC2`) bằng **ADO.NET thuần** thông qua `IDbHelper` / `DbHelper` và tham số `SqlParameter` (không dùng Entity Framework Core hay Dapper).
- **Bảo mật & Xác thực**:
  - Cookie Authentication (`CookieAuthenticationDefaults.AuthenticationScheme`, thời hạn 8 giờ, `SlidingExpiration = true`, `HttpOnly = true`, `SameSite = Lax`, `AutoValidateAntiforgeryTokenAttribute` toàn cục).
  - Băm mật khẩu bằng `IPasswordService` (`PasswordHasher<string>`), kèm cột `BatBuocDoiMatKhau` bắt buộc đổi mật khẩu khi đăng nhập bằng mật khẩu mặc định hoặc sau khi Admin đặt lại mật khẩu.
- **Tổ chức Frontend**: Razor Views + Bootstrap 5 + Bootstrap Icons + Chart.js; toàn bộ CSS và JavaScript tùy biến được tách ra `wwwroot/css/site.css` và `wwwroot/js/site.js`.

---

## 2. Cơ sở dữ liệu `QuanLyCLB_UTC2`

### 2.1. Các bảng dữ liệu chính (11 bảng)
| Bảng | Các cột chính |
| :--- | :--- |
| `CAN_BO` | `MaCB (varchar)`, `HoTen (nvarchar)`, `ChucVu (nvarchar)`, `DonVi (nvarchar)`, `SDT (varchar)` |
| `CLB_DOI_NHOM` | `MaCLB (varchar)`, `TenCLB (nvarchar)`, `PhanLoai (nvarchar)`, `NgayThanhLap (date)`, `MucDich (nvarchar)`, `MaCB (varchar)`, `TrangThaiHoatDong (nvarchar)` |
| `SINH_VIEN` | `MaSV (varchar)`, `HoTenSV (nvarchar)`, `Phai (nvarchar)`, `NgaySinh (date)`, `MaLop (varchar)`, `QueQuan (nvarchar)`, `SDT (varchar)`, `Email (varchar)` |
| `THAM_GIA` | `MaSV (varchar)`, `MaCLB (varchar)`, `NgayGiaNhap (date)`, `NgayRoiDi (date)`, `TrangThaiHoatDong (nvarchar)`, `XepLoai (nvarchar)`, `HinhThucRoi (nvarchar)`, `LyDoRoi (nvarchar)`, `NguoiQuyetDinhRoi (nvarchar)` |
| `LICH_SU_CHUC_VU` | `MaSV (varchar)`, `MaCLB (varchar)`, `NhiemKy (varchar)`, `ChucVu (nvarchar)`, `NgayBoNhiem (date)`, `NgayKetThuc (date)` |
| `LICH_SINH_HOAT` | `MaCLB (varchar)`, `ThuTrongTuan (nvarchar)`, `ThoiGianBatDau (time)`, `ThoiGianKetThuc (time)`, `DiaDiem (nvarchar)` |
| `HOAT_DONG` | `MaHD (varchar)`, `TenHD (nvarchar)`, `LoaiHD (nvarchar)`, `DiaDiem (nvarchar)`, `NgayBatDau (date)`, `NgayKetThuc (date)`, `NganSachDuKien (decimal)`, `NganSachThucTe (decimal)`, `NguonKinhPhi (nvarchar)`, `MaCBDuyet (varchar)`, `NgayDuyet (date)`, `TrangThai (nvarchar)` |
| `TO_CHUC` | `MaCLB (varchar)`, `MaHD (varchar)`, `VaiTroToChuc (nvarchar)` |
| `DIEM_DANH` | `MaSV (varchar)`, `MaHD (varchar)`, `NgayDiemDanh (date)`, `VaiTroSuKien (nvarchar)`, `TrangThaiDiemDanh (nvarchar)` |
| `KHEN_THUONG_KY_LUAT` | `SoQuyetDinh (varchar)`, `NgayCap (date)`, `LoaiQuyetDinh (nvarchar)`, `CapBanHanh (nvarchar)`, `HinhThuc (nvarchar)`, `MaSV (varchar)`, `MaCLB (varchar)`, `LyDo (nvarchar)` |
| `TAI_KHOAN` | `TenDangNhap (varchar)`, `MatKhau (varchar)`, `HoTen (nvarchar)`, `VaiTro (varchar)`, `MaCLB (varchar)`, `MaSV (varchar)`, `MaCB (varchar)`, `BatBuocDoiMatKhau (bit)` |

### 2.2. Ràng buộc `CHECK` đang áp dụng trong DB (`sys.check_constraints`)
- `CLB_DOI_NHOM`:
  - `PhanLoai`: `[PhanLoai]=N'Nhóm' OR [PhanLoai]=N'Đội' OR [PhanLoai]=N'Câu lạc bộ'`
  - `TrangThaiHoatDong`: `[TrangThaiHoatDong]=N'Đã giải thể' OR [TrangThaiHoatDong]=N'Tạm ngưng' OR [TrangThaiHoatDong]=N'Đang hoạt động'`
- `SINH_VIEN`:
  - `Phai`: `[Phai]=N'Nữ' OR [Phai]=N'Nam'`
- `THAM_GIA`:
  - `TrangThaiHoatDong`: `[TrangThaiHoatDong]=N'Tạm nghỉ' OR [TrangThaiHoatDong]=N'Đã nghỉ' OR [TrangThaiHoatDong]=N'Đang tham gia'`
  - `XepLoai`: `[XepLoai]=N'Chưa đánh giá' OR [XepLoai]=N'Kém' OR [XepLoai]=N'Trung bình' OR [XepLoai]=N'Khá' OR [XepLoai]=N'Tích cực' OR [XepLoai] IS NULL`
  - `HinhThucRoi`: `[HinhThucRoi]=N'Buộc thôi sinh hoạt' OR [HinhThucRoi]=N'Tự nguyện xin rút' OR [HinhThucRoi] IS NULL`
  - `CK_NgayThamGia`: `[NgayRoiDi] IS NULL OR [NgayRoiDi]>=[NgayGiaNhap]`
- `LICH_SINH_HOAT`:
  - `ThuTrongTuan`: `[ThuTrongTuan]=N'Chủ nhật' OR [ThuTrongTuan]=N'Thứ 7' OR [ThuTrongTuan]=N'Thứ 6' OR [ThuTrongTuan]=N'Thứ 5' OR [ThuTrongTuan]=N'Thứ 4' OR [ThuTrongTuan]=N'Thứ 3' OR [ThuTrongTuan]=N'Thứ 2'`
  - `CK_ThoiGianSinhHoat`: `[ThoiGianKetThuc]>[ThoiGianBatDau]`
- `HOAT_DONG`:
  - `TrangThai`: `[TrangThai]=N'Đã hủy' OR [TrangThai]=N'Đã hoàn thành' OR [TrangThai]=N'Đang diễn ra' OR [TrangThai]=N'Sắp diễn ra' OR [TrangThai]=N'Từ chối' OR [TrangThai]=N'Đã duyệt' OR [TrangThai]=N'Chờ duyệt'`
  - `CK_NgayToChuc`: `[NgayKetThuc]>=[NgayBatDau]`
- `DIEM_DANH`:
  - `TrangThaiDiemDanh`: `[TrangThaiDiemDanh]=N'Có phép' OR [TrangThaiDiemDanh]=N'Vắng mặt' OR [TrangThaiDiemDanh]=N'Có mặt'`
- `KHEN_THUONG_KY_LUAT`:
  - `LoaiQuyetDinh`: `[LoaiQuyetDinh]=N'Kỷ luật' OR [LoaiQuyetDinh]=N'Khen thưởng'`
  - `CK_DoiTuongKhenThuong`: `[MaSV] IS NOT NULL AND [MaCLB] IS NULL OR [MaSV] IS NULL AND [MaCLB] IS NOT NULL` (ràng buộc XOR: chỉ cá nhân sinh viên hoặc tập thể CLB).
- `TAI_KHOAN`:
  - `VaiTro`: `[VaiTro]='SINH_VIEN' OR [VaiTro]='CHU_NHIEM' OR [VaiTro]='ADMIN'`

### 2.3. Filtered Unique Index (`sys.indexes`)
1. `UX_ThamGia_Dang` trên `THAM_GIA`: duy nhất cặp `(MaSV, MaCLB)` với điều kiện lọc `([TrangThaiHoatDong]=N'Đang tham gia')`, ngăn chặn một sinh viên tham gia trùng nhiều bản ghi đang hoạt động trong cùng CLB.
2. `UX_ChucVu_ChuNhiem` trên `LICH_SU_CHUC_VU`: duy nhất `MaCLB` với điều kiện lọc `([ChucVu]=N'Chủ nhiệm' AND [NgayKetThuc] IS NULL)`, đảm bảo mỗi CLB tại một thời điểm chỉ có tối đa một Chủ nhiệm đang đương nhiệm.

### 2.4. Triggers (`sys.triggers`)
1. `TRG_KiemTraNganSachHoatDong` (`HOAT_DONG` - `FOR INSERT, UPDATE`): chặn `NganSachDuKien < 0` hoặc `NganSachThucTe < 0`; nếu `TrangThai = N'Đã hoàn thành'` thì bắt buộc `NganSachThucTe IS NOT NULL`.
2. `TRG_KiemTraDieuKienBoNhiem` (`LICH_SU_CHUC_VU` - `FOR INSERT, UPDATE`): khi bổ nhiệm chức vụ đang mở (`NgayKetThuc IS NULL`), bắt buộc sinh viên phải có bản ghi `THAM_GIA` ở trạng thái `N'Đang tham gia'` tại CLB đó (bỏ qua khi đóng chức vụ tức `NgayKetThuc IS NOT NULL`).
3. `TRG_DongBoTrangThaiThamGia` (`THAM_GIA` - `AFTER UPDATE`): kiểm tra `TRIGGER_NESTLEVEL() <= 1`; khi cập nhật `NgayRoiDi` từ `NULL` sang có giá trị mà `TrangThaiHoatDong` vẫn là `N'Đang tham gia'`, tự động chuyển sang `N'Đã nghỉ'`.
4. `TRG_KiemTraNgayDiemDanh` (`DIEM_DANH` - `FOR INSERT, UPDATE`): bắt buộc `NgayDiemDanh` nằm trong khoảng `[HOAT_DONG.NgayBatDau, HOAT_DONG.NgayKetThuc]`.
5. `TRG_KiemTraNgayGiaNhapCLB` (`THAM_GIA` - `FOR INSERT, UPDATE`): bắt buộc `NgayGiaNhap >= CLB_DOI_NHOM.NgayThanhLap`.

### 2.5. Views, Functions và Stored Procedures (`sys.objects`)
- **Views (5)**: `v_ThongKeTongQuanCLB`, `v_DanhSachThanhVienChiTiet`, `v_TheoDoiHoatDongSuKien`, `v_LichSinhHoatToanTruong`, `v_HoSoThanhTichSinhVien`.
- **Functions (5)**:
  - Scalar: `fn_DemThanhVienHienTai`, `fn_TongKinhPhiThucTeCLB`, `fn_DanhGiaTichCucSinhVien`.
  - Table-Valued: `fn_DanhSachHoatDongTrongKhoang` (inline TVF), `fn_LichSuSinhVienToanDien` (multi-statement TVF).
- **Stored Procedures (6)**:
  - `sp_CapNhatTrangThaiHoatDong`: tự động đồng bộ trạng thái hoạt động theo ngày hiện tại (`Sắp diễn ra` / `Đang diễn ra` / `Đã hoàn thành`).
  - `sp_DuyetHoatDong`: xử lý phê duyệt (`Đã duyệt` / `Sắp diễn ra`) hoặc `Từ chối` kế hoạch hoạt động.
  - `sp_ThemThanhVienCLB`: tiếp nhận sinh viên vào CLB vào `THAM_GIA` và mở (hoặc mở lại khi tái gia nhập cùng nhiệm kỳ) dòng chức vụ `Thành viên` trong `LICH_SU_CHUC_VU`.
  - `sp_CapNhatRoiCLB`: cập nhật `NgayRoiDi`, `HinhThucRoi`, `LyDoRoi`, `NguoiQuyetDinhRoi` trên `THAM_GIA` và đóng chức vụ đang mở trong `LICH_SU_CHUC_VU`.
  - `sp_GhiNhanDiemDanh`: ghi nhận hoặc cập nhật điểm danh sinh viên theo ngày cho sự kiện.
  - `sp_BaoCaoTongKetCLB`: tổng hợp số liệu báo cáo tổng kết CLB phục vụ màn hình in A4.

---

## 3. Kiến trúc phân quyền & Luồng nghiệp vụ

### 3.1. Bốn giao diện Trang chủ (`HomeController.cs`)
1. **Admin Đoàn - Hội (`ADMIN`)**: Dashboard điều hành toàn trường gồm tổng số CLB đang hoạt động (`9`), tổng kinh phí giải ngân của các sự kiện đã hoàn thành (`155.700.000 đ` trên `10` sự kiện `Đã hoàn thành`), lượt thành viên & sinh viên thực tế đang tham gia, biểu đồ phân bổ loại hình tổ chức, Top 5 CLB, danh sách sự kiện cần xử lý và lịch sinh hoạt trong ngày.
2. **Ban Chủ Nhiệm (`CHU_NHIEM`)**: Phạm vi dữ liệu bị khóa theo `Claim "MaCLB"` của CLB đang phụ trách; theo dõi thành viên CLB, lịch sinh hoạt, kế hoạch hoạt động và điểm danh của CLB mình.
3. **Sinh viên (`SINH_VIEN`)**: Không gian cá nhân theo `Claim "MaSV"`, hiển thị các CLB đang sinh hoạt, chức vụ, lịch sinh hoạt liên quan, thành tích khen thưởng cá nhân và hồ sơ toàn diện.
4. **Khách tham quan (Chưa đăng nhập)**: Cổng thông tin công khai giới thiệu các CLB/Đội/Nhóm, lịch sinh hoạt chung, sự kiện đang/sắp diễn ra (ẩn dữ liệu ngân sách) và Bảng vàng khen thưởng cá nhân.

### 3.2. Luồng trạng thái hoạt động (`HOAT_DONG`)
- Lập kế hoạch mới (`Activity/Create`) -> `Chờ duyệt`.
- Admin thẩm định (`Activity/Approve` -> `sp_DuyetHoatDong`): chuyển sang `Đã duyệt` / `Sắp diễn ra` hoặc `Từ chối`.
- `sp_CapNhatTrangThaiHoatDong` (gọi khi mở `Home/Index` và `Activity/Index`): tự động chuyển sang `Đang diễn ra` hoặc `Đã hoàn thành` theo `NgayBatDau` / `NgayKetThuc` (với `Đã hoàn thành`, trigger `TRG_KiemTraNganSachHoatDong` yêu cầu đã cập nhật `NganSachThucTe`).
- Admin có thể hủy (`Đã hủy`) hoặc xóa (`Activity/Delete`) các hoạt động đang ở trạng thái `Chờ duyệt` / `Đã hủy` và chưa có dữ liệu `DIEM_DANH`.

### 3.3. Công thức tính KPI & Biểu đồ Phân tích Kinh phí trên Dashboard
- `TongSoCLB`: `SELECT COUNT(*) FROM CLB_DOI_NHOM WHERE TrangThaiHoatDong = N'Đang hoạt động'`.
- `TongSuKien`: `SELECT COUNT(*) FROM HOAT_DONG WHERE TrangThai = N'Đã hoàn thành'` (tính trực tiếp trên `HOAT_DONG`, không cộng qua `TO_CHUC` để tránh nhân đôi sự kiện đồng tổ chức; dữ liệu chuẩn hiện tại là `10`).
- `TongKinhPhiGiaiNgan`: `SELECT ISNULL(SUM(NganSachThucTe), 0) FROM HOAT_DONG WHERE TrangThai = N'Đã hoàn thành'` (dữ liệu chuẩn hiện tại là `155.700.000 đ`).
- **Quy mô dữ liệu nghiệp vụ hiện hành** (sau `Migration_09_EnrichMockData.sql` và `Migration_10_SeedUpcomingEvents.sql`): `9` CLB/Đội/Nhóm có mô tả đầy đủ, toàn bộ `870` sinh viên trong `SINH_VIEN` đều đã có bản ghi tham gia `THAM_GIA`, `1.000` bản ghi `LICH_SU_CHUC_VU` (duy trì đúng `9` Chủ nhiệm đương nhiệm), `10` sự kiện `Đã hoàn thành` (`35` lượt điểm danh/sự kiện, tổng kinh phí `155.700.000 đ`), `5` sự kiện công khai `Sắp diễn ra` (`HD12`–`HD16`), và `57` tài khoản trong `TAI_KHOAN`.
- **Biểu đồ tương tác Phân tích Kinh phí & Hoạt động** (`HomeController.GetBudgetAnalytics`, `GetBudgetDrilldown`, `ExportBudgetAnalyticsExcel`): chỉ dành cho `ADMIN` và `CHU_NHIEM` (`CHU_NHIEM` bị ép phạm vi về `MaCLB` trong Claims); hỗ trợ lọc khung thời gian (`UTC+7`, tự động gom theo ngày nếu `<= 31` ngày hoặc theo tháng nếu `> 31` ngày), so sánh kỳ liền trước, drill-down chi tiết sự kiện theo mốc thời gian và xuất Excel 2 sheet qua `ClosedXML`.

### 3.4. Quản lý Tài khoản (`AccountManagementController.cs`)
- Chỉ `ADMIN` được truy cập (`[Authorize(Roles = "ADMIN")]`), hiển thị ở menu sidebar **Quản lý Tài khoản**.
- Hiển thị 4 thẻ thống kê (Tổng tài khoản kèm số tài khoản `BatBuocDoiMatKhau = 1`, Admin, Ban Chủ Nhiệm, Sinh viên), bộ lọc theo `VaiTro`, trạng thái mật khẩu và từ khóa tìm kiếm.
- Bảo vệ lớp xác thực thứ 2 (Step-up Authentication qua Session 10 phút): Admin cần nhập lại mật khẩu cá nhân (`VerifyAdminPassword`) để mở khóa cột thông tin mật khẩu và thao tác `ResetPassword`, có nút `LockSensitiveView` để khóa lại bất cứ lúc nào.
- Hỗ trợ đặt lại mật khẩu (`ResetPassword`, POST): kiểm tra phiên đã mở khóa trên server; chặn Admin tự reset tài khoản đang đăng nhập; sinh mật khẩu tạm theo mã định danh (`MaSV` / `MaCB` hoặc mật khẩu mặc định cấu hình hệ thống); băm qua `IPasswordService` và bật `BatBuocDoiMatKhau = 1`.

---

## 4. Hạn chế đã biết & Hướng mở rộng phát triển trong tương lai
1. **Luồng sinh viên tự đăng ký tham gia**: Bổ sung bảng đơn xin gia nhập CLB (`DON_GIA_NHAP`) để sinh viên gửi yêu cầu trực tuyến và Ban Chủ Nhiệm phê duyệt vào `THAM_GIA`, đồng thời bổ sung bảng đăng ký sự kiện (`DANG_KY_SU_KIEN`) để mở rộng điểm danh cho sinh viên ngoài CLB chủ trì.
2. **Nhật ký kiểm toán hệ thống (`AUDIT_LOG`)**: Lưu vết thao tác phê duyệt kế hoạch hoạt động, chỉnh sửa ngân sách dự kiến/thực tế, đặt lại mật khẩu và ban hành quyết định khen thưởng/kỷ luật.
3. **Quyết toán kinh phí chi tiết**: Mở rộng phần quyết toán theo từng khoản thu/chi và cho phép đính kèm chứng từ minh chứng (PDF/ảnh hóa đơn).
4. **Kiêm nhiệm đa vai trò & Thu hồi phiên tức thì**: Hỗ trợ một sinh viên nắm giữ nhiều vai trò quản trị ở các CLB hoặc nhiệm kỳ khác nhau, đồng thời tích hợp cơ chế thu hồi/làm mới cookie xác thực tức thì khi có thay đổi chức vụ Chủ nhiệm.
5. **Tách biệt cấu hình Demo**: Chế độ đăng nhập nhanh `DemoAccounts` chỉ nên kích hoạt ở môi trường `Development`, tắt khi triển khai `Production`.
