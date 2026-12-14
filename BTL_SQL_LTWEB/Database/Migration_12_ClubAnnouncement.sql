SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_NAME = 'THONG_BAO_CLB'
)
BEGIN
    CREATE TABLE THONG_BAO_CLB (
        MaTB INT IDENTITY(1,1) PRIMARY KEY,
        MaCLB VARCHAR(15) NULL,
        LoaiThongBao NVARCHAR(50) NOT NULL,
        TieuDe NVARCHAR(200) NOT NULL,
        TomTat NVARCHAR(500) NULL,
        NoiDungChiTiet NVARCHAR(MAX) NOT NULL,
        ThoiGianDienRa NVARCHAR(150) NULL,
        DiaDiem NVARCHAR(150) NULL,
        LoiIchThamDu NVARCHAR(1000) NULL,
        ThongTinLienHe NVARCHAR(300) NULL,
        AnhPosterUrl NVARCHAR(300) NULL,
        MaHDLienKet VARCHAR(15) NULL,
        GhimTin BIT NOT NULL CONSTRAINT DF_ThongBaoCLB_GhimTin DEFAULT 0,
        HienThi BIT NOT NULL CONSTRAINT DF_ThongBaoCLB_HienThi DEFAULT 1,
        NgayDang DATETIME2 NOT NULL CONSTRAINT DF_ThongBaoCLB_NgayDang DEFAULT GETDATE(),
        NguoiDang VARCHAR(50) NULL,
        CONSTRAINT FK_ThongBaoCLB_CLB FOREIGN KEY (MaCLB) REFERENCES CLB_DOI_NHOM(MaCLB),
        CONSTRAINT FK_ThongBaoCLB_HD FOREIGN KEY (MaHDLienKet) REFERENCES HOAT_DONG(MaHD),
        CONSTRAINT FK_ThongBaoCLB_TK FOREIGN KEY (NguoiDang) REFERENCES TAI_KHOAN(TenDangNhap),
        CONSTRAINT CK_ThongBaoCLB_Loai CHECK (LoaiThongBao IN (
            N'Tuyển thành viên',
            N'Tọa đàm / Workshop',
            N'Sự kiện phong trào',
            N'Tạm ngưng sinh hoạt',
            N'Thông báo chung'
        ))
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM THONG_BAO_CLB)
BEGIN
    INSERT INTO THONG_BAO_CLB (MaCLB, LoaiThongBao, TieuDe, TomTat, NoiDungChiTiet, ThoiGianDienRa, DiaDiem, LoiIchThamDu, ThongTinLienHe, GhimTin, HienThi, NgayDang, NguoiDang)
    VALUES
    (NULL, N'Thông báo chung', N'Kế hoạch sinh hoạt phong trào CLB – Đội – Nhóm học kỳ I năm học 2026–2027',
     N'Ban Thường vụ Đoàn – Hội UTC2 thông báo khung thời gian đăng ký sự kiện và quyết toán kinh phí học kỳ mới.',
     N'Các CLB – Đội – Nhóm chủ động rà soát kế hoạch hoạt động định kỳ, cập nhật danh sách Ban Chủ nhiệm nhiệm kỳ mới và gửi đề xuất sự kiện trước ngày 15 hàng tháng trên hệ thống.',
     N'Từ 01/09/2026 đến 31/12/2026', N'Văn phòng Đoàn – Hội UTC2 (Phòng A102)',
     N'Nắm rõ quy trình duyệt sự kiện, hỗ trợ kinh phí phong trào và cấp giấy chứng nhận điểm rèn luyện.',
     N'Văn phòng Đoàn Trường UTC2 – Email: doantn@utc2.edu.vn', 1, 1, DATEADD(DAY, -1, GETDATE()), 'admin_doan'),

    ('STKT', N'Tọa đàm / Workshop', N'Workshop: Ứng dụng AI & IoT trong Giao thông Thông minh',
     N'CLB Sáng tạo Kỹ thuật tổ chức buổi chia sẻ thực tế về thiết kế mạch IoT và mô hình AI nhận diện biển báo.',
     N'Chương trình dành cho sinh viên các ngành Kỹ thuật, CNTT và Tự động hóa. Người tham gia sẽ được hướng dẫn thực hành trực tiếp trên kit ESP32 và mô hình Python.',
     N'14:00 – 17:00, Thứ Bảy 19/12/2026', N'Hội trường E3 – Phân hiệu UTC2',
     N'Cộng điểm rèn luyện học kỳ, cấp giấy chứng nhận tham gia và cơ hội gia nhập nhóm nghiên cứu STKT.',
     N'CLB Sáng tạo Kỹ thuật (STKT) – SĐT: 0901.234.567', 1, 1, DATEADD(DAY, -2, GETDATE()), 'admin_doan'),

    ('GDT', N'Tuyển thành viên', N'CLB Giai Điệu Trẻ mở đợt tuyển thành viên Ban Hát & Nhạc cụ',
     N'Tìm kiếm các giọng ca, tay đàn guitar, cajon và keyboard chuẩn bị cho đêm nhạc chào tân sinh viên.',
     N'Các bạn sinh viên yêu thích âm nhạc không cần kinh nghiệm chuyên sâu, chỉ cần nhiệt huyết và tinh thần gắn kết. Vòng casting diễn ra trực tiếp với 1 bài hát hoặc đoạn nhạc tự chọn.',
     N'18:00 – 20:30, Thứ Tư 16/12/2026', N'Sân khấu ngoài trời – Khu C UTC2',
     N'Được đào tạo thanh nhạc/nhạc cụ miễn phí, biểu diễn tại các sự kiện lớn cấp trường.',
     N'CN Lê Thị Ngọc Ánh (GDT) – Fanpage: CLB Giai Điệu Trẻ UTC2', 0, 1, DATEADD(DAY, -3, GETDATE()), 'bcn_gdt'),

    ('CTXH', N'Sự kiện phong trào', N'Chiến dịch Tình nguyện Mùa Đông Ấm 2026 tại Lâm Đồng',
     N'Đội Công tác Xã hội phát động quyên góp áo ấm, sách vở và tuyển tình nguyện viên tham gia chuyến đi thực tế.',
     N'Đội CTXH kêu gọi sự chung tay của toàn thể sinh viên UTC2 nhằm mang đến một mùa đông ấm áp cho các em nhỏ vùng cao. Các đội hình sẽ tổ chức gian hàng 0 đồng và giao lưu văn nghệ.',
     N'20/12/2026 – 22/12/2026', N'Xã Đạ Sar, Huyện Lạc Dương, Lâm Đồng',
     N'Cấp giấy chứng nhận tình nguyện, cộng điểm rèn luyện tối đa mục hoạt động xã hội.',
     N'Đội Công tác Xã hội (CTXH) – SĐT: 0912.345.678', 0, 1, DATEADD(DAY, -4, GETDATE()), 'admin_doan'),

    ('KYNANG', N'Tọa đàm / Workshop', N'Tọa đàm Kỹ năng Giao tiếp & Làm việc Nhóm hiệu quả',
     N'CLB Kỹ năng tổ chức buổi huấn luyện kỹ năng mềm giúp sinh viên tự tin thuyết trình và xử lý tình huống.',
     N'Nội dung gồm 3 phần: Nghệ thuật lắng nghe, Cấu trúc bài thuyết trình 3 phút và Trò chơi giải quyết xung đột nhóm.',
     N'08:30 – 11:30, Chủ Nhật 20/12/2026', N'Phòng B204 – Giảng đường B UTC2',
     N'Nhận tài liệu kỹ năng mềm, thực hành trực tiếp và chứng nhận tham gia.',
     N'CLB Kỹ năng (KYNANG) – Email: clbkynang@utc2.edu.vn', 0, 1, DATEADD(DAY, -5, GETDATE()), 'admin_doan'),

    ('TA', N'Tuyển thành viên', N'CLB Tiếng Anh UTC2 tuyển Cộng tác viên Ban Học thuật',
     N'Cơ hội rèn luyện giao tiếp tiếng Anh hàng tuần và tham gia điều phối các buổi English Speaking Club.',
     N'Ứng viên tham gia phỏng vấn ngắn bằng tiếng Anh theo chủ đề tự chọn và tham gia sinh hoạt thử 2 buổi cùng Ban Điều hành.',
     N'17:30 – 19:30, Thứ Năm 17/12/2026', N'Phòng C105 – Khu C UTC2',
     N'Cải thiện phản xạ giao tiếp tiếng Anh, kết nối bạn bè quốc tế và cộng điểm rèn luyện.',
     N'CLB Tiếng Anh (TA) – SĐT: 0933.456.789', 0, 1, DATEADD(DAY, -6, GETDATE()), 'admin_doan'),

    ('THETHAO', N'Tạm ngưng sinh hoạt', N'Thông báo tạm ngưng sinh hoạt tuần để bảo trì sân bãi thể thao',
     N'CLB Thể thao tạm ngưng lịch sinh hoạt định kỳ trong tuần thi giữa kỳ và bảo trì mặt sân bóng chuyền.',
     N'Nhằm tạo điều kiện cho sinh viên tập trung ôn thi giữa kỳ và phối hợp cùng nhà trường bảo trì hệ thống đèn chiếu sáng sân bãi, CLB tạm ngưng sinh hoạt 1 tuần.',
     N'Từ 14/12/2026 đến 20/12/2026', N'Sân Thể thao đa năng UTC2',
     N'Lịch sinh hoạt sẽ hoạt động trở lại bình thường từ Thứ Hai ngày 21/12/2026.',
     N'CLB Thể thao (THETHAO) – SĐT: 0944.567.890', 0, 1, DATEADD(DAY, -7, GETDATE()), 'admin_doan');
END
GO
