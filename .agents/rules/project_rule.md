# CÁC QUY TẮC CƠ BẢN DÀNH CHO AI & QUY TRÌNH PHÁT TRIỂN (PROJECT RULES)

> **Dự án**: Hệ thống Quản lý Câu lạc bộ / Đội / Nhóm UTC2 (BTL Hệ Quản trị CSDL & Lập trình Web)  
> **Công nghệ**: ASP.NET Core MVC (.NET 10), C#, Razor Views, Microsoft SQL Server  
> **Cơ sở dữ liệu**: `QuanLyCLB_UTC2` (10 Bảng, 5 Views, 5 Functions, 5 Stored Procedures, 5 Triggers)

---

## 1. Giới hạn can thiệp & Quản lý Thư viện
- **Chỉ sửa đổi đúng phạm vi**: Chỉ thay đổi các file liên quan trực tiếp đến nhiệm vụ hoặc chức năng đang triển khai. Tuyệt đối không tự ý refactor các module đang hoạt động ổn định nếu không có yêu cầu cụ thể.
- **Quản lý Thư viện (NuGet / Client Libraries)**:
  - KHÔNG tự tiện cài đặt thêm package NuGet (ví dụ: Dapper, EF Core, AutoMapper, FluentValidation, ...) hoặc thư viện frontend (npm/lib) mà chưa thống nhất trước với người dùng.
  - Ưu tiên sử dụng tối đa các thư viện chuẩn của .NET (`Microsoft.Data.SqlClient`, `System.Data`, ADO.NET / EF Core đã được phê duyệt).
  - Khi cần bổ sung thư viện mới, phải giải thích rõ lý do, lợi ích và xin xác nhận.

---

## 2. Kiến trúc & Phong cách viết mã (Coding Standards)
- **Kiến trúc MVC rõ ràng**:
  - **Models**: Chứa Data Models (ánh xạ cấu trúc bảng), ViewModels (dành riêng cho hiển thị/form nhập liệu), DTOs. Tách biệt rõ ràng giữa ViewModel và Database Entity.
  - **Controllers**: Chỉ xử lý luồng điều hướng, tiếp nhận request, gọi tầng xử lý nghiệp vụ/data, trả về View hoặc JSON. Không viết logic truy vấn SQL dài dòng trực tiếp trong Controller (nên tách qua Service/Repository/DAL).
  - **Views**: Razor Views chỉ phụ trách giao diện, render dữ liệu từ ViewModel, không truy vấn CSDL hay xử lý nghiệp vụ phức tạp tại View.
- **Quy chuẩn đặt tên (Naming Conventions)**:
  - C# Classes, Methods, Properties, Public Members: `PascalCase` (vd: `ClubController`, `GetClubStatistics`, `FullName`).
  - Biến cục bộ, tham số hàm: `camelCase` (vd: `studentId`, `clubName`).
  - Private fields: `_camelCase` (vd: `_configuration`, `_connectionString`).
  - Razor Views: Đặt tên trùng khớp với Action Method (`Index.cshtml`, `Details.cshtml`, `Create.cshtml`).
- **Chú thích (Comments)**:
  - Comment ngắn gọn bằng tiếng Việt tại các hàm xử lý nghiệp vụ quan trọng, các đoạn gọi Stored Procedure, Function hoặc xử lý bắt lỗi Trigger.

---

## 3. Nguyên tắc Tương tác Cơ sở dữ liệu (Database Integration)
- **Tận dụng tối đa thành phần CSDL đã hoàn thiện**:
  - Database `QuanLyCLB_UTC2` đã được chuẩn bị đầy đủ: **10 Tables, 5 Views, 5 Functions, 5 Procedures, 5 Triggers**.
  - **Views**: Sử dụng cho các màn hình danh sách, thống kê, xem chi tiết (vd: `v_ThongKeTongQuanCLB`, `v_DanhSachThanhVienChiTiet`, `v_HoSoThanhTichSinhVien`, `v_LichSinhHoatToanTruong`, `v_TheoDoiHoatDongSuKien`).
  - **Stored Procedures**: Bắt buộc dùng cho các nghiệp vụ chính có giao dịch và kiểm tra logic (vd: `sp_ThemThanhVienCLB`, `sp_CapNhatRoiCLB`, `sp_DuyetHoatDong`, `sp_GhiNhanDiemDanh`, `sp_BaoCaoTongKetCLB`).
  - **Functions**: Gọi trực tiếp khi cần tính toán, tra cứu theo khoảng thời gian hoặc thống kê (vd: `fn_DemThanhVienHienTai`, `fn_TongKinhPhiThucTeCLB`, `fn_DanhGiaTichCucSinhVien`, `fn_DanhSachHoatDongTrongKhoang`, `fn_LichSuSinhVienToanDien`).
  - **Triggers**: Phải nắm vững hành vi của 5 Triggers để xử lý try-catch và hiển thị thông báo thân thiện khi Trigger kích hoạt `ROLLBACK TRANSACTION` và ném `RAISERROR`.
- **Phòng chống tấn công SQL Injection**:
  - Tuyệt đối KHÔNG cộng chuỗi SQL (`string.Format` hay `$"SELECT ... WHERE id = '{id}'"`).
  - Luôn luôn sử dụng `SqlParameter` hoặc các tham số của ORM cho mọi truy vấn.
- **Quy tắc Mã hóa & Kiểm chứng Script SQL (Encoding & Migration Verification)**:
  - Mọi file `.sql` trong `Database/` phải lưu **UTF-8 CÓ BOM**.
  - Khi chạy file `.sql` bằng `sqlcmd` phải dùng tham số `-f 65001`; nếu chạy bằng cách khác (`Invoke-Sqlcmd`, ADO.NET) phải đọc file bằng UTF-8 trước khi gửi.
  - Sau MỖI lần chạy migration có chuỗi tiếng Việt, phải in kết quả truy vấn kiểm tra lỗi font:
    `SELECT OBJECT_NAME(object_id) FROM sys.sql_modules WHERE definition COLLATE Latin1_General_BIN2 LIKE N'%Ä%' OR definition COLLATE Latin1_General_BIN2 LIKE N'%á»%' OR definition COLLATE Latin1_General_BIN2 LIKE N'%áº%'` (phải ra `0` dòng) và xác nhận `sp_helptext` của đối tượng vừa tạo hiển thị tiếng Việt đúng.
  - Không ghi `"chạy lặp lại không lỗi"` làm bằng chứng cho tính đúng đắn: phải in kết quả thực tế của hành vi được sửa.

---

## 4. An toàn & Xử lý lỗi (Security & Error Handling)
- **Bảo mật cấu hình**:
  - Không hardcode chuỗi kết nối (Connection String), tài khoản, mật khẩu vào code logic. Toàn bộ chuỗi kết nối phải được cấu hình trong `appsettings.json` (`ConnectionStrings:DefaultConnection`).
- **Xác thực dữ liệu (Validation)**:
  - Kiểm tra tính hợp lệ dữ liệu cả hai đầu: Client-side (Data Annotations, jQuery Unobtrusive) và Server-side (`ModelState.IsValid`).
  - Kiểm tra null/rỗng, định dạng Email, SĐT, giới hạn ngày tháng trước khi gửi xuống database.
- **Xử lý ngoại lệ (Exception Handling)**:
  - Mọi khối `try-catch` phải xử lý lỗi triệt để, ghi log hoặc trả về thông báo lỗi rõ ràng. Tuyệt đối không để khối catch rỗng.
  - Riêng với `SqlException` từ Stored Procedures và Triggers: Bắt mã lỗi hoặc đọc thuộc tính `ex.Message` để trích xuất thông báo lỗi nghiệp vụ (tiếng Việt do script SQL định nghĩa) và hiển thị thân thiện lên giao diện bằng TempData / ModelState.

---

## 5. Quy chuẩn Frontend & Razor Views (UI/UX Standards)
- **Thiết kế thẩm mỹ & Hiện đại**:
  - Giao diện phải chuyên nghiệp, gọn gàng, mang tính ứng dụng thực tế cao (Dashboard, Bảng dữ liệu có tìm kiếm, Thẻ card thông tin, Modal xác nhận).
  - Sử dụng bảng màu hài hòa, đồng bộ (chủ đề giáo dục đại học, xanh navy UTC2 hoặc tone hiện đại), typography rõ ràng.
  - Sử dụng badge màu sắc cho trạng thái (`Đang hoạt động`: badge xanh lá, `Đã duyệt`: xanh dương, `Chờ duyệt`: vàng cam, `Từ chối`/`Đã giải thể`: đỏ).
- **Quy tắc Tách biệt Script và Style (Tập trung hóa Client Assets)**:
  - Mọi mã kịch bản JavaScript liên quan đến tương tác trên trang (toggle sidebar, auto-close alert, modal helpers, bộ lọc, v.v.) BẮT BUỘC phải được viết và quản lý tập trung trong file `wwwroot/js/site.js` để tái sử dụng cho toàn bộ website.
  - TUYỆT ĐỐI KHÔNG viết mã CSS nội dòng (`<style>`) hoặc kịch bản JavaScript nội dòng (`<script>`) trực tiếp bên trong các file Razor Views (`.cshtml`).
  - Toàn bộ định kiểu giao diện đặt trong `wwwroot/css/site.css`, toàn bộ hành vi script đặt trong `wwwroot/js/site.js`. Chỉ các thư viện validation đặc thù của ASP.NET mới được gọi qua `@await RenderSectionAsync("Scripts", required: false)`.

---

## 6. Cách trình bày phản hồi của AI (Assistant Communication)
- **Định dạng file rõ ràng**: Luôn ghi rõ đường dẫn file đầy đủ dạng link markdown (`[filename](file:///path/to/file)`) trước mỗi khối code.
- **Giải thích súc tích**: Giải thích ngắn gọn cách hoạt động, tư duy nghiệp vụ và lý do chọn giải pháp trước khi đưa mã nguồn để người dùng hiểu sâu bản chất.
- **Chỉ rõ các bước tiếp theo**: Sau mỗi lần hoàn thành nhiệm vụ, tóm tắt các việc đã làm và gợi ý bước hành động tiếp theo trong Roadmap.

---

## 7. Quy tắc Tài liệu & Workflow liên tục
- **docs/changelog.md**: Cập nhật mỗi khi thêm tính năng mới, sửa lỗi hoặc điều chỉnh kiến trúc.
- **docs/roadmap.md**: Cập nhật trạng thái các đầu việc (Pending, In Progress, Completed), đối chiếu với tiến độ bài tập lớn.
- **docs/troubleshooting.md**: Ghi nhận ngay lập tức mọi lỗi gặp phải trong quá trình cài đặt, chạy migration, kết nối DB, build project, gọi Stored Procedure kèm nguyên nhân và cách khắc phục để tránh lặp lại.