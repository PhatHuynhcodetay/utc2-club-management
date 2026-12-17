---
name: diagram-design
description: Thiết kế và chuẩn hóa sơ đồ nghiệp vụ (Cơ cấu tổ chức, BFD, DFD các mức, ERD) định dạng XML chuẩn diagrams.net (.drawio) theo ký pháp Yourdon–DeMarco đen trắng (chuẩn học phần PTTKYC – GV. Phạm Thị Miên).
---

# Quy chuẩn thiết kế sơ đồ Yourdon–DeMarco (PTTKYC)

1. **Màu sắc & Font**:
   - 100% đen trắng: `fillColor=#ffffff;strokeColor=#000000;fontColor=#000000;shadow=0;strokeWidth=1.5;`
   - Font chữ: `fontFamily=Helvetica;` (hoặc `Arial`), cỡ chữ `12px–13px`.
2. **Sơ đồ Cơ cấu tổ chức (`Hình 1.1`) & BFD (`Hình 3.1`)**:
   - Mọi khối chức năng / đơn vị dùng **hình chữ nhật góc vuông** (`rounded=0;whiteSpace=wrap;html=1;`).
   - Riêng BFD (`Hình 3.1`):
     + Khối `0.` đặt giữa trên cùng.
     + Các khối mức 1 (`1.`, `2.`...) xếp hàng ngang.
     + Các khối mức 2 (`1.1`, `1.2`...) xếp dọc thẳng cột bên dưới khối mức 1 tương ứng với đường cây vuông góc có mũi tên đen trỏ vào **cạnh trái** từng khối mức 2.
     + Tên chức năng theo mẫu `Động từ + bổ ngữ`.
3. **Sơ đồ DFD (`Hình 3.2` Ngữ cảnh, `Hình 3.3` Mức đỉnh, `Hình 3.4`–`Hình 3.10` Mức dưới đỉnh)**:
   - **Tiến trình (Process)**: Bắt buộc dùng **hình tròn đều** (`ellipse;whiteSpace=wrap;html=1;aspect=fixed;`), đặt `width = height` (khoảng `110x110` hoặc `120x120`). Đánh số `0.` (Ngữ cảnh), `1.0`..`7.0` (Mức đỉnh), `1.1`, `1.2`... (Mức dưới đỉnh). Tên = `Động từ + bổ ngữ`.
   - **Tác nhân ngoài (External Entity)**: **Hình chữ nhật góc vuông** (`rounded=0;whiteSpace=wrap;html=1;`), tên = `Danh từ`. Được phép vẽ lặp tác nhân ở 2 phía để tránh cắt dây.
   - **Kho dữ liệu (Data Store)**: Bắt buộc dùng **hình chữ nhật hở 2 đầu trái và phải (chỉ có 2 nét ngang song song trên và dưới)**:
     `shape=partialRectangle;whiteSpace=wrap;html=1;top=1;bottom=1;left=0;right=0;fillColor=#ffffff;strokeColor=#000000;fontColor=#000000;strokeWidth=1.5;shadow=0;`
     Nhãn ghi dạng `D1: Tên kho`.
   - **Luồng dữ liệu (Data Flow)**: Đường gấp khúc vuông góc (`edgeStyle=orthogonalEdgeStyle;rounded=0;strokeColor=#000000;fontColor=#000000;labelBackgroundColor=#ffffff;whiteSpace=nowrap;`). Tên luồng nối với Tác nhân phải là `Danh từ + tính từ` (không dùng động từ).
   - **4 Quy tắc định tuyến hình học XML cho DFD Mức đỉnh & Mức dưới đỉnh (cấm cắt xuyên khối & đè chữ)**:
     1. **Chia vùng hành lang tọa độ X tách biệt**:
        - DFD Mức 1 (dưới đỉnh): Cột Tác nhân ngoài bên trái tại `x = 40, width = 170` (`40..210`); Hành lang dây trái `x = 240..500`; Cột Tiến trình hình tròn tại `x = 530, width = 120, height = 120` (`530..650`, cách dọc tối thiểu `70px`); Hành lang dây phải `x = 680..930`; Cột Kho dữ liệu hở 2 đầu tại `x = 960, width = 210, height = 44`.
        - DFD Mức 0 (đỉnh, nhiều luồng): Mở rộng chiều cao canvas `height >= 1350`, hành lang trái `x = 240..620`, Tiến trình tại `x = 650`, hành lang phải `x = 800..1080`, Kho dữ liệu tại `x = 1110`.
     2. **Chống dây cắt xuyên Tiến trình hình tròn**:
        - Chỉ các tiến trình liền kề trên–dưới mới nối thẳng đứng (`exitX=0.5;exitY=1` -> `entryX=0.5;entryY=0`).
        - Tiến trình không liền kề phải vòng qua hành lang trái (`x = 490`) hoặc phải (`x = 680`) bằng `<Array as="points">` với `exitX=0`/`exitX=1`.
        - Mọi dây bên trái neo vào `entryX=0`/`exitX=0` (`Y` trong `0.25..0.75`); bên phải neo vào `entryX=1`/`exitX=1` (`Y` trong `0.25..0.75`).
     3. **Giãn làn & tách nhãn (`edgeLabel`)**: Mỗi luồng dữ liệu có làn ngang cách nhau tối thiểu `26px` (`35px` cho các nhánh cần tách rõ như `Hình 3.5`, `Hình 3.10`), dùng `labelBackgroundColor=#ffffff;whiteSpace=nowrap;` (hoặc `<br>` gọn 2–3 dòng) và tọa độ nhãn tách biệt không chồng lên nhãn khác hoặc dây ngang khác.
     4. **Kiểm chứng hình học tự động**: Dùng script kiểm tra mọi đoạn thẳng `(x1, y1) -> (x2, y2)` không cắt qua lõi `(x+3, y+3, width-6, height-6)` của bất kỳ khối nào và không có 2 nhãn chữ trùng/đè tọa độ.
4. **Sơ đồ ERD (`Hình 4.1`)**:
   - Toàn bộ thực thể nền trắng viền đen (`fillColor=#ffffff;strokeColor=#000000;fontColor=#000000;`), giữ nguyên ký pháp Crow's Foot (`ERone`, `ERmany`, `ERzeroToOne`, `ERzeroToMany`).
