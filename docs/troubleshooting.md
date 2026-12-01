  # SỔ TAY SỬA LỖI & PHÒNG NGỪA (TROUBLESHOOTING & BUG LOG)

  > Tài liệu ghi nhận các vấn đề kỹ thuật, lỗi thường gặp trong quá trình phát triển ứng dụng **ASP.NET Core MVC (.NET 10) + Microsoft SQL Server**, nguyên nhân gốc rễ và giải pháp khắc phục triệt để nhằm tránh lặp lại lỗi.

  ---

  ## 1. Lỗi Kết nối Cơ sở Dữ liệu SQL Server

  ### Vấn đề 1.1: `SqlException: A connection was successfully established with the server, but then an error occurred during the login process. (provider: SSL Provider, error: 0 - The certificate chain was issued by an authority that is not trusted.)`
  - **Nguyên nhân**: SQL Server sử dụng chứng chỉ mã hóa tự ký (self-signed certificate). Trình điều khiển `Microsoft.Data.SqlClient` trên .NET mới mặc định bật kiểm tra chứng chỉ nghiêm ngặt (`Encrypt=True`).
  - **Giải pháp**: Bổ sung `TrustServerCertificate=True;` vào chuỗi kết nối trong [appsettings.json](file:///c:/IT/IT%20n%C4%83m%203/HK1/He%20Quan%20Tri%20CSDL%20SQLServee/BTL_SQL_LTWEB/BTL_SQL_LTWEB/appsettings.json):
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=YOUR_SERVER;Database=QuanLyCLB_UTC2;Trusted_Connection=True;TrustServerCertificate=True;"
    }
    ```
    *Lưu ý: Nếu máy tính dùng phiên bản SQL Server Express có tên instance, thay `localhost` bằng `.\\SQLEXPRESS` hoặc `localhost\\SQLEXPRESS`.*

  ---

  ## 2. Bẫy lỗi và Hiển thị Ngoại lệ từ SQL Triggers & Stored Procedures

  ### Vấn đề 2.1: Khi vi phạm Trigger (như `TRG_KiemTraNgayDiemDanh`, `TRG_KiemTraDieuKienBoNhiem`), ứng dụng ASP.NET bị sập trang (HTTP 500 Unhandled Exception)
  - **Nguyên nhân**: Khi câu lệnh INSERT/UPDATE vi phạm điều kiện trong Trigger hoặc Stored Procedure, lệnh `RAISERROR(..., 16, 1)` và `ROLLBACK TRANSACTION` được kích hoạt, dẫn đến ném ra `SqlException` trong C#. Nếu không bọc `try-catch`, website sẽ báo lỗi nội bộ máy chủ.
  - **Giải pháp**: Bọc khối thực thi C# bằng `try-catch (SqlException ex)` và bóc tách thông báo lỗi tiếng Việt thân thiện để đưa vào `ModelState` hoặc `TempData["ErrorMessage"]`:
    ```csharp
    try
    {
        // Gọi Stored Procedure hoặc thực thi INSERT/UPDATE
        await _clubService.AddMemberAsync(model);
        TempData["SuccessMessage"] = "Tiếp nhận sinh viên vào CLB thành công!";
        return RedirectToAction(nameof(Index));
    }
    catch (SqlException ex)
    {
        // Kiểm tra nếu lỗi bắt nguồn từ RAISERROR trong Trigger hoặc Stored Procedure
        string errorMessage = ex.Message;
        
        // Lọc bỏ các dòng thông tin kỹ thuật của SQL Server nếu có
        if (errorMessage.Contains("LỖI:") || errorMessage.Contains("Lỗi:"))
        {
            ModelState.AddModelError(string.Empty, errorMessage);
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi trong quá trình xử lý cơ sở dữ liệu: " + ex.Message);
        }
        
        return View(model);
    }
    ```

  ### Vấn đề 2.2: Lỗi `LỖI: Chỉ có thể bổ nhiệm chức vụ cho sinh viên đang hoạt động trong CLB!` khi gọi `sp_CapNhatRoiCLB` (Cho thành viên rời CLB)
  - **Triệu chứng**: Khi bấm nút "Cho rời CLB" (/ClubMember/Leave), hệ thống ném ra ngoại lệ SQL: *"LỖI: Chỉ có thể bổ nhiệm chức vụ cho sinh viên đang hoạt động trong CLB!"* và rollback khiến thao tác rời CLB thất bại.
  - **Nguyên nhân**:
    1. Trong Stored Procedure `sp_CapNhatRoiCLB`, câu lệnh cập nhật bảng `THAM_GIA` thành `TrangThaiHoatDong = N'Đã nghỉ'` được thực thi TRƯỚC câu lệnh chốt chức vụ trong `LICH_SU_CHUC_VU`.
    2. Câu lệnh cập nhật `LICH_SU_CHUC_VU` kế tiếp kích hoạt Trigger `TRG_KiemTraDieuKienBoNhiem` (do trigger bắt cả sự kiện `FOR INSERT, UPDATE`).
    3. Tại thời điểm Trigger chạy, trạng thái trong bảng `THAM_GIA` đã chuyển thành `'Đã nghỉ'`. Trigger kiểm tra thấy sinh viên không còn ở trạng thái `'Đang tham gia'` nên ngộ nhận là hành vi bổ nhiệm trái phép và kích hoạt `RAISERROR`, `ROLLBACK TRANSACTION`.
    4. Mặt khác, Trigger `TRG_KiemTraDieuKienBoNhiem` nhằm mục đích kiểm tra **điều kiện bổ nhiệm chức vụ** (`NgayKetThuc IS NULL`), nhưng lại không loại trừ thao tác chốt ngày kết thúc / miễn nhiệm chức vụ (`NgayKetThuc IS NOT NULL`).
  - **Giải pháp xử lý triệt để**:
    1. **Cập nhật Trigger `TRG_KiemTraDieuKienBoNhiem`**: Bổ sung điều kiện `WHERE i.NgayKetThuc IS NULL` để Trigger chỉ thẩm định khi bổ nhiệm chức vụ mới hoặc khi chức vụ đang đương nhiệm. Khi chốt ngày kết thúc chức vụ, Trigger sẽ bỏ qua kiểm tra.
    2. **Cập nhật Stored Procedure `sp_CapNhatRoiCLB`**: Đảo thứ tự câu lệnh trong Transaction — cập nhật chốt `NgayKetThuc` của `LICH_SU_CHUC_VU` trước, sau đó mới cập nhật `THAM_GIA` sang trạng thái `'Đã nghỉ'`.

  - **Mã Script SQL đã cập nhật trong SSMS**:
    ```sql
    USE QuanLyCLB_UTC2;
    GO

    -- 1. Cập nhật lại Trigger kiểm tra bổ nhiệm
    CREATE OR ALTER TRIGGER TRG_KiemTraDieuKienBoNhiem
    ON LICH_SU_CHUC_VU
    FOR INSERT, UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;

        -- Chỉ kiểm tra điều kiện bổ nhiệm đối với các chức vụ mới hoặc đang đảm nhiệm (NgayKetThuc IS NULL)
        -- Bỏ qua khi chốt ngày kết thúc chức vụ / rời CLB (NgayKetThuc IS NOT NULL)
        IF EXISTS (
            SELECT 1
            FROM inserted i
            WHERE i.NgayKetThuc IS NULL
              AND NOT EXISTS (
                SELECT 1 
                FROM THAM_GIA tg 
                WHERE tg.MaSV = i.MaSV 
                  AND tg.MaCLB = i.MaCLB 
                  AND tg.TrangThaiHoatDong = N'Đang tham gia'
            )
        )
        BEGIN
            RAISERROR (N'LỖI: Chỉ có thể bổ nhiệm chức vụ cho sinh viên đang hoạt động trong CLB!', 16, 1);
            ROLLBACK TRANSACTION;
        END
    END;
    GO

    -- 2. Cập nhật lại Stored Procedure cho rời CLB
    CREATE OR ALTER PROCEDURE sp_CapNhatRoiCLB
        @MaSV VARCHAR(15),
        @MaCLB VARCHAR(15),
        @NgayRoiDi DATE = NULL
    AS
    BEGIN
        SET NOCOUNT ON;

        IF @NgayRoiDi IS NULL
            SET @NgayRoiDi = CAST(GETDATE() AS DATE);

        IF NOT EXISTS (SELECT 1 FROM THAM_GIA WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang tham gia')
        BEGIN
            RAISERROR(N'Lỗi: Sinh viên %s hiện không tham gia CLB %s!', 16, 1, @MaSV, @MaCLB);
            RETURN;
        END;

        BEGIN TRY
            BEGIN TRANSACTION;

            -- Bước 1: Kết thúc chức vụ hiện tại trong CLB nếu có TRƯỚC
            UPDATE LICH_SU_CHUC_VU
            SET NgayKetThuc = @NgayRoiDi
            WHERE MaSV = @MaSV 
              AND MaCLB = @MaCLB 
              AND NgayKetThuc IS NULL;

            -- Bước 2: Cập nhật bảng THAM_GIA sang trạng thái 'Đã nghỉ' SAU
            UPDATE THAM_GIA
            SET TrangThaiHoatDong = N'Đã nghỉ',
                NgayRoiDi = @NgayRoiDi
            WHERE MaSV = @MaSV 
              AND MaCLB = @MaCLB 
              AND TrangThaiHoatDong = N'Đang tham gia';

            COMMIT TRANSACTION;
            PRINT N'Đã cập nhật trạng thái rời CLB cho sinh viên ' + @MaSV + N' thành công!';
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            DECLARE @ErrMsg2 NVARCHAR(4000) = ERROR_MESSAGE();
            RAISERROR(@ErrMsg2, 16, 1);
        END CATCH;
    END;
    GO
    ```

  ### Vấn đề 2.3: Lỗi `SqlException: Incorrect syntax near the keyword 'LEFT'` khi truy vấn bảng Điểm danh
  - **Triệu chứng**: Khi truy cập trang `/Attendance` hoặc chuyển sự kiện/ngày điểm danh, giao diện báo lỗi màu đỏ: *"Không thể tải dữ liệu điểm danh: Incorrect syntax near the keyword 'LEFT'"*.
  - **Nguyên nhân**: Trong câu lệnh truy vấn SQL lấy danh sách sinh viên kết hợp trạng thái điểm danh theo ngày, mệnh đề lọc `WHERE sv.MaSV IN (...)` bị đặt trước mệnh đề `LEFT JOIN DIEM_DANH dd ON ...`. Cú pháp SQL Server chuẩn bắt buộc toàn bộ các mệnh đề `JOIN` / `LEFT JOIN` phải hoàn tất trước mệnh đề lọc `WHERE`.
  - **Giải pháp xử lý triệt để**:
    1. Tái cấu trúc truy vấn sử dụng Common Table Expression (`WITH DanhSachSV AS (...)`) để gom nhóm sinh viên thuộc các CLB chủ trì/phối hợp và sinh viên đã từng ghi nhận điểm danh trước đó.
    2. Thực hiện `JOIN` với `SINH_VIEN` và `LEFT JOIN` với bảng `DIEM_DANH` theo `MaHD` và `NgayDiemDanh` theo đúng thứ tự cú pháp chuẩn:
      ```sql
      WITH DanhSachSV AS (
          SELECT DISTINCT tg.MaSV 
          FROM THAM_GIA tg 
          JOIN TO_CHUC tc ON tg.MaCLB = tc.MaCLB 
          WHERE tc.MaHD = @MaHD AND tg.TrangThaiHoatDong = N'Đang tham gia'
          UNION
          SELECT dd2.MaSV 
          FROM DIEM_DANH dd2 
          WHERE dd2.MaHD = @MaHD
      )
      SELECT 
          sv.MaSV, sv.HoTenSV, sv.MaLop, sv.Phai,
          ISNULL(dd.TrangThaiDiemDanh, N'Có mặt') AS TrangThaiDiemDanh,
          ISNULL(dd.VaiTroSuKien, N'Thành viên tham gia') AS VaiTroSuKien
      FROM DanhSachSV dssv
      JOIN SINH_VIEN sv ON dssv.MaSV = sv.MaSV
      LEFT JOIN DIEM_DANH dd ON dd.MaSV = sv.MaSV AND dd.MaHD = @MaHD AND dd.NgayDiemDanh = @NgayDiemDanh
      ORDER BY sv.HoTenSV;
      ```
    3. Cập nhật `AttendanceViewModel` bổ sung `EventDates` và nâng cấp giao diện `Index.cshtml` dạng Tab Pills trực quan, liên kết thẻ `<select asp-for="MaHoatDong">` để giữ nguyên trạng thái sự kiện đang chọn.

  ### Vấn đề 2.4: Giao diện chọn ngày điểm danh bị phình to, tràn màn hình khi sự kiện kéo dài nhiều ngày
  - **Triệu chứng**: Đối với các sự kiện diễn ra liên tục nhiều ngày (từ 5 đến 30 ngày), cụm nút Tab ngày (`btn-group` hoặc `nav-pills`) bị tràn màn hình, phình to chiếm diện tích lớn, gây khó khăn khi thao tác trên thiết bị di động và làm mất bố cục chuẩn.
  - **Nguyên nhân**: Dùng vòng lặp `@foreach (var date in Model.EventDates)` để render hàng loạt button trên một dòng mà không có giới hạn hoặc co giãn linh hoạt.
  - **Giải pháp**:
    - Thay thế hoàn toàn cụm Tab bằng **Input Group tích hợp Dropdown thông minh** kết hợp bộ nút điều hướng nhanh `[◀ Ngày trước]` và `[Ngày sau ▶]`:
      + Thẻ `<select asp-for="NgayDiemDanh" asp-items="Model.DanhSachNgayDiemDanh" onchange="this.form.submit()">` cho phép chọn ngày xổ xuống nhanh chóng và tự động nạp lại danh sách sinh viên.
      + Nhãn từng option hiển thị rõ ràng: `Ngày {i} ({dd/MM/yyyy}) - {✓ Đã điểm danh / ✕ Chưa có dữ liệu}`.
      + Nút `[◀ Ngày trước]` và `[Ngày sau ▶]` tự động vô hiệu hóa (`disabled`) khi đang ở ngày đầu tiên hoặc ngày cuối cùng của chuỗi sự kiện.
    - Bố cục nằm gọn trên cùng 1 hàng ngang với Dropdown chọn Sự kiện, chiều cao cố định và tương thích hoàn hảo trên mọi kích thước màn hình.

  ### Vấn đề 2.5: Lỗi số liệu ảo và tự ý gán trạng thái "Có mặt" cho các ngày chưa điểm danh (Data Leak & Fake Stats)
  - **Triệu chứng**: Khi người dùng chuyển sang xem một ngày chưa từng được điểm danh trong CSDL, giao diện vẫn tự động tích xanh nút "Có mặt" cho tất cả sinh viên; các thẻ thống kê trên đầu hiển thị đầy đủ số lượng "Có mặt", gây ngộ nhận rằng ngày này đã được chốt dữ liệu.
  - **Nguyên nhân**:
    1. Trong câu lệnh SQL truy vấn sinh viên tham gia, câu truy vấn sử dụng hàm `ISNULL(dd.TrangThaiDiemDanh, N'Có mặt') AS TrangThaiDiemDanh`. Khi `LEFT JOIN DIEM_DANH` không tìm thấy bản ghi (trả về `NULL`), hàm `ISNULL` tự ý ép thành giá trị `'Có mặt'`.
    2. Không có cờ kiểm tra xem ngày đó đã thực sự phát sinh bản ghi điểm danh nào trong CSDL hay chưa, dẫn đến các hàm đếm LINQ đếm luôn giá trị ảo này.
  - **Giải pháp xử lý triệt để**:
    1. **Trong SQL Server**: Loại bỏ hoàn toàn `ISNULL`, lấy giá trị nguyên bản `dd.TrangThaiDiemDanh AS TrangThaiDiemDanh`. Khi bản ghi chưa tồn tại (`NULL`), C# gán `TrangThaiDiemDanh = string.Empty`.
    2. **Trong Controller**: Kiểm tra số lượng bản ghi thực tế qua câu lệnh `SELECT COUNT(*) FROM DIEM_DANH WHERE MaHD = @MaHD AND NgayDiemDanh = @NgayDiemDanh` để thiết lập cờ `bool DaDiemDanh = (countAttendance > 0)`.
    3. **Trên giao diện (Index.cshtml)**:
      - Khi `DaDiemDanh == false`: Cả 3 nút radio (Có mặt / Có phép / Vắng mặt) đều ở trạng thái viền rỗng (`btn-outline-*`), không nút nào mang class active hay có màu nền đậm.
      - Hiển thị badge nhỏ màu xám `[Chưa ghi nhận]` tại cột trạng thái của từng sinh viên.
      - Thẻ thống kê hiển thị số 0 rõ ràng: Có mặt = 0, Vắng mặt = 0, Có phép = 0; badge tiến độ hiển thị `✕ Chưa có dữ liệu (0/Tổng SV)`.
      - Khi người dùng bấm nút tiện ích *"✓ Tất cả có mặt"*, JavaScript mới kích hoạt sáng xanh toàn bộ danh sách để sẵn sàng bấm Lưu.

  ### Vấn đề 2.6: Thiếu thống kê trạng thái "Có phép" và sai lệch bộ đếm tiến độ điểm danh
  - **Triệu chứng**: Thanh thống kê ban đầu chỉ có 3 thẻ (Tổng SV, Có mặt, Vắng mặt) mà bỏ sót trạng thái "Có phép" (vắng có lý do chính đáng). Điều này dẫn đến sự mất cân đối: tổng `CoMat + VangMat` không bằng tổng số người đã điểm danh.
  - **Nguyên nhân**: ViewModel chỉ có `SoCoMat` và `SoVangMat`, logic chưa tách bạch giữa vắng không phép và vắng có phép, đồng thời thiếu bộ đếm số sinh viên đã được ghi nhận điểm danh thực tế (`DaDiemDanhCount`).
  - **Giải pháp**:
    1. Bổ sung các thuộc tính `CoPhep` và `DaDiemDanhCount` vào `AttendanceViewModel`.
    2. Trong Controller, tính toán chính xác khi `DaDiemDanh == true`:
      - `CoMat = DanhSachSinhVien.Count(x => x.TrangThaiDiemDanh == "Có mặt");`
      - `CoPhep = DanhSachSinhVien.Count(x => x.TrangThaiDiemDanh == "Có phép");`
      - `VangMat = DanhSachSinhVien.Count(x => x.TrangThaiDiemDanh == "Vắng mặt" || x.TrangThaiDiemDanh == "Vắng");`
      - `DaDiemDanhCount = DanhSachSinhVien.Count(x => !string.IsNullOrEmpty(x.TrangThaiDiemDanh));`
      - Đảm bảo đẳng thức toàn vẹn: `CoMat + CoPhep + VangMat == DaDiemDanhCount`.
    3. Cập nhật thẻ tóm tắt trên View thành 4 cột cân đối:
      - Cột 1: **Tổng SV** (nền sáng trung tính)
      - Cột 2: **Có mặt** (xanh lá `bg-success-subtle text-success`)
      - Cột 3: **Có phép** (vàng nhạt `bg-warning-subtle text-warning-emphasis`)
      - Cột 4: **Vắng mặt** (đỏ nhạt `bg-danger-subtle text-danger`)
    4. Hiển thị badge tiến độ 3 trạng thái trực quan:
      - `✓ Đã điểm danh đủ (x/x SV)`: Màu xanh lá khi `DaDiemDanhCount == TongSinhVien` và `TongSinhVien > 0`.
      - `Đang điểm danh dở dang (x/y SV)`: Màu vàng khi `0 < DaDiemDanhCount < TongSinhVien`.
      - `✕ Chưa có dữ liệu (0/y SV)`: Màu xám khi `DaDiemDanhCount == 0`.

  ### Vấn đề 2.7: Lỗi biên dịch `error CS0411: The type arguments for method 'IDbHelper.ExecuteScalarAsync<T>' cannot be inferred from the usage`
  - **Triệu chứng**: Khi gọi phương thức `_dbHelper.ExecuteScalarAsync(countAttendanceQuery, countParams)` để đếm bản ghi điểm danh, trình biên dịch báo lỗi `CS0411` và từ chối build.
  - **Nguyên nhân**: Phương thức `ExecuteScalarAsync<T>` trong interface `IDbHelper` được thiết kế dưới dạng Generic Method, yêu cầu lập trình viên phải truyền kiểu dữ liệu trả về mong muốn, trình biên dịch C# không thể tự suy diễn từ ngữ cảnh gán biến `var countObj`.
  - **Giải pháp**: Chỉ định tường minh kiểu dữ liệu generic `<int>` khi gọi hàm:
    ```csharp
    int countAttendance = await _dbHelper.ExecuteScalarAsync<int>(countAttendanceQuery, countParams);
    viewModel.DaDiemDanh = countAttendance > 0;
    ```

  ### Vấn đề 2.8: Danh sách sự kiện sắp diễn ra trên Dashboard bị rỗng do điều kiện lọc trạng thái không khớp với CSDL
  - **Triệu chứng**: Trang Kế hoạch hoạt động (`/Activity`) có hiển thị các sự kiện (HD02, HD04) với badge 'Sắp diễn ra', nhưng trên Dashboard (`/Home/Index`) mục 'Sự kiện sắp diễn ra' lại báo 'Chưa có sự kiện nào sắp tới được ghi nhận'. Đồng thời 2 biểu đồ Chart.js bị trắng tinh.
  - **Nguyên nhân**:
    1. Trong CSDL, giá trị cột `TrangThai` của bảng `HOAT_DONG` được lưu trực tiếp là `N'Sắp diễn ra'` (chứ không phải `N'Đã duyệt'`).
    2. Câu lệnh truy vấn SQL ban đầu của Dashboard chỉ lọc cứng `WHERE TrangThai = N'Đã duyệt'`, khiến toàn bộ các bản ghi mang trạng thái `N'Sắp diễn ra'` bị bỏ sót.
    3. Lỗi xung đột dấu ngoặc kép HTML khi truyền JSON qua `@Html.Raw(...)` vào thuộc tính thẻ `<canvas data-labels="..." >` khiến Chart.js không thể vẽ biểu đồ do lỗi cú pháp JSON.
  - **Giải pháp**:
    1. Chuẩn hóa điều kiện truy vấn SQL: `WHERE TrangThai IN (N'Sắp diễn ra', N'Đã duyệt', N'Đang diễn ra')`. Tuyệt đối không lấy sự kiện `Chờ duyệt` (chưa được ban tổ chức phê duyệt) hoặc `Đã hoàn thành`, `Từ chối`, `Đã hủy`.
    2. Bỏ `@Html.Raw(...)` trong thuộc tính thẻ HTML để Razor encode an toàn thành `&quot;`, đồng thời bổ sung hàm `safeJsonParse` trong `site.js` để parse dữ liệu biểu đồ ổn định 100%.

### Vấn đề 2.9: Xử lý ngoại lệ validation lý do rời CLB từ Stored Procedure `sp_CapNhatRoiCLB` và đồng bộ `v_DanhSachThanhVienChiTiet`
- **Triệu chứng**:
  1. Khi gửi yêu cầu cho thành viên rời CLB với `LyDoRoi` rỗng, chỉ chứa khoảng trắng hoặc `HinhThucRoi` không hợp lệ, Stored Procedure `sp_CapNhatRoiCLB` ném `RAISERROR(N'LỖI: Bắt buộc phải cung cấp lý do cho thành viên rời CLB!', 16, 1)`.
  2. Nếu chỉ chạy `ALTER TABLE THAM_GIA` mà quên chạy `CREATE OR ALTER VIEW v_DanhSachThanhVienChiTiet`, màn hình `/ClubMember` sẽ phát sinh `SqlException: Invalid column name 'HinhThucRoi'`.
- **Giải pháp**:
  1. **Kiểm tra 2 lớp (UI/ViewModel + SQL Server)**: Sử dụng `LeaveClubMemberViewModel` với Data Annotations (`[Required]`, `[MaxLength(500)]`) kết hợp kiểm tra `LTRIM(RTRIM(@LyDoRoi)) = N''` ở đầu `sp_CapNhatRoiCLB` (trước khi mở `BEGIN TRANSACTION`), và bọc `try-catch (SqlException ex)` trong `ClubMemberController.Leave` để hiển thị lỗi qua `TempData["ErrorMessage"]`.
  2. **Giữ nguyên thứ tự Transaction an toàn**: Trong `sp_CapNhatRoiCLB`, luôn cập nhật chốt `NgayKetThuc` ở `LICH_SU_CHUC_VU` trước rồi mới cập nhật `THAM_GIA` sang `'Đã nghỉ'` kèm 3 cột lý do để không kích hoạt nhầm Trigger `TRG_KiemTraDieuKienBoNhiem`.
  3. **Đồng bộ View**: Chạy đồng thời `ALTER TABLE THAM_GIA`, `CREATE OR ALTER VIEW v_DanhSachThanhVienChiTiet` và `CREATE OR ALTER PROCEDURE sp_CapNhatRoiCLB` trên SQL Server.

  ---

  ## 3. Kiểu Dữ liệu Ngày Giờ (DATE / TIME) giữa C# và SQL Server

  ### Vấn đề 3.1: Định dạng ngày tháng bị đảo lộn (Ngày/Tháng thành Tháng/Ngày) hoặc lỗi `SqlTypeException: SqlDateTime overflow`
  - **Nguyên nhân**: SQL Server lưu `DATE` (`yyyy-MM-dd`), trong khi giao diện người dùng thường hiển thị dạng `dd/MM/yyyy`, hoặc khi bind từ thẻ `<input type="date">` sang C# `DateTime` bị ảnh hưởng bởi Culture (vi-VN vs en-US).
  - **Giải pháp**:
    - Trong ViewModel, định dạng rõ ràng thuộc tính ngày:
      ```csharp
      [DataType(DataType.Date)]
      [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
      public DateTime? NgayGiaNhap { get; set; }
      ```
    - Khi truyền tham số `SqlParameter`, luôn chỉ định rõ kiểu dữ liệu:
      ```csharp
      cmd.Parameters.Add("@NgayGiaNhap", SqlDbType.Date).Value = (object?)model.NgayGiaNhap ?? DBNull.Value;
      ```

  ### Vấn đề 3.2: Cột `ThoiGianBatDau`, `ThoiGianKetThuc` trong bảng `LICH_SINH_HOAT` có kiểu `TIME`
  - **Nguyên nhân**: Trong C#, kiểu `TIME` của SQL Server ánh xạ tốt nhất với `TimeSpan`. Nếu dùng `DateTime` sẽ sinh lỗi ép kiểu.
  - **Giải pháp**: Khai báo thuộc tính trong Model là `TimeSpan` (hoặc `TimeOnly` trên .NET 10). Khi binding từ input `<input type="time">`, trình duyệt gửi chuỗi `"HH:mm"`, C# tự parse được sang `TimeSpan`.

  ### Vấn đề 3.3: Lỗi font tiếng Việt có dấu biến thành dấu hỏi `?` (ví dụ `Hi?n t?i`) khi nối chuỗi trong SQL Server Function và hiển thị trên Web
  - **Triệu chứng**: Trên trang Hồ sơ Chi tiết Sinh viên (`/Student/Details/{id}`), tại dòng thời gian hoạt động CLB hiển thị chuỗi thời gian dạng `20/09/2024 -> Hi?n t?i` thay vì `20/09/2024 -> Hiện tại`.
  - **Nguyên nhân gốc rễ**:
    1. Trong T-SQL Function `fn_LichSuSinhVienToanDien`, chuỗi thời gian được tính bằng biểu thức:
      ```sql
      CONVERT(VARCHAR(10), tg.NgayGiaNhap, 103) + N' -> ' + ISNULL(CONVERT(VARCHAR(10), tg.NgayRoiDi, 103), N'Hiện tại')
      ```
    2. Theo cơ chế của SQL Server, hàm `ISNULL(check_expression, replacement_value)` luôn trả về kiểu dữ liệu của đối số thứ nhất (`check_expression`). Vì `CONVERT(VARCHAR(10), tg.NgayRoiDi, 103)` có kiểu non-Unicode `VARCHAR(10)`, nên khi `tg.NgayRoiDi` là `NULL`, giá trị `replacement_value` (dù được gõ có tiền tố Unicode `N'Hiện tại'`) vẫn bị SQL Server tự động ép kiểu về `VARCHAR(10)`. Với collation mặc định non-Vietnamese, các ký tự Unicode có dấu (`ệ`, `ạ`) không biểu diễn được dưới dạng ASCII 8-bit và bị chuyển thành dấu hỏi `?`, sinh ra chuỗi `Hi?n t?i`.
  - **Giải pháp xử lý triệt để**:
    1. **Trong CSDL SQL Server & Script**:
      - Thay thế toàn bộ các hàm `CONVERT(VARCHAR(10), ...)` thành `CONVERT(NVARCHAR(10), ...)` trong câu `SELECT` của hàm `fn_LichSuSinhVienToanDien` để toàn bộ các vế phép toán và hàm `ISNULL` đều mang kiểu Unicode `NVARCHAR`.
    2. **Trong C# Controller (`StudentController.cs`)**:
      - Khi đọc cột `ThoiGian` từ `DataTable`, bổ sung chuẩn hóa phòng vệ:
        ```csharp
        if (thoiGian.Contains("Hi?n") || thoiGian.Contains("t?i"))
        {
            thoiGian = thoiGian.Replace("Hi?n t?i", "Hiện tại")
                                .Replace("Hi?n", "Hiện")
                                .Replace("t?i", "tại");
        }
        ```
      - Tự động chạy lệnh `CREATE OR ALTER FUNCTION fn_LichSuSinhVienToanDien` với cấu trúc `NVARCHAR` để đồng bộ CSDL nếu môi trường chạy chưa được update script SQL.

  ---

  ## 4. Xử lý Stored Procedure Trả về Nhiều Tập Kết Quả (Multiple Result Sets)

  ### Vấn đề 4.1: Gọi `sp_BaoCaoTongKetCLB` chỉ lấy được tập kết quả đầu tiên, các tập sau bị thiếu
  - **Nguyên nhân**: Stored Procedure `sp_BaoCaoTongKetCLB` thực hiện 4 lệnh `SELECT` liên tiếp:
    1. Thông tin chung CLB
    2. Thống kê số lượng thành viên
    3. Danh sách hoạt động tham gia tổ chức
    4. Quyết định khen thưởng / kỷ luật
  - **Giải pháp**: Sử dụng vòng lặp `reader.NextResultAsync()` của `SqlDataReader`:
    ```csharp
    using (var reader = await cmd.ExecuteReaderAsync())
    {
        // 1. Tập dữ liệu thứ nhất: Thông tin chung
        if (await reader.ReadAsync()) { /* map thông tin CLB */ }

        // 2. Chuyển sang tập dữ liệu thứ hai: Thống kê thành viên
        if (await reader.NextResultAsync() && await reader.ReadAsync()) { /* map thống kê */ }

        // 3. Chuyển sang tập dữ liệu thứ ba: Hoạt động tổ chức
        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync()) { /* map danh sách hoạt động */ }
        }

        // 4. Chuyển sang tập dữ liệu thứ tư: Khen thưởng / Kỷ luật
        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync()) { /* map danh sách khen thưởng */ }
        }
    }
    ```

  ---

  ## 5. Định dạng Số tiền Ngân sách (DECIMAL) và Tiền tệ Việt Nam Đồng (VND)

  ### Vấn đề 5.1: Dấu chấm `.` và dấu phẩy `,` trong ngân sách (`NganSachDuKien`, `NganSachThucTe`) bị hiểu sai khi submit form
  - **Nguyên nhân**: Trong tiếng Việt, dấu `.` là phân cách hàng nghìn, dấu `,` là số thập phân, còn mặc định máy tính tiếng Anh ngược lại.
  - **Giải pháp**:
    - Với ngân sách hoạt động, kiểu CSDL là `DECIMAL(15, 0)` (số nguyên đồng).
    - Sử dụng `<input type="number" step="1000">` hoặc định dạng chuỗi hiển thị qua helper:
      ```csharp
      @string.Format("{0:N0} VNĐ", item.NganSachThucTe)
      ```

  ---

  ## 6. Lỗi Ràng buộc Kiểm tra CHECK Constraint trong Bảng `KHEN_THUONG_KY_LUAT`

  ### Vấn đề 6.1: Lỗi `The INSERT statement conflicted with the CHECK constraint "CK_DoiTuongKhenThuong"`
  - **Nguyên nhân**: Ràng buộc toàn vẹn quy định:
    ```sql
    CONSTRAINT CK_DoiTuongKhenThuong CHECK (
        (MaSV IS NOT NULL AND MaCLB IS NULL) OR 
        (MaSV IS NULL AND MaCLB IS NOT NULL)
    )
    ```
    Nghĩa là một quyết định chỉ được áp dụng cho **duy nhất** một đối tượng: Hoặc là Sinh viên, hoặc là CLB. Nếu để cả 2 cùng có giá trị hoặc cả 2 cùng NULL sẽ kích hoạt lỗi này.
  - **Giải pháp**: Trên form tạo Khen thưởng/Kỷ luật, sử dụng Radio Button chọn đối tượng: `Cá nhân sinh viên` (hiện dropdown chọn SV, set `MaCLB = null`) hoặc `Tập thể CLB` (hiện dropdown chọn CLB, set `MaSV = null`).

  ## 7. Lỗi Nút 3 Gạch (Sidebar Toggle) Không Hoạt Động trên Desktop

  ### Vấn đề 7.1: Bấm nút 3 gạch trên màn hình máy tính (Desktop/Laptop) không có hiện tượng gì
  - **Nguyên nhân**: Ban đầu CSS chỉ định nghĩa hiệu ứng `.show` trượt ra bên trong `@media (max-width: 991.98px)` (chỉ áp dụng cho Mobile/Tablet). Trên màn hình Desktop (`>= 992px`), sự kiện click vẫn thêm class `.show` nhưng CSS desktop không có quy tắc thu gọn (`collapsed`) hay co giãn lề `margin-left` của nội dung chính.
  - **Giải pháp**:
    - Bổ sung CSS cho Desktop:
      ```css
      @media (min-width: 992px) {
        body.sidebar-collapsed .utc-sidebar {
          transform: translateX(-100%);
        }
        body.sidebar-collapsed .utc-main-content {
          margin-left: 0;
        }
      }
      ```
    - Cập nhật JavaScript trong `_Layout.cshtml`: Phân biệt kích thước màn hình `window.innerWidth`. Nếu `< 992px` thì toggle class `show` (overlay mobile); nếu `>= 992px` thì toggle `body.sidebar-collapsed` và lưu trạng thái vào `localStorage` để ghi nhớ cho người dùng.

  ---

  ## 8. Quy trình Chuẩn khi Gặp Lỗi Mới để Cập nhật vào Sổ tay
  Khi phát sinh một lỗi mới trong quá trình code hoặc chạy thử nghiệm:
  1. **Ghi nhận triệu chứng**: Mã lỗi, thông báo lỗi chính xác (StackTrace / Error message).
  2. **Tìm nguyên nhân**: Do logic C#, cấu hình `appsettings.json`, sai lệch kiểu dữ liệu hay do ràng buộc/trigger trong SQL Server.
  3. **Giải pháp đã xử lý**: Đoạn code khắc phục hoặc cấu hình đã sửa đổi.
  4. **Cập nhật ngay vào file này**: Thêm mục mới theo cấu trúc chuẩn ở trên để tiện tra cứu.

  ---

  ## 9. Ma Trận Đối Chiếu Lỗi & Ca Biên Nghiệm Thu Hệ Thống (Acceptance Test Matrix)
  - Chi tiết kết quả kiểm định 20/20 thành phần CSDL (Views, Stored Procedures, Functions, Triggers, Check Constraints) với các ca thành công và ca biên gây lỗi được ghi nhận đầy đủ tại [docs/roadmap.md](file:///c:/IT/IT%20n%C4%83m%203/HK1/He%20Quan%20Tri%20CSDL%20SQLServee/BTL_SQL_LTWEB/docs/roadmap.md).
  - Toàn bộ các ca ngoại lệ `SqlException` từ Trigger (`TRG_KiemTraDieuKienBoNhiem`, `TRG_KiemTraNgayDiemDanh`, `TRG_KiemTraNgayGiaNhapCLB`, `TRG_KiemTraNganSachHoatDong`) và ràng buộc CHECK (`CK_DoiTuongKhenThuong`) đã được xử lý triệt để qua `try-catch`, bóc tách thông báo tiếng Việt và hiển thị phản hồi thân thiện cho người dùng.