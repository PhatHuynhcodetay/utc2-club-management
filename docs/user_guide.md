# SÁCH HƯỚNG DẪN SỬ DỤNG VÀ ĐẶC TẢ CHỨC NĂNG HỆ THỐNG
# HỆ THỐNG QUẢN LÝ CÂU LẠC BỘ / ĐỘI / NHÓM UTC2
## (UTC2 CLUB MANAGEMENT SYSTEM - USER MANUAL & FUNCTIONAL SPECIFICATION)

> **Học phần**: Hệ Quản trị Cơ sở dữ liệu & Lập trình Web  
> **Sinh viên thực hiện**: Huỳnh Tấn Phát - MSSV: `6551071062`  
> **Đơn vị đào tạo**: Trường Đại học Giao thông Vận tải - Phân hiệu tại TP. Hồ Chí Minh (UTC2)  
> **Nền tảng phát triển**: ASP.NET Core MVC (.NET 10), C#, Razor Views, Microsoft SQL Server  
> **Phiên bản tài liệu**: `1.0.0` - Phát hành: `Tháng 10/2026`

---

## MỤC LỤC

1. [CHƯƠNG 1: TỔNG QUAN HỆ THỐNG & HƯỚNG DẪN CÀI ĐẶT](#chương-1-tổng-quan-hệ-thống--hướng-dẫn-cài-đặt)
   - [1.1. Mục đích và phạm vi ứng dụng](#11-mục-đích-và-phạm-vi-ứng-dụng)
   - [1.2. Yêu cầu môi trường vận hành](#12-yêu-cầu-môi-trường-vận-hành)
   - [1.3. Cài đặt Cơ sở Dữ liệu & Cấu hình kết nối](#13-cài-đặt-cơ-sở-dữ-liệu--cấu-hình-kết-nối)
   - [1.4. Khởi chạy ứng dụng Web](#14-khởi-chạy-ứng-dụng-web)
   - [1.5. Bố cục giao diện chung (Master Layout)](#15-bố-cục-giao-diện-chung-master-layout)
2. [CHƯƠNG 2: BẢNG ĐIỀU KHIỂN TRANG CHỦ (DASHBOARD)](#chương-2-bảng-điều-khiển-trang-chủ-dashboard)
   - [2.1. Ý nghĩa 4 thẻ chỉ số KPI cốt lõi](#21-ý-nghĩa-4-thẻ-chỉ-số-kpi-cốt-lõi)
   - [2.2. Biểu đồ thống kê trực quan (Chart.js)](#22-biểu-đồ-thống-kê-trực-quan-chartjs)
   - [2.3. Tiện ích sự kiện sắp tới & Lịch sinh hoạt hôm nay](#23-tiện-ích-sự-kiện-sắp-tới--lịch-sinh-hoạt-hôm-nay)
3. [CHƯƠNG 3: PHÂN HỆ QUẢN LÝ CÁN BỘ & SINH VIÊN](#chương-3-phân-hệ-quản-lý-cán-bộ--sinh-viên)
   - [3.1. Quản lý hồ sơ Cán bộ phụ trách](#31-quản-lý-hồ-sơ-cán-bộ-phụ-trách)
   - [3.2. Quản lý danh sách Sinh viên](#32-quản-lý-danh-sách-sinh-viên)
   - [3.3. Hồ sơ thành tích sinh viên (Student Portfolio)](#33-hồ-sơ-thành-tích-sinh-viên-student-portfolio)
4. [CHƯƠNG 4: PHÂN HỆ CÂU LẠC BỘ & THỜI KHÓA BIỂU SINH HOẠT](#chương-4-phân-hệ-câu-lạc-bộ--thời-khóa-biểu-sinh-hoạt)
   - [4.1. Danh mục Câu lạc bộ / Đội / Nhóm](#41-danh-mục-câu-lạc-bộ--đội--nhóm)
   - [4.2. Quản lý Lịch sinh hoạt định kỳ tuần](#42-quản-lý-lịch-sinh-hoạt-định-kỳ-tuần)
5. [CHƯƠNG 5: PHÂN HỆ QUẢN LÝ THÀNH VIÊN & BAN CHỦ NHIỆM](#chương-5-phân-hệ-quản-lý-thành-viên--ban-chủ-nhiệm)
   - [5.1. Danh sách chi tiết thành viên & Bộ lọc đa chiều](#51-danh-sách-chi-tiết-thành-viên--bộ-lọc-đa-chiều)
   - [5.2. Quy trình tiếp nhận thành viên mới](#52-quy-trình-tiếp-nhận-thành-viên-mới)
   - [5.3. Quy trình cho thành viên rời CLB](#53-quy-trình-cho-thành-viên-rời-clb)
   - [5.4. Quy trình bổ nhiệm Ban chủ nhiệm & Bẫy lỗi xếp loại](#54-quy-trình-bổ-nhiệm-ban-chủ-nhiệm--bẫy-lỗi-xếp-loại)
6. [CHƯƠNG 6: PHÂN HỆ KẾ HOẠCH HOẠT ĐỘNG, PHÊ DUYỆT & ĐIỂM DANH](#chương-6-phân-hệ-kế-hoạch-hoạt-động-phê-duyệt--điểm-danh)
   - [6.1. Danh sách kế hoạch sự kiện & Lọc theo khoảng ngày](#61-danh-sách-kế-hoạch-sự-kiện--lọc-theo-khoảng-ngày)
   - [6.2. Lập kế hoạch sự kiện mới](#62-lập-kế-hoạch-sự-kiện-mới)
   - [6.3. Quy trình phê duyệt sự kiện của Cán bộ Đoàn/Hội](#63-quy-trình-phê-duyệt-sự-kiện-của-cán-bộ-đoànhội)
   - [6.4. Nghiệp vụ điểm danh sự kiện theo ngày](#64-nghiệp-vụ-điểm-danh-sự-kiện-theo-ngày)
7. [CHƯƠNG 7: PHÂN HỆ KHEN THƯỞNG, KỶ LUẬT & BÁO CÁO TỔNG KẾT](#chương-7-phân-hệ-khen-thưởng-kỷ-luật--báo-cáo-tổng-kết)
   - [7.1. Quản lý Quyết định Khen thưởng & Kỷ luật](#71-quản-lý-quyết-định-khen-thưởng--kỷ-luật)
   - [7.2. Xem & In báo cáo tổng kết đa chiều (Khổ A4)](#72-xem--in-báo-cáo-tổng-kết-đa-chiều-khổ-a4)
   - [7.3. Xuất file báo cáo thống kê Excel (.xlsx)](#73-xuất-file-báo-cáo-thống-kê-excel-xlsx)
8. [CHƯƠNG 8: BẢNG ĐỐI CHIẾU THÀNH PHẦN CSDL VÀ XỬ LÝ LỖI](#chương-8-bảng-đối-chiếu-thành-phần-csdl-và-xử-lý-lỗi)
   - [8.1. Ma trận ánh xạ 20 thành phần CSDL SQL Server](#81-ma-trận-ánh-xạ-20-thành-phần-csdl-sql-server)
   - [8.2. Các thông báo cảnh báo nghiệp vụ và cách xử lý](#82-các-thông-báo-cảnh-báo-nghiệp-vụ-và-cách-xử-lý)

---

## CHƯƠNG 1: TỔNG QUAN HỆ THỐNG & HƯỚNG DẪN CÀI ĐẶT

### 1.1. Mục đích và phạm vi ứng dụng
Hệ thống **Quản lý Câu lạc bộ / Đội / Nhóm UTC2** được xây dựng nhằm tin học hóa và thống nhất toàn diện các quy trình quản lý phong trào sinh viên tại Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. Hệ thống bao quát vòng đời hoạt động của các tổ chức ngoại khóa:
- Quản lý danh mục mô hình tổ chức (CLB Học thuật, Đội Tình nguyện, Nhóm Thể thao / Sở thích).
- Quản lý nhân sự: Cán bộ Đoàn/Hội phụ trách, danh sách sinh viên tham gia, biến động thành viên và bổ nhiệm ban chủ nhiệm các nhiệm kỳ.
- Quản lý kế hoạch hoạt động: Lập kế hoạch, thẩm định phê duyệt kinh phí, tổ chức thực hiện và điểm danh từng ngày.
- Quản lý thi đua: Khen thưởng, kỷ luật, tổng kết đánh giá mức độ tích cực và xuất báo cáo nghiệp vụ.

### 1.2. Yêu cầu môi trường vận hành
Để triển khai và vận hành hệ thống, máy tính phát triển / máy chủ cần chuẩn bị:
- **Hệ điều hành**: Windows 10 / 11 hoặc Windows Server.
- **Môi trường thực thi .NET**: [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) trở lên.
- **Hệ quản trị CSDL**: Microsoft SQL Server 2017, 2019, 2022 hoặc SQL Server LocalDB / Express.
- **Trình duyệt Web hiện đại**: Google Chrome, Microsoft Edge, Mozilla Firefox (hỗ trợ HTML5, CSS Grid và ES6 JavaScript).
- **Bộ công cụ khuyến nghị**: Visual Studio 2022 / 2026 hoặc Visual Studio Code.

### 1.3. Cài đặt Cơ sở Dữ liệu & Cấu hình kết nối
#### Bước 1: Chạy Script khởi tạo CSDL
1. Mở công cụ **SQL Server Management Studio (SSMS)** hoặc **Azure Data Studio**.
2. Kết nối tới máy chủ SQL Server của bạn (`localhost`, `.\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB`).
3. Mở tệp kịch bản SQL đặt tại đường dẫn:
   `BTL_SQL_LTWEB/Database/QuanLyCLB_Doi_Nhom_UTC2_HuynhTanPhat.sql`
4. Bấm **Execute (F5)** để khởi tạo:
   - Cơ sở dữ liệu: `QuanLyCLB_UTC2`
   - 10 Bảng quan hệ với đầy đủ khóa chính, khóa ngoại, ràng buộc CHECK và DEFAULT.
   - 5 SQL Views, 5 Functions (Scalar & Table-Valued), 5 Stored Procedures và 5 Triggers.
   - Toàn bộ dữ liệu mẫu ban đầu để phục vụ thử nghiệm.

#### Bước 2: Cấu hình Chuỗi Kết Nối trong Web
Mở tệp `appsettings.json` trong thư mục dự án `BTL_SQL_LTWEB/` và cấu hình tham số `DefaultConnection`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=QuanLyCLB_UTC2;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```
> **Lưu ý quan trọng**:
> - Nếu sử dụng phiên bản SQL Server Express có tên instance, thay thế `localhost` bằng `.\\SQLEXPRESS` hoặc `localhost\\SQLEXPRESS`.
> - Tham số `TrustServerCertificate=True;` là bắt buộc trên .NET mới để chấp nhận chứng chỉ mã hóa nội bộ của SQL Server, tránh phát sinh lỗi `SSL Provider error 0`.

### 1.4. Khởi chạy ứng dụng Web
Mở cửa sổ dòng lệnh (Terminal / PowerShell) tại thư mục `BTL_SQL_LTWEB/BTL_SQL_LTWEB` và thực thi:

```powershell
# 1. Khôi phục các gói phụ thuộc (NuGet packages)
dotnet restore

# 2. Biên dịch dự án và kiểm tra cú pháp
dotnet build

# 3. Khởi chạy máy chủ Web
dotnet run
```
Hoặc sử dụng chế độ tự động tải lại mã nguồn (Hot Reload):
```powershell
dotnet watch
```
Sau khi khởi chạy thành công, mở trình duyệt web và truy cập theo địa chỉ mặc định:
`http://localhost:5003`

---

### 1.5. Bố cục giao diện chung (Master Layout)

Giao diện hệ thống được thiết kế theo tiêu chuẩn công thái học hiện đại với tông màu nhận diện thương hiệu Đại học Giao thông Vận tải UTC2:
- **Xanh Navy UTC2** (`#211747`): Đại diện cho sự trang trọng, học thuật và quyền hạn.
- **Xanh Biển Năng Động** (`#0072BC`): Điểm nhấn điều hướng và các nút hành động chính.
- **Vàng Kim UTC2** (`#F7B928`): Tôn vinh khen thưởng, sao xếp loại và huy hiệu thi đua.

```
+---------------------------------------------------------------------------------------+
|  [Logo UTC2] HỆ THỐNG QUẢN LÝ CLB/ĐỘI/NHÓM UTC2          [🔔 Thông báo] [👤 Admin]   |
+-----------------------------------+---------------------------------------------------+
|  [☰ Thu gọn Sidebar]             |  Đường dẫn: Trang chủ > Phân hệ hiện tại          |
|                                   +---------------------------------------------------+
|  📊 Dashboard Quản Trị            |                                                   |
|  🏢 Câu Lạc Bộ / Đội / Nhóm       |  [NỘI DUNG MÀN HÌNH CHỨC NĂNG]                     |
|  📅 Lịch Sinh Hoạt Tuần           |  - Thẻ KPI / Thống kê                             |
|  👥 Chi Tiết Thành Viên           |  - Bảng dữ liệu có phân trang & tìm kiếm          |
|  🎯 Kế Hoạch Hoạt Động            |  - Biểu mẫu nhập liệu & Modal xác nhận            |
|  📝 Điểm Danh Sự Kiện             |                                                   |
|  🏆 Khen Thưởng & Kỷ Luật         |                                                   |
|  🎓 Hồ Sơ Sinh Viên               |                                                   |
|  👔 Cán Bộ Phụ Trách              |                                                   |
|  📑 Báo Cáo Tổng Kết CLB          |                                                   |
+-----------------------------------+---------------------------------------------------+
|  © 2026 UTC2 - BTL Hệ Quản trị CSDL & Lập trình Web - SV: Huỳnh Tấn Phát (6551071062) |
+---------------------------------------------------------------------------------------+
```

#### Các tính năng điều hướng thông minh:
1. **Nút Thu gọn Sidebar (3 gạch)**:
   - Trên màn hình máy tính (Desktop/Laptop): Nhấn nút để thu gọn Sidebar sang trái, mở rộng 100% diện tích làm việc cho các bảng dữ liệu lớn. Hệ thống tự động ghi nhớ trạng thái này vào `localStorage` của trình duyệt.
   - Trên thiết bị di động / Tablet: Nhấn nút để mở Sidebar dạng trượt mượt mà (Off-canvas) kèm lớp phủ mờ phía sau. Chạm vào lớp mờ để đóng menu.
2. **Hộp thông báo phản hồi (Flash Toastr / Alerts)**:
   - Mọi thông báo Thành công (`TempData["SuccessMessage"]`) hoặc Lỗi cảnh báo (`TempData["ErrorMessage"]`) được hiển thị nổi bật ở góc trên nội dung và tự động đóng sau 6 giây để không làm phiền người dùng.

---

## CHƯƠNG 2: BẢNG ĐIỀU KHIỂN TRANG CHỦ (DASHBOARD)

- **Đường dẫn truy cập**: `/` hoặc `/Home/Index`
- **Bộ điều khiển phụ trách**: `HomeController`
- **Thành phần CSDL tích hợp**: SQL Views `v_ThongKeTongQuanCLB`, `v_TheoDoiHoatDongSuKien`, `v_LichSinhHoatToanTruong`.

Trang chủ là trung tâm điều hành cung cấp góc nhìn đa chiều, tức thì về toàn bộ hoạt động phong trào của Nhà trường.

```
+---------------------------------------------------------------------------------------+
|  [TỔNG SỐ CLB]       [LƯỢT THÀNH VIÊN]     [SỰ KIỆN HỌC KỲ]      [TỔNG KINH PHÍ]      |
|     12 Tổ chức          55 Lượt TG            8 Hoạt động          145.000.000 VNĐ    |
+---------------------------------------------------------------------------------------+
|  [Biểu đồ Cơ cấu Tổ chức]                 |  [Biểu đồ Trạng thái Hoạt động]           |
|  (Pie Chart: CLB, Đội, Nhóm)              |  (Bar Chart: Đã xong, Đang chạy, Sắp tới) |
+-------------------------------------------+-------------------------------------------+
|  🎯 SỰ KIỆN SẮP DIỄN RA TRONG TUẦN        |  📅 LỊCH SINH HOẠT HÔM NAY                |
|  - Mùa Hè Xanh (CTXH) - 15/11/2026        |  - CLB Lập trình IT: 17:30 - C102         |
|  - Hội Thảo AI (CLB Tin học) - 20/11/2026 |  - Đội Công tác Xã hội: 18:00 - Sân A4    |
+-------------------------------------------+-------------------------------------------+
```

### 2.1. Ý nghĩa 4 thẻ chỉ số KPI cốt lõi
1. **Tổng số Tổ chức Hoạt động**: Đếm số lượng các CLB, Đội, Nhóm đang ở trạng thái `Đang hoạt động`.
2. **Tổng số Lượt Thành viên**: Tổng hợp số lượt sinh viên đang tham gia sinh hoạt thực tế tại các tổ chức. Hệ thống phân định rõ ràng giữa *Lượt tham gia* (một sinh viên có thể tham gia nhiều CLB) và *Số lượng cá nhân sinh viên thực tế*.
3. **Số Sự kiện trong Kỳ**: Tổng số lượng các hoạt động/sự kiện đã và đang được triển khai trong năm học/học kỳ.
4. **Tổng Ngân sách Giải ngân**: Tổng số tiền kinh phí thực tế đã được chi trả và giải ngân cho các hoạt động đã hoàn thành.

### 2.2. Biểu đồ thống kê trực quan (Chart.js)
- **Biểu đồ tròn (Doughnut Chart) - Phân loại Mô hình**: Phản ánh tỷ lệ cơ cấu giữa các hình thức tổ chức tại UTC2 (Câu lạc bộ học thuật, Đội xung kích tình nguyện, Nhóm sở thích văn-thể-mỹ).
- **Biểu đồ cột (Bar Chart) - Tiến độ Sự kiện**: Thống kê số lượng hoạt động theo các trạng thái vòng đời: *Đã hoàn thành*, *Đang diễn ra*, *Sắp diễn ra* và *Đã duyệt*.

### 2.3. Tiện ích sự kiện sắp tới & Lịch sinh hoạt hôm nay
- **Widget Sự kiện sắp tới**: Lọc tự động các sự kiện có trạng thái `Sắp diễn ra` hoặc `Đã duyệt` có ngày tổ chức gần nhất, hiển thị kèm đơn vị chủ trì, ngày bắt đầu và dự toán kinh phí.
- **Widget Lịch sinh hoạt hôm nay**: Tự động lấy thứ trong tuần hiện tại (Thứ Hai đến Chủ Nhật) và đối chiếu với View `v_LichSinhHoatToanTruong` để nhắc nhở các buổi sinh hoạt định kỳ diễn ra trong ngày kèm phòng sinh hoạt.

---

## CHƯƠNG 3: PHÂN HỆ QUẢN LÝ CÁN BỘ & SINH VIÊN

### 3.1. Quản lý hồ sơ Cán bộ phụ trách
- **Đường dẫn**: `/Officer` (Danh sách), `/Officer/Create` (Thêm mới), `/Officer/Edit/{id}` (Sửa), `/Officer/Delete/{id}` (Xóa).
- **Bảng CSDL**: `CAN_BO`.

Cán bộ là các thầy cô, giảng viên hoặc cán bộ chuyên trách Đoàn Thanh niên - Hội Sinh viên được phân công đồng hành, định hướng và phê duyệt các hoạt động của CLB.

#### Hướng dẫn thao tác:
1. **Tìm kiếm Cán bộ**: Nhập tên cán bộ, mã cán bộ hoặc chức vụ vào thanh tìm kiếm và nhấn nút `Tìm kiếm`.
2. **Thêm mới Cán bộ**:
   - Nhấn nút `+ Thêm Cán Bộ`.
   - Nhập thông tin bắt buộc: *Mã cán bộ* (vd: `CB010`), *Họ và tên*, *Chức vụ* (vd: Giảng viên, Bí thư Đoàn khoa), *Email*, *Số điện thoại*, *Đơn vị công tác*.
   - Nhấn `Lưu thông tin`.
3. **Chỉnh sửa / Xóa**:
   - Bấm nút icon Bút chì (Sửa) để cập nhật số điện thoại, chức vụ.
   - Nút Thùng rác (Xóa): Hệ thống sẽ kiểm tra ràng buộc toàn vẹn; nếu cán bộ đang được phân công phụ trách CLB hoặc từng ký duyệt hoạt động thì CSDL sẽ từ chối xóa để đảm bảo toàn vẹn dữ liệu.

---

### 3.2. Quản lý danh sách Sinh viên
- **Đường dẫn**: `/Student` (Danh sách có phân trang), `/Student/Create` (Thêm mới), `/Student/Edit/{id}` (Sửa), `/Student/Delete/{id}` (Xóa).
- **Bảng CSDL**: `SINH_VIEN`.

```
+---------------------------------------------------------------------------------------+
|  DANH SÁCH SINH VIÊN UTC2                            [🔍 Tìm theo Mã/Tên/Lớp] [+ Thêm] |
+-----------+--------------------+----------+-----+---------------+---------------------+
| Mã SV     | Họ và Tên          | Lớp      | Phái| Số Điện Thoại | Hành động           |
+-----------+--------------------+----------+-----+---------------+---------------------+
| 6551071062| Huỳnh Tấn Phát     | CNTT K65 | Nam | 0901234567    | [👁 Hồ sơ] [✏] [🗑]  |
| 6551071001| Nguyễn Văn An      | KTOT K65 | Nam | 0912345678    | [👁 Hồ sơ] [✏] [🗑]  |
+-----------+--------------------+----------+-----+---------------+---------------------+
|  Trang: [◀] [1]  2   3  [▶]                                      Tổng cộng: 52 SV    |
+---------------------------------------------------------------------------------------+
```

#### Các quy tắc nghiệp vụ:
- **Phân trang thông minh**: Hiển thị 10 hoặc 15 sinh viên trên mỗi trang, giúp trang tải tức thì.
- **Kiểm tra định dạng (Validation)**:
  - Mã sinh viên là duy nhất (Khóa chính).
  - Kiểm tra tính hợp lệ của định dạng Email (`@utc2.edu.vn` hoặc email cá nhân) và Số điện thoại (đủ 10 chữ số).

---

### 3.3. Hồ sơ thành tích sinh viên (Student Portfolio)
- **Đường dẫn**: `/Student/Details/{id}` (Ví dụ: `/Student/Details/6551071062`)
- **Thành phần CSDL**: View `v_HoSoThanhTichSinhVien`, Scalar Function `fn_DanhGiaTichCucSinhVien`, Table-Valued Function `fn_LichSuSinhVienToanDien`.

Đây là tính năng điểm nhấn số hóa học đường, đóng vai trò như **Sổ tay đoàn viên / Hồ sơ ngoại khóa điện tử** của sinh viên trong suốt quá trình học tập tại UTC2.

```
+---------------------------------------------------------------------------------------+
|  [AVATAR]  HUỲNH TẤN PHÁT - 6551071062                    [Huy hiệu: RẤT TÍCH CỰC ⭐] |
|            Lớp: CNTT K65 | Email: phat.ht@utc2.edu.vn | Khoa: Công nghệ Thông tin     |
+---------------------+---------------------+---------------------+---------------------+
|  🏢 2 CLB THAM GIA  |  🎯 5 SỰ KIỆN CÓ MẶT|  🏆 2 KHEN THƯỞNG   |  ⚠️ 0 KỶ LUẬT       |
+---------------------+---------------------+---------------------+---------------------+
|  DÒNG THỜI GIAN HOẠT ĐỘNG (TIMELINE TOÀN DIỆN)                                       |
|                                                                                       |
|  ● [20/09/2024 -> Hiện tại] GIA NHẬP CLB TIN HỌC                                      |
|    Trạng thái: Đang tham gia | Xếp loại: Xuất sắc                                     |
|                                                                                       |
|  ● [15/10/2024 -> 30/06/2025] BỔ NHIỆM CHỨC VỤ                                        |
|    Chức vụ: Trưởng Ban Kỹ thuật - CLB Tin học (Nhiệm kỳ 2024-2025)                     |
|                                                                                       |
|  ● [26/03/2026] THAM GIA HOẠT ĐỘNG SỰ KIỆN                                           |
|    Sự kiện: Hội thảo Chuyển đổi số trong Giao thông 2026 (Vai trò: Ban kỹ thuật)      |
|    Điểm danh: Có mặt                                                                  |
|                                                                                       |
|  ● [19/05/2026] KHEN THƯỞNG CẤP TRƯỜNG                                                |
|    Quyết định số: QĐ-KT-2026-05 | Nội dung: Có thành tích xuất sắc phong trào sinh viên|
+---------------------------------------------------------------------------------------+
```

#### Các thành phần chính trên trang Portfolio:
1. **Thẻ KPI Cá nhân**: Tổng hợp tức thời số lượng tổ chức sinh viên đã tham gia, số sự kiện có mặt, số quyết định khen thưởng và kỷ luật (trích xuất từ View `v_HoSoThanhTichSinhVien`).
2. **Huy hiệu Đánh giá tích cực (fn_DanhGiaTichCucSinhVien)**:
   - `⭐⭐⭐ Rất tích cực`: Sinh viên có từ 3 sự kiện có mặt trở lên và không bị kỷ luật.
   - `⭐⭐ Tích cực`: Có từ 1 đến 2 sự kiện tham gia.
   - `Cần cải thiện`: Chưa tham gia sự kiện nào hoặc có kỷ luật cần phấn đấu thêm.
3. **Dòng thời gian hoạt động (fn_LichSuSinhVienToanDien)**:
   - Tự động xâu chuỗi mọi sự kiện theo thứ tự thời gian: Từ ngày gia nhập CLB, các chức vụ được bổ nhiệm theo nhiệm kỳ, các ngày điểm danh sự kiện cho đến quyết định khen thưởng.
   - Hệ thống đảm bảo hiển thị chuẩn tiếng Việt Unicode có dấu (`Hiện tại`, `Đang tham gia`).

---

## CHƯƠNG 4: PHÂN HỆ CÂU LẠC BỘ & THỜI KHÓA BIỂU SINH HOẠT

### 4.1. Danh mục Câu lạc bộ / Đội / Nhóm
- **Đường dẫn**: `/Club` (Xem danh sách), `/Club/Create` (Thành lập mới), `/Club/Edit/{id}` (Cập nhật), `/Club/Details/{id}` (Xem chi tiết).
- **Thành phần CSDL**: Bảng `CLB_DOI_NHOM`, View `v_ThongKeTongQuanCLB`, Hàm `fn_DemThanhVienHienTai`, Hàm `fn_TongKinhPhiThucTeCLB`.

#### Các tính năng chính:
- **Chuyển đổi Chế độ Xem (View Mode)**:
  - **Chế độ Thẻ (Cards View)**: Trình bày sinh động dạng thẻ lưới, hiển thị logo đại diện, loại hình (CLB/Đội/Nhóm), ngày thành lập, cán bộ phụ trách, số lượng thành viên thực tế (được tính bằng hàm `fn_DemThanhVienHienTai`) và tổng kinh phí hoạt động (tính bằng hàm `fn_TongKinhPhiThucTeCLB`).
  - **Chế độ Bảng (Table View)**: Dành cho công tác thống kê quản trị, hỗ trợ sắp xếp và xem nhanh toàn bộ thông số kỹ thuật.
- **Thành lập CLB mới**:
  - Nhập *Mã CLB* (vd: `CLB_AI`), *Tên đầy đủ*, *Loại hình* (Câu lạc bộ / Đội tình nguyện / Nhóm sở thích), *Ngày thành lập*, chọn *Cán bộ cố vấn phụ trách* và *Mô tả hoạt động*.

---

### 4.2. Quản lý Lịch sinh hoạt định kỳ tuần
- **Đường dẫn**: `/Schedule`
- **Thành phần CSDL**: Bảng `LICH_SINH_HOAT`, View `v_LichSinhHoatToanTruong`.

Hệ thống số hóa toàn bộ thời khóa biểu sinh hoạt cố định trong tuần của các tổ chức nhằm tránh trùng lịch phòng và giúp sinh viên toàn trường dễ dàng theo dõi để đăng ký tham gia.

```
+---------------------------------------------------------------------------------------+
|  THỜI KHÓA BIỂU SINH HOẠT ĐỊNH KỲ TOÀN TRƯỜNG                   [+ Đăng ký lịch mới]  |
+---------------------------------------------------------------------------------------+
|  [THỨ HAI]                                                                            |
|  ● CLB TIẾNG ANH (UTC2 English Club)                                                  |
|    - Khung giờ: 17:30 - 19:30 | Phòng: C201 (Dãy C)                                   |
|    - Cán bộ phụ trách: ThS. Hoàng Thị Lan | Nội dung: Luyện phản xạ giao tiếp         |
|    - Thao tác: [Sửa] [Xóa]                                                            |
|                                                                                       |
|  [THỨ NĂM]                                                                            |
|  ● CÂU LẠC BỘ TIN HỌC                                                                 |
|    - Khung giờ: 18:00 - 20:30 | Phòng: Lab 3 (Khu E)                                  |
|    - Cán bộ phụ trách: ThS. Huỳnh Tấn Phát | Nội dung: Lập trình Web & AI                 |
|    - Thao tác: [Sửa] [Xóa]                                                            |
+---------------------------------------------------------------------------------------+
```

#### Quy trình quản lý lịch:
1. **Thêm lịch mới**: Chọn CLB -> Chọn Thứ trong tuần (Thứ 2 đến Chủ nhật) -> Chọn giờ bắt đầu & kết thúc -> Nhập phòng sinh hoạt và nội dung sinh hoạt chính.
2. **Xóa lịch sinh hoạt an toàn**: Bấm nút `Xóa`, hệ thống hiển thị **Modal xác nhận** hỏi rõ người dùng trước khi gửi lệnh thực thi xuống CSDL nhằm ngăn chặn thao tác bấm nhầm.

---

## CHƯƠNG 5: PHÂN HỆ QUẢN LÝ THÀNH VIÊN & BAN CHỦ NHIỆM

- **Đường dẫn**: `/ClubMember`
- **Bộ điều khiển**: `ClubMemberController`
- **Thành phần CSDL**: View `v_DanhSachThanhVienChiTiet`, Stored Procedure `sp_ThemThanhVienCLB`, `sp_CapNhatRoiCLB`, Bảng `LICH_SU_CHUC_VU`, Trigger `TRG_KiemTraDieuKienBoNhiem`, Trigger `TRG_KiemTraNgayGiaNhapCLB`.

Đây là phân hệ cốt lõi quản lý biến động nhân sự, theo dõi khen thưởng nội bộ và quá trình công tác của từng cá nhân.

```
+---------------------------------------------------------------------------------------+
|  QUẢN LÝ THÀNH VIÊN CHI TIẾT                  [+ Tiếp nhận SV] [⭐ Bổ nhiệm BCN]       |
+---------------------------------------------------------------------------------------+
|  Bộ lọc: [Tất cả CLB ▼]  [Trạng thái: Đang tham gia ▼]  [Xếp loại: Tích cực ▼] [🔍 Tìm] |
+-----------+--------------------+----------------+-----------+-----------+-------------+
| Mã SV     | Họ và Tên          | CLB            | Chức vụ   | Xếp loại  | Hành động   |
+-----------+--------------------+----------------+-----------+-----------+-------------+
| 6551071062| Huỳnh Tấn Phát     | CLB Tin học    | Chủ nhiệm | Tích cực  | [🚪 Cho rời]|
| 6551071015| Lê Thị Mai         | CLB Tiếng Anh  | Thành viên| Khá       | [🚪 Cho rời]|
+-----------+--------------------+----------------+-----------+-----------+-------------+
```

### 5.1. Danh sách chi tiết thành viên & Bộ lọc đa chiều
Dữ liệu được nạp trực tiếp từ View `v_DanhSachThanhVienChiTiet`, tích hợp bộ 3 tiêu chí lọc kết hợp:
1. **Lọc theo CLB**: Xem riêng thành viên của 1 tổ chức hoặc toàn trường.
2. **Lọc theo Trạng thái**: `Đang tham gia` hoặc `Đã nghỉ`.
3. **Lọc theo Xếp loại**: `Xuất sắc`, `Tích cực`, `Khá`, `Trung bình`, `Kém`.

---

### 5.2. Quy trình tiếp nhận thành viên mới
- **Thao tác**: Nhấn nút `+ Tiếp Nhận Thành Viên` (`/ClubMember/Create`).
- **Thực thi dưới CSDL**: Gọi Stored Procedure `sp_ThemThanhVienCLB`.

```
[Form Tiếp Nhận Thành Viên Mới]
1. Chọn Sinh viên: [6551071062 - Huỳnh Tấn Phát      ▼]
2. Chọn CLB tiếp nhận: [CLB Tiếng Anh (CLB_TA)       ▼]
3. Ngày gia nhập: [20/10/2026]
4. Nhiệm kỳ ban đầu: [2026-2027]
                       [HỦY BỎ]   [XÁC NHẬN TIẾP NHẬN]
```

#### Cơ chế kiểm tra toàn vẹn tự động:
- **Kiểm tra trùng lặp (Stored Procedure)**: Nếu sinh viên đã là thành viên đang hoạt động trong CLB này, Stored Procedure sẽ chủ động chặn lại và trả về lỗi: *"Lỗi: Sinh viên đã tham gia CLB này và đang hoạt động!"*.
- **Kiểm tra ngày thành lập (Trigger TRG_KiemTraNgayGiaNhapCLB)**: Nếu người dùng chọn ngày gia nhập trước ngày thành lập của CLB, Trigger sẽ kích hoạt lệnh `ROLLBACK` và ném thông báo: *"Lỗi: Ngày gia nhập không được trước ngày thành lập CLB!"*. Giao diện sẽ hiển thị ngay cảnh báo màu đỏ thân thiện cho người dùng.
- **Tự động gán chức vụ**: Ngay khi tiếp nhận thành công, Stored Procedure sẽ tự động tạo một bản ghi chức vụ ban đầu là `"Thành viên"` trong bảng `LICH_SU_CHUC_VU`.

---

### 5.3. Quy trình cho thành viên rời CLB
- **Thao tác**: Bấm nút `🚪 Cho rời` tại dòng của sinh viên trong danh sách.
- **Thực thi dưới CSDL**: Gọi Stored Procedure `sp_CapNhatRoiCLB`.
- **Cơ chế xử lý chuẩn**:
  1. Stored Procedure tự động chốt ngày kết thúc chức vụ hiện tại của thành viên trong bảng `LICH_SU_CHUC_VU` (`NgayKetThuc = Ngày hiện tại`).
  2. Cập nhật trạng thái trong bảng `THAM_GIA` thành `Đã nghỉ` và lưu `NgayRoiDi`.
  3. Hệ thống xử lý thông minh để không kích hoạt nhầm Trigger bổ nhiệm (đã được ghi nhận chi tiết tại Sổ tay Troubleshooting).

---

### 5.4. Quy trình bổ nhiệm Ban chủ nhiệm & Bẫy lỗi xếp loại
- **Thao tác**: Bấm nút `⭐ Bổ Nhiệm Chức Vụ` (`/ClubMember/Appoint`).
- **Thành phần CSDL**: Bảng `LICH_SU_CHUC_VU`, Trigger `TRG_KiemTraDieuKienBoNhiem`.

```
[Biểu Mẫu Bổ Nhiệm Ban Chủ Nhiệm / Cán Bộ Đoàn]
1. Chọn Sinh viên: [6551071062 - Huỳnh Tấn Phát   ▼]
2. Thuộc CLB: [CLB Tin học (CLB_IT)              ▼]
3. Chức vụ mới: [Chủ nhiệm CLB                   ▼] (Chủ nhiệm / Phó chủ nhiệm / Trưởng ban)
4. Nhiệm kỳ: [2026-2027]
5. Ngày bắt đầu giữ chức vụ: [01/10/2026]
                       [HỦY BỎ]   [LƯU BỔ NHIỆM]
```

#### Quy tắc nghiệp vụ bảo vệ bởi Trigger:
Nếu cố tình chọn một sinh viên **đã rời CLB** hoặc sinh viên **chưa từng tham gia CLB** để bổ nhiệm chức vụ, Trigger `TRG_KiemTraDieuKienBoNhiem` sẽ phát hiện ngay lập tức và ném lỗi:
> *"LỖI: Chỉ có thể bổ nhiệm chức vụ cho sinh viên đang hoạt động trong CLB!"*

Ứng dụng Web sẽ bắt chính xác ngoại lệ này và hiển thị hộp thoại cảnh báo để người quản trị kiểm tra lại nhân sự.

---

## CHƯƠNG 6: PHÂN HỆ KẾ HOẠCH HOẠT ĐỘNG, PHÊ DUYỆT & ĐIỂM DANH

### 6.1. Danh sách kế hoạch sự kiện & Lọc theo khoảng ngày
- **Đường dẫn**: `/Activity`
- **Thành phần CSDL**: View `v_TheoDoiHoatDongSuKien`, Table-Valued Function `fn_DanhSachHoatDongTrongKhoang`.

Trang hiển thị toàn bộ các hoạt động, hội thảo, phong trào tình nguyện của sinh viên với các thông tin: *Tên hoạt động*, *Quy mô*, *Địa điểm*, *Thời gian*, *Kinh phí dự kiến*, *Kinh phí thực tế*, *Chênh lệch ngân sách* và *Trạng thái duyệt*.

#### Bộ lọc thời gian chuyên nghiệp:
Người dùng có thể chọn `Từ ngày` và `Đến ngày` rồi bấm `Lọc hoạt động`. Hệ thống sẽ gọi trực tiếp Function `fn_DanhSachHoatDongTrongKhoang(@TuNgay, @DenNgay)` trong SQL Server để trả về chính xác danh sách các sự kiện diễn ra trong khoảng thời gian được chỉ định.

---

### 6.2. Lập kế hoạch sự kiện mới
- **Đường dẫn**: `/Activity/Create`
- **Thành phần CSDL**: Bảng `HOAT_DONG`, Bảng `TO_CHUC`, Trigger `TRG_KiemTraNganSachHoatDong`, Check Constraint `CK_ThoiGianHoatDong`.

```
[Biểu Mẫu Lập Kế Hoạch Hoạt Động Mới]
- Tên hoạt động: [Hội thảo Khoa học Trẻ Giao thông 2026]
- Quy mô: [Toàn trường ▼] (Toàn trường / Cấp khoa / Nội bộ CLB)
- Địa điểm: [Hội trường C1 - Cơ sở chính UTC2]
- Ngày bắt đầu: [15/11/2026]  -  Ngày kết thúc: [16/11/2026]
- Đơn vị chủ trì: [CLB Tin học ▼]
- Đơn vị phối hợp: [CLB Tiếng Anh, Đội CTXH] (Cho phép chọn nhiều)
- Dự toán kinh phí: [15,000,000 VNĐ]
                       [HỦY BỎ]   [GỬI DUYỆT KẾ HOẠCH]
```

#### Ràng buộc toàn vẹn:
- **Thời gian**: Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu. Ràng buộc CHECK `CK_ThoiGianHoatDong` sẽ ngăn chặn nếu nhập sai.
- **Ngân sách**: Dự toán kinh phí không được là số âm. Hoạt động sau khi tạo sẽ tự động mang trạng thái ban đầu là `Chờ duyệt`.

---

### 6.3. Quy trình phê duyệt sự kiện của Cán bộ Đoàn/Hội
- **Thao tác**: Nhấn nút `Phê duyệt` trên danh sách sự kiện (`/Activity/Approve`).
- **Thực thi dưới CSDL**: Gọi Stored Procedure `sp_DuyetHoatDong`.

Chỉ Cán bộ phụ trách mới có quyền thực hiện nghiệp vụ này. Người dùng chọn Cán bộ duyệt, ngày duyệt và quyết định:
- **Phê duyệt**: Chuyển trạng thái hoạt động thành `Đã duyệt` (hoặc `Sắp diễn ra`), lưu mã cán bộ duyệt và ngày duyệt.
- **Từ chối**: Chuyển trạng thái hoạt động thành `Từ chối` kèm lý do giải trình.

---

### 6.4. Nghiệp vụ điểm danh sự kiện theo ngày
- **Đường dẫn**: `/Attendance`
- **Bộ điều khiển**: `AttendanceController`
- **Thành phần CSDL**: Bảng `DIEM_DANH`, Stored Procedure `sp_GhiNhanDiemDanh`, Trigger `TRG_KiemTraNgayDiemDanh`.

Phân hệ điểm danh là một trong những tính năng có độ phức tạp cao nhất, được tối ưu UX triệt để cho người dùng:

```
+---------------------------------------------------------------------------------------+
|  ĐIỂM DANH SỰ KIỆN PHONG TRÀO                                                         |
|  Hoạt động: [Hội Thảo Trí Tuệ Nhân Tạo (CLB Tin học) ▼]                               |
|  Ngày điểm danh: [◀ Ngày trước] [Ngày 1 (26/03/2026) - ✓ Đã điểm danh ▼] [Ngày sau ▶] |
+---------------------------------------------------------------------------------------+
|  [Tổng số SV: 25]   [Có mặt: 22]   [Có phép: 2]   [Vắng mặt: 1]   [✓ Đã điểm danh đủ] |
+---------------------------------------------------------------------------------------+
|  Tiện ích nhanh: [✓ Đánh dấu tất cả Có Mặt]                                           |
+-----------+--------------------+----------+---------------------+---------------------+
| Mã SV     | Họ và Tên          | Lớp      | Trạng thái          | Ghi chú / Vai trò   |
+-----------+--------------------+----------+---------------------+---------------------+
| 6551071062| Huỳnh Tấn Phát     | CNTT K65 | (●) Có mặt ( ) P ( )V| Ban tổ chức         |
| 6551071002| Trần Thị Bích      | KTOT K65 | ( ) Có mặt (●) P ( )V| Có đơn xin phép     |
+-----------+--------------------+----------+---------------------+---------------------+
|                                                       [LƯU KẾT QUẢ ĐIỂM DANH]         |
+---------------------------------------------------------------------------------------+
```

#### Các bước thực hiện điểm danh:
1. **Bước 1**: Chọn hoạt động cần điểm danh từ menu thả xuống.
2. **Bước 2**: Chọn ngày điểm danh thông qua **Dropdown thông minh** hoặc các nút điều hướng `[◀ Ngày trước]` / `[Ngày sau ▶]`. Nhãn từng ngày sẽ báo rõ ngày đó đã từng được điểm danh hay chưa.
3. **Bước 3**: Điểm danh cho từng sinh viên bằng cách tích chọn nút tương ứng:
   - **Có mặt** (Nút xanh lá)
   - **Có phép** (Nút vàng cam)
   - **Vắng mặt** (Nút đỏ)
   - *Mẹo*: Sử dụng nút `✓ Đánh dấu tất cả Có Mặt` để hoàn tất nhanh toàn bộ danh sách trong 1 giây.
4. **Bước 4**: Bấm `LƯU KẾT QUẢ ĐIỂM DANH`. Hệ thống sẽ duyệt qua danh sách và gọi Stored Procedure `sp_GhiNhanDiemDanh` để cập nhật đồng loạt vào CSDL.

#### Bẫy lỗi Trigger ngày điểm danh (TRG_KiemTraNgayDiemDanh):
Nếu phát sinh tình huống người dùng nhập hoặc chọn một ngày nằm ngoài khoảng thời gian diễn ra sự kiện (trước `NgayBatDau` hoặc sau `NgayKetThuc`), Trigger `TRG_KiemTraNgayDiemDanh` sẽ chặn đứng giao dịch và thông báo:
> *"Lỗi: Ngày điểm danh phải nằm trong khoảng thời gian diễn ra hoạt động!"*

---

## CHƯƠNG 7: PHÂN HỆ KHEN THƯỞNG, KỶ LUẬT & BÁO CÁO TỔNG KẾT

### 7.1. Quản lý Quyết định Khen thưởng & Kỷ luật
- **Đường dẫn**: `/RewardDiscipline` (Danh sách), `/RewardDiscipline/Create` (Ban hành quyết định mới).
- **Thành phần CSDL**: Bảng `KHEN_THUONG_KY_LUAT`, Check Constraint `CK_DoiTuongKhenThuong`.

Phân hệ lưu trữ toàn bộ các hình thức thi đua (Khen thưởng, Giấy khen Đoàn trường, Kỷ luật khiển trách...) đối với cá nhân sinh viên hoặc tập thể CLB.

```
[Biểu Mẫu Ban Hành Quyết Định Khen Thưởng / Kỷ Luật]
- Số quyết định: [QĐ-KT-2026-08]
- Loại hình: (●) Khen thưởng    ( ) Kỷ luật
- Đối tượng áp dụng:
  (●) Cá nhân Sinh viên   --> [6551071062 - Huỳnh Tấn Phát ▼]
  ( ) Tập thể CLB         --> (Dropdown CLB sẽ tự động ẩn đi)
- Hình thức: [Giấy khen Đoàn trường cấp Phân hiệu]
- Đơn vị ban hành: [Ban Chấp hành Đoàn trường UTC2]
- Ngày ban hành: [27/10/2026]
- Nội dung tóm tắt: [Khen thưởng thành tích xuất sắc trong chiến dịch Mùa Hè Xanh 2026]
                       [HỦY BỎ]   [BAN HÀNH QUYẾT ĐỊNH]
```

#### Quy tắc nghiệp vụ bắt buộc (Ràng buộc XOR):
Theo Check Constraint `CK_DoiTuongKhenThuong`, một quyết định **bắt buộc chỉ được áp dụng cho 1 đối tượng duy nhất**: Hoặc là Cá nhân sinh viên, HOẶC là Tập thể CLB (không được chọn cả 2 và không được để trống cả 2). Giao diện Web đã tích hợp sẵn cơ chế chuyển đổi thông minh: Khi chọn `Cá nhân Sinh viên`, ô chọn CLB sẽ tự động xóa trắng và ẩn đi; ngược lại khi chọn `Tập thể CLB`, ô chọn sinh viên sẽ bị vô hiệu hóa.

---

### 7.2. Xem & In báo cáo tổng kết đa chiều (Khổ A4)
- **Đường dẫn**: `/Report` hoặc `/Report/ClubSummary?maCLB={maCLB}`
- **Thành phần CSDL**: Stored Procedure `sp_BaoCaoTongKetCLB` (Trả về 4 tập kết quả DataSet).

Báo cáo tổng kết tập hợp toàn bộ bức tranh hoạt động của một tổ chức qua Stored Procedure `sp_BaoCaoTongKetCLB`. Người dùng chỉ cần chọn CLB cần báo cáo, hệ thống sẽ thực thi thủ tục và tự động bóc tách 4 tập kết quả:
1. **Khối 1: Thông tin pháp lý & Hồ sơ tổ chức**: Tên CLB, loại hình, ngày thành lập, cán bộ phụ trách, trạng thái hoạt động.
2. **Khối 2: Thống kê Cơ cấu Thành viên**: Tổng số thành viên, số lượng ban chủ nhiệm đương nhiệm, xếp loại đánh giá (Xuất sắc, Tích cực, Khá).
3. **Khối 3: Bảng danh sách các hoạt động đã tổ chức**: Tên sự kiện, thời gian, kinh phí thực tế giải ngân, số lượng sinh viên tham dự.
4. **Khối 4: Bảng thành tích khen thưởng & Kỷ luật**: Toàn bộ quyết định khen thưởng của tổ chức.

#### Tính năng In Báo Cáo Chuẩn A4:
Nhấn nút `🖨 In Báo Cáo (A4)` ở góc phải màn hình. Giao diện Web sẽ tự động ẩn thanh điều hướng Navbar, Sidebar, các nút bấm thao tác và chuyển sang định dạng trang in văn bản hành chính nhà nước có đầy đủ quốc hiệu, tiêu ngữ, ngày tháng năm và vị trí ký tên xác nhận của Cán bộ Đoàn / Ban Chủ nhiệm CLB.

---

### 7.3. Xuất file báo cáo thống kê Excel (.xlsx)
- **Đường dẫn kích hoạt**: Nút `📥 Xuất Excel (.xlsx)` trên trang Báo cáo (`/Report/ExportExcel?maCLB={maCLB}`).
- **Công nghệ phụ trách**: Thư viện xử lý bảng tính cao cấp **ClosedXML**.

Tệp tin Excel xuất ra được định dạng hoàn hảo chuẩn văn phòng với các tiêu chuẩn thiết kế:
- **Đầu trang thương hiệu**: Quốc hiệu, Tên trường (UTC2), Tiêu đề báo cáo chữ in hoa in đậm màu xanh Navy UTC2 (`#211747`).
- **Phân tách 4 bảng dữ liệu rõ ràng**:
  - Bảng 1: Thông tin chung tổ chức.
  - Bảng 2: Danh sách Ban Chủ Nhiệm và cán bộ cốt cán đương nhiệm.
  - Bảng 3: Bảng kê chi tiết các hoạt động đã tổ chức kèm cột kinh phí định dạng số tiền tệ rõ ràng (`#,##0 VNĐ`).
  - Bảng 4: Quyết định khen thưởng / kỷ luật đã nhận.
- **Định dạng trực quan**:
  - Tiêu đề các cột mang dải màu xanh biển UTC2 chữ trắng in đậm (`#0072BC`).
  - Dòng dữ liệu được kẻ viền mỏng (`Thin Border`) gọn gàng, tự động căn giữa cho các cột Mã, Ngày tháng và căn phải cho cột Số tiền.
  - Cột Excel tự động co giãn độ rộng vừa vặn với nội dung (`AdjustToContents`), không bị tràn chữ hay che khuất dữ liệu.

---

## CHƯƠNG 8: BẢNG ĐỐI CHIẾU THÀNH PHẦN CSDL VÀ XỬ LÝ LỖI

### 8.1. Ma trận ánh xạ 20 thành phần CSDL SQL Server

Nhằm phục vụ cho việc chấm điểm và bảo vệ bài tập lớn, bảng dưới đây đối chiếu chi tiết 100% các thành phần CSDL đã được lập trình nhúng vào Web:

| STT | Tên Thành Phần Trong SQL Server | Loại Thành Phần | Vị Trí Module Triển Khai Trên Web | Mục Đích Nghiệp Vụ Cụ Thể |
| :---: | :--- | :--- | :--- | :--- |
| **1** | `v_ThongKeTongQuanCLB` | SQL View | `HomeController` / `ClubController` | Thống kê số lượng thành viên, kinh phí cho 4 thẻ KPI Dashboard và danh sách CLB. |
| **2** | `v_LichSinhHoatToanTruong` | SQL View | `ScheduleController` / `HomeController` | Hiển thị thời khóa biểu sinh hoạt định kỳ Thứ 2 - CN toàn trường và widget lịch hôm nay. |
| **3** | `v_DanhSachThanhVienChiTiet` | SQL View | `ClubMemberController` | Nạp danh sách thành viên chi tiết kèm bộ lọc CLB, trạng thái hoạt động và xếp loại. |
| **4** | `v_TheoDoiHoatDongSuKien` | SQL View | `ActivityController` / `HomeController` | Theo dõi tiến độ sự kiện, chênh lệch dự toán/thực tế và widget sự kiện sắp diễn ra. |
| **5** | `v_HoSoThanhTichSinhVien` | SQL View | `StudentController` (Details) | Tổng hợp số CLB, số hoạt động tham gia, số khen thưởng trên Portfolio cá nhân SV. |
| **6** | `fn_DemThanhVienHienTai` | Scalar Function | `ClubController` / `ReportController` | Tính đếm chính xác số thành viên đang tham gia thực tế của một CLB. |
| **7** | `fn_TongKinhPhiThucTeCLB` | Scalar Function | `ClubController` / `ReportController` | Tính tổng ngân sách giải ngân của toàn bộ sự kiện do một CLB đứng ra tổ chức. |
| **8** | `fn_DanhGiaTichCucSinhVien` | Scalar Function | `StudentController` (Details) | Tự động xếp loại mức độ tích cực (Rất tích cực / Tích cực / Cần cải thiện) cho SV. |
| **9** | `fn_DanhSachHoatDongTrongKhoang`| Table Function | `ActivityController` (Bộ lọc ngày) | Lọc và trả về danh sách sự kiện diễn ra giữa 2 mốc thời gian (Từ ngày -> Đến ngày). |
| **10**| `fn_LichSuSinhVienToanDien` | Table Function | `StudentController` (Details) | Truy vấn chuỗi dòng thời gian (Timeline) gia nhập, chức vụ, điểm danh và thi đua của SV. |
| **11**| `sp_ThemThanhVienCLB` | Stored Procedure | `POST: ClubMember/Create` | Tiếp nhận SV vào CLB, kiểm tra trùng lặp và tự động khởi tạo chức vụ ban đầu. |
| **12**| `sp_CapNhatRoiCLB` | Stored Procedure | `POST: ClubMember/Leave` | Cập nhật sinh viên rời CLB, tự động chốt ngày kết thúc chức vụ đương nhiệm. |
| **13**| `sp_DuyetHoatDong` | Stored Procedure | `POST: Activity/Approve` | Cán bộ duyệt kế hoạch, cập nhật trạng thái 'Đã duyệt', lưu vết cán bộ và ngày duyệt. |
| **14**| `sp_GhiNhanDiemDanh` | Stored Procedure | `POST: Attendance/Record` | Ghi nhận hoặc cập nhật trạng thái điểm danh sinh viên trong từng ngày diễn ra sự kiện. |
| **15**| `sp_BaoCaoTongKetCLB` | Stored Procedure | `GET: Report/ClubSummary` & Excel | Đọc đồng thời 4 tập kết quả DataSet để xuất báo cáo in A4 và xuất file Excel. |
| **16**| `TRG_KiemTraDieuKienBoNhiem` | SQL Trigger | `POST: ClubMember/Appoint` | Bắt buộc sinh viên phải đang tham gia CLB mới được bổ nhiệm chức vụ BCN. |
| **17**| `TRG_KiemTraNgayDiemDanh` | SQL Trigger | `POST: Attendance/Record` | Bắt buộc ngày điểm danh phải nằm trong khoảng thời gian diễn ra hoạt động. |
| **18**| `TRG_KiemTraNgayGiaNhapCLB` | SQL Trigger | `POST: ClubMember/Create` | Bắt buộc ngày gia nhập CLB không được diễn ra trước ngày thành lập của CLB đó. |
| **19**| `TRG_DongBoTrangThaiThamGia`| SQL Trigger | `POST: ClubMember/Leave` | Tự động đồng bộ trạng thái tham gia thành 'Đã nghỉ' khi có cập nhật ngày rời đi. |
| **20**| `TRG_KiemTraNganSachHoatDong` | SQL Trigger | `POST: Activity/Create & Edit` | Kiểm soát ngân sách không âm và bắt buộc có ngân sách thực tế khi sự kiện hoàn thành. |

---

### 8.2. Các thông báo cảnh báo nghiệp vụ và cách xử lý

Trong quá trình sử dụng hệ thống, người dùng có thể gặp một số cảnh báo kiểm soát dữ liệu do CSDL SQL Server trả về. Dưới đây là ý nghĩa và cách xử lý:

| Thông báo cảnh báo hiển thị trên giao diện Web | Nguyên nhân nghiệp vụ | Hướng dẫn xử lý |
| :--- | :--- | :--- |
| **"Lỗi: Sinh viên đã tham gia CLB này và đang hoạt động!"** | Người dùng đang thực hiện tiếp nhận một sinh viên vào một CLB mà bạn sinh viên đó vốn đã đang là thành viên. | Kiểm tra lại danh sách thành viên hiện tại của CLB. Nếu sinh viên trước đó đã nghỉ và nay muốn quay lại, cần cập nhật trạng thái thay vì thêm mới. |
| **"Lỗi: Ngày điểm danh phải nằm trong khoảng thời gian diễn ra hoạt động!"** | Ngày người dùng chọn để điểm danh nằm ngoài khoảng từ `NgayBatDau` đến `NgayKetThuc` của sự kiện. | Chọn lại ngày điểm danh nằm đúng trong khoảng thời gian sự kiện đã đăng ký và được duyệt. |
| **"LỖI: Chỉ có thể bổ nhiệm chức vụ cho sinh viên đang hoạt động trong CLB!"** | Người dùng đang cố gắng bổ nhiệm chức vụ Ban chủ nhiệm cho một sinh viên chưa gia nhập CLB hoặc đã có trạng thái 'Đã nghỉ'. | Kiểm tra lại sinh viên cần bổ nhiệm. Hãy chắc chắn rằng sinh viên đã được tiếp nhận vào CLB trước khi bổ nhiệm chức vụ. |
| **"Lỗi: Ngày gia nhập không được trước ngày thành lập CLB!"** | Người dùng chọn ngày gia nhập của sinh viên là một ngày trong quá khứ trước cả ngày CLB ra mắt. | Điều chỉnh lại ngày gia nhập cho phù hợp với mốc thời gian thành lập của CLB. |
| **"Quyết định khen thưởng chỉ được áp dụng cho Cá nhân SV HOẶC Tập thể CLB"** | Form ban hành quyết định gửi lên không hợp lệ (để trống cả 2 hoặc chọn cả 2). | Sử dụng nút radio trên giao diện để chọn rõ ràng đối tượng nhận quyết định là Cá nhân hay Tập thể. |

---

## LỜI KẾT & THÔNG TIN BẢN QUYỀN

Tài liệu này được biên soạn đầy đủ, chi tiết như một cuốn sổ tay hướng dẫn nghiệp vụ và đặc tả chức năng hệ thống cho đồ án **Học phần Hệ Quản trị Cơ sở dữ liệu & Lập trình Web** tại UTC2.

Mọi ý kiến đóng góp hoặc thắc mắc trong quá trình cài đặt, vận hành hệ thống xin vui lòng liên hệ:
- **Tác giả đề tài**: Huỳnh Tấn Phát
- **Mã số sinh viên**: `6551071062`
- **Lớp**: Công nghệ Thông tin - Khóa K65
- **Trường**: Trường Đại học Giao thông Vận tải - Phân hiệu tại TP. Hồ Chí Minh
