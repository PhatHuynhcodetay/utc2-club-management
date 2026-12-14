# ĐỀ XUẤT NÂNG CẤP UI/UX HỆ THỐNG QUẢN LÝ CLB – ĐỘI – NHÓM UTC2

**Phạm vi rà soát:** `_Layout.cshtml`, `Home/Index.cshtml`, `Activity/Index.cshtml`, `ClubMember/Index.cshtml`, `Attendance/Index.cshtml`, `RewardDiscipline/Index.cshtml`, `wwwroot/css/site.css`  
**Chế độ:** Chỉ đọc & Đề xuất thiết kế (không chỉnh sửa mã nguồn)

---

## PHẦN 1: CHẤM ĐIỂM & CHẨN ĐOÁN HIỆN TRẠNG

| Phân hệ | Điểm (/10) | Điểm mạnh hiện tại | Điểm còn "thô" / Cần cải thiện |
|---|---|---|---|
| **Trang chủ / Dashboard** | **7.8 / 10** | Bố cục 4 thẻ KPI rõ ràng, biểu đồ Combo Chart + Drill-down Modal trực quan, màu UTC2 (`#211747`, `#F7B928`, `#0072BC`) đồng bộ | Khoảng cách giữa các card đôi chỗ chưa đều trên màn hình 13–14 inch; một số nhãn phụ còn dài dòng |
| **Kế hoạch Hoạt động (`/Activity`)** | **7.0 / 10** | Đã phân nhóm dropdown Trạng thái bằng `<optgroup>`, đầy đủ bộ lọc ngày/CLB/trạng thái | Bảng danh sách nhiều cột (Mã HĐ, Tên HĐ, Đơn vị, Thời gian, Địa điểm, Kinh phí, Trạng thái, Thao tác) dễ bị chật trên laptop 13–14 inch; cụm nút thao tác (Chi tiết/Sửa/Duyệt/Xóa) dễ rớt dòng |
| **Thành viên & Chức vụ CLB (`/ClubMember`)** | **7.2 / 10** | Phân tách rõ với `Danh mục Sinh viên`, có badge đếm thành viên đang hoạt động / tổng hồ sơ | Thanh lọc nhiều trường xếp ngang dễ bị xuống dòng lẻ loi; bảng thành viên có nhiều cột thông tin phụ (Lớp, Ngày gia nhập, Chức vụ, Xếp loại) gây dày đặc |
| **Điểm danh & Chứng nhận (`/Attendance`)** | **8.0 / 10** | `MyAttendance` gom nhóm 1 sự kiện / 1 dòng + xổ chi tiết mượt mà; mẫu Giấy chứng nhận A4 Landscape trang trọng | Trang `Attendance/Index` (Admin/BCN) có thanh chọn hoạt động/ngày và bảng điểm danh hàng loạt còn hơi dày, nút `Tất cả có mặt` / `Tất cả vắng` chưa phân tách độ ưu tiên thị giác |
| **Khen thưởng – Kỷ luật (`/RewardDiscipline`)** | **8.2 / 10** | Phân tách 3 vai trò (`ADMIN`, `CHU_NHIEM`, `Khách/SV`) rất rõ ràng, có tab và phân trang | Cột `Hình thức` và `Cấp ban hành` có thể gom gọn hơn; khoảng đệm (padding) giữa các khối KPI – Tabs – Filter chưa đồng nhất hoàn toàn |

---

## PHẦN 2: CHUẨN HÓA HỆ THỐNG THỊ GIÁC (`wwwroot/css/site.css`)

1. **Hệ thống màu sắc UTC2**:
   - **Primary (`#211747`)**: Tím than — dùng cho Sidebar, tiêu đề chính `h2`, viền nhấn trang trọng.
   - **Accent (`#F7B928`)**: Vàng nhấn — dùng cho badge vinh danh, nút `In Chứng nhận`, điểm nhấn KPI.
   - **Action (`#0072BC`)**: Xanh dương — dùng cho nút hành động chính (`Lọc`, `Thêm mới`), liên kết tiêu đề.
2. **Hệ thống khoảng cách (Spacing) & Độ cao chuẩn**:
   - Thống nhất `gap: 1rem` (`16px`) giữa các khối: Header → KPI Row → Filter Card → Data Table Card.
   - Chuẩn hóa chiều cao `38px` cho toàn bộ `.form-control`, `.form-select` và `.btn` trong thanh lọc để các phần tử luôn thẳng hàng ngang.
3. **Soft Badge trạng thái**:
   - Sử dụng đồng bộ nền nhạt `*-subtle` kết hợp viền mảnh `border-*-subtle` (`bg-success-subtle text-success`, `bg-warning-subtle text-warning`, `bg-danger-subtle text-danger`) thay vì badge đặc màu gắt.
4. **Chuẩn hóa bảng dữ liệu nhiều cột**:
   - Dùng `text-nowrap` cho cột Mã, Ngày, Trạng thái và Thao tác; đặt `min-width` hợp lý hoặc gom thông tin phụ thành dòng nhỏ (`small text-muted`) ngay dưới tiêu đề chính.

---

## PHẦN 3: TÁI CẤU TRÚC UX CHO TỪNG MÀN HÌNH TRỌNG ĐIỂM

1. **`Activity/Index.cshtml`**:
   - Gom **Địa điểm** thành dòng phụ dưới **Tên hoạt động** (`<div class="small text-muted"><i class="bi bi-geo-alt"></i> @DiaDiem</div>`) để giảm 1 cột trên bảng.
   - Gom cụm nút thao tác (`Chi tiết`, `Sửa`, `Duyệt`) vào `btn-group btn-group-sm` hoặc giữ icon-only kèm `title` tooltip để không bao giờ rớt dòng.
2. **`ClubMember/Index.cshtml`**:
   - Gom **MSSV** và **Lớp** thành 1 cột (Họ tên ở trên, `MSSV • Lớp` ở dòng phụ bên dưới).
   - Đặt thanh lọc trên lưới 12 cột chuẩn (`col-lg-4` từ khóa, `col-lg-3` CLB, `col-lg-3` trạng thái, `col-lg-2` nút Lọc/Đặt lại).
3. **`Attendance/Index.cshtml`**:
   - Nhóm nút thao tác nhanh (`Tất cả có mặt`, `Tất cả vắng`) vào thanh công cụ nổi bật ngay trên đầu bảng danh sách sinh viên, tách biệt với nút `Lưu bảng điểm danh` (`btn-primary`).
4. **`RewardDiscipline/Index.cshtml`**:
   - Giữ nguyên cấu trúc 3 vai trò hiện tại; chuẩn hóa chiều rộng cột `Số QĐ` (`text-nowrap`), `Ngày cấp` (`text-nowrap`) và `Thao tác` (`text-end text-nowrap`).

---

## PHẦN 4: PHÂN LOẠI MỨC ĐỘ ƯU TIÊN

### Nhóm A — Nâng cấp CSS & Bố cục nhẹ (An toàn 100% trước giờ demo)
- Chuẩn hóa chiều cao `38px` cho thanh lọc & nút bấm trong `wwwroot/css/site.css`.
- Gom thông tin phụ (Địa điểm, MSSV/Lớp) thành dòng phụ dưới tiêu đề chính để bảng thoáng hơn trên laptop 13–14 inch.
- Dùng `text-nowrap` + `btn-group-sm` cho cột Thao tác để chống rớt dòng nút bấm.
- Đồng bộ khoảng cách `mb-4` giữa các khối KPI, Filter và Table.

### Nhóm B — Tái cấu trúc tương tác sâu (Dành cho giai đoạn phát triển tiếp theo)
- Thêm tìm kiếm tức thì (live search / debounce) phía client hoặc AJAX partial reload cho bảng nhiều dữ liệu.
- Thêm Drawer/Offcanvas xem nhanh chi tiết hoạt động hoặc hồ sơ thành viên mà không cần chuyển trang.
- Bổ sung chế độ Dark Mode hoặc tùy biến mật độ bảng (Compact / Comfortable).
