DROP DATABASE QuanLyCLB_UTC2;
CREATE DATABASE QuanLyCLB_UTC2;
GO
USE QuanLyCLB_UTC2;
GO

-- 1. Bảng Cán Bộ
CREATE TABLE CAN_BO (
    MaCB VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(50),
    DonVi NVARCHAR(100),
    SDT VARCHAR(15)
);

-- 2. Bảng Sinh Viên
CREATE TABLE SINH_VIEN (
    MaSV VARCHAR(15) PRIMARY KEY,
    HoTenSV NVARCHAR(100) NOT NULL,
    Phai NVARCHAR(10) CHECK (Phai IN (N'Nam', N'Nữ')),
    NgaySinh DATE,
    MaLop VARCHAR(20),
    QueQuan NVARCHAR(100),
    SDT VARCHAR(15),
    Email VARCHAR(100) 
);

-- 3. Bảng Câu Lạc Bộ / Đội / Nhóm
CREATE TABLE CLB_DOI_NHOM (
    MaCLB VARCHAR(15) PRIMARY KEY,
    TenCLB NVARCHAR(150) NOT NULL UNIQUE,
    PhanLoai NVARCHAR(50) CHECK (PhanLoai IN (N'Câu lạc bộ', N'Đội', N'Nhóm')),
    NgayThanhLap DATE,
    MucDich NVARCHAR(MAX),
    MaCB VARCHAR(10),
    TrangThaiHoatDong NVARCHAR(50) DEFAULT N'Đang hoạt động' CHECK (TrangThaiHoatDong IN (N'Đang hoạt động', N'Tạm ngưng', N'Đã giải thể')),
    FOREIGN KEY (MaCB) REFERENCES CAN_BO(MaCB)
);

-- 4. Bảng Hoạt Động
CREATE TABLE HOAT_DONG (
    MaHD VARCHAR(15) PRIMARY KEY,
    TenHD NVARCHAR(200) NOT NULL,
    LoaiHD NVARCHAR(100),
    DiaDiem NVARCHAR(200),
    NgayBatDau DATE,
    NgayKetThuc DATE,
    NganSachDuKien DECIMAL(15, 0),
    NganSachThucTe DECIMAL(15, 0),
    NguonKinhPhi NVARCHAR(200),
    MaCBDuyet VARCHAR(10),
    NgayDuyet DATE,
    TrangThai NVARCHAR(50) CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Từ chối', N'Sắp diễn ra', N'Đang diễn ra', N'Đã hoàn thành', N'Đã hủy')),
    FOREIGN KEY (MaCBDuyet) REFERENCES CAN_BO(MaCB),
    CONSTRAINT CK_NgayToChuc CHECK (NgayKetThuc >= NgayBatDau)
);

-- 5. Bảng Lịch Sinh Hoạt
CREATE TABLE LICH_SINH_HOAT (
    MaCLB VARCHAR(15),
    ThuTrongTuan NVARCHAR(20) CHECK (ThuTrongTuan IN (N'Thứ 2', N'Thứ 3', N'Thứ 4', N'Thứ 5', N'Thứ 6', N'Thứ 7', N'Chủ nhật')),
    ThoiGianBatDau TIME,
    ThoiGianKetThuc TIME, 
    DiaDiem NVARCHAR(200),
    PRIMARY KEY (MaCLB, ThuTrongTuan, ThoiGianBatDau),
    FOREIGN KEY (MaCLB) REFERENCES CLB_DOI_NHOM(MaCLB),
    CONSTRAINT CK_ThoiGianSinhHoat CHECK (ThoiGianKetThuc > ThoiGianBatDau)
);

-- 6. Bảng Tham Gia 
CREATE TABLE THAM_GIA (
    MaSV VARCHAR(15),
    MaCLB VARCHAR(15),
    NgayGiaNhap DATE,
    NgayRoiDi DATE,
    TrangThaiHoatDong NVARCHAR(50) CHECK (TrangThaiHoatDong IN (N'Đang tham gia', N'Đã nghỉ', N'Tạm nghỉ')),
    XepLoai NVARCHAR(50) CHECK (XepLoai IN (N'Tích cực', N'Khá', N'Trung bình', N'Kém', N'Chưa đánh giá') OR XepLoai IS NULL),
    HinhThucRoi NVARCHAR(50) NULL,
    LyDoRoi NVARCHAR(500) NULL,
    NguoiQuyetDinhRoi NVARCHAR(100) NULL,
    PRIMARY KEY (MaSV, MaCLB, NgayGiaNhap),
    FOREIGN KEY (MaSV) REFERENCES SINH_VIEN(MaSV),
    FOREIGN KEY (MaCLB) REFERENCES CLB_DOI_NHOM(MaCLB),
    CONSTRAINT CK_NgayThamGia CHECK (NgayRoiDi IS NULL OR NgayRoiDi >= NgayGiaNhap),
    CONSTRAINT CK_HinhThucRoi CHECK (HinhThucRoi IN (N'Tự nguyện xin rút', N'Buộc thôi sinh hoạt') OR HinhThucRoi IS NULL)
);

-- 7. Bảng Tổ Chức
CREATE TABLE TO_CHUC (
    MaCLB VARCHAR(15),
    MaHD VARCHAR(15),
    VaiTroToChuc NVARCHAR(100),
    PRIMARY KEY (MaCLB, MaHD),
    FOREIGN KEY (MaCLB) REFERENCES CLB_DOI_NHOM(MaCLB),
    FOREIGN KEY (MaHD) REFERENCES HOAT_DONG(MaHD)
);

-- 8. Bảng Điểm Danh 
CREATE TABLE DIEM_DANH (
    MaSV VARCHAR(15),
    MaHD VARCHAR(15),
    NgayDiemDanh DATE,
    VaiTroSuKien NVARCHAR(100),
    TrangThaiDiemDanh NVARCHAR(50) CHECK (TrangThaiDiemDanh IN (N'Có mặt', N'Vắng mặt', N'Có phép')),
    PRIMARY KEY (MaSV, MaHD, NgayDiemDanh),
    FOREIGN KEY (MaSV) REFERENCES SINH_VIEN(MaSV),
    FOREIGN KEY (MaHD) REFERENCES HOAT_DONG(MaHD)
);

-- 9. Bảng Lịch Sử Chức Vụ
CREATE TABLE LICH_SU_CHUC_VU (
    MaSV VARCHAR(15),
    MaCLB VARCHAR(15),
    NhiemKy VARCHAR(20),
    ChucVu NVARCHAR(100),
    NgayBoNhiem DATE,
    NgayKetThuc DATE NULL,
    PRIMARY KEY (MaSV, MaCLB, NhiemKy),
    FOREIGN KEY (MaSV) REFERENCES SINH_VIEN(MaSV),
    FOREIGN KEY (MaCLB) REFERENCES CLB_DOI_NHOM(MaCLB)
);

-- 10. Bảng Khen Thưởng Kỷ Luật
CREATE TABLE KHEN_THUONG_KY_LUAT (
    SoQuyetDinh VARCHAR(50) PRIMARY KEY,
    NgayCap DATE NOT NULL,
    LoaiQuyetDinh NVARCHAR(50) CHECK (LoaiQuyetDinh IN (N'Khen thưởng', N'Kỷ luật')),
    CapBanHanh NVARCHAR(100),
    HinhThuc NVARCHAR(200),
    MaSV VARCHAR(15) NULL, 
    MaCLB VARCHAR(15) NULL, 
    LyDo NVARCHAR(MAX),
    FOREIGN KEY (MaSV) REFERENCES SINH_VIEN(MaSV),
    FOREIGN KEY (MaCLB) REFERENCES CLB_DOI_NHOM(MaCLB),
    CONSTRAINT CK_DoiTuongKhenThuong CHECK (
        (MaSV IS NOT NULL AND MaCLB IS NULL) OR 
        (MaSV IS NULL AND MaCLB IS NOT NULL)
    )
);
GO

-- 11. Bảng Tài Khoản (Phân quyền 3 Portal: ADMIN, CHU_NHIEM, SINH_VIEN)
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'TAI_KHOAN')
BEGIN
    CREATE TABLE TAI_KHOAN (
        TenDangNhap VARCHAR(50) PRIMARY KEY,
        MatKhau VARCHAR(255) NOT NULL,
        HoTen NVARCHAR(100) NOT NULL,
        VaiTro VARCHAR(20) NOT NULL CHECK (VaiTro IN ('ADMIN', 'CHU_NHIEM', 'SINH_VIEN')),
        MaCLB VARCHAR(15) NULL,
        MaSV VARCHAR(15) NULL,
        MaCB VARCHAR(10) NULL,
        BatBuocDoiMatKhau BIT NOT NULL DEFAULT 0,
        CONSTRAINT FK_TK_CLB FOREIGN KEY (MaCLB) REFERENCES CLB_DOI_NHOM(MaCLB),
        CONSTRAINT FK_TK_SV FOREIGN KEY (MaSV) REFERENCES SINH_VIEN(MaSV),
        CONSTRAINT FK_TK_CB FOREIGN KEY (MaCB) REFERENCES CAN_BO(MaCB)
    );
END;
GO

-- ==============================================================================
-- PHẦN II: NẠP DỮ LIỆU MẪU (INSERT DATA)
-- ==============================================================================

-- 1. NẠP CÁN BỘ
INSERT INTO CAN_BO (MaCB, HoTen, ChucVu, DonVi, SDT) 
VALUES 
    ('DTN01', N'Thiều Trung Din', N'Bí thư Đoàn trường', N'Đoàn Thanh Niên', '0912345670'),
    ('HSV01', N'Nguyễn Ngọc Thắng', N'Chủ tịch Hội Sinh viên', N'Hội Sinh viên', '0987654321'),
    ('HSV02', N'Đoàn Khánh Băng', N'Phó Chủ tịch Hội Sinh viên', N'Hội Sinh viên', '0901112223'),
    ('HSV03', N'Cao Chí Tài', N'Phó Chủ tịch Hội Sinh viên', N'Hội Sinh viên', '0933445566');

-- 2. NẠP CLB ĐỘI NHÓM
INSERT INTO CLB_DOI_NHOM (MaCLB, TenCLB, PhanLoai, NgayThanhLap, MucDich, MaCB)
VALUES 
    ('CTXH', N'Đội Công tác xã hội', N'Đội', '2005-03-26', N'Tổ chức các hoạt động thiện nguyện.', 'HSV01'),
    ('CTV', N'Đội Cộng tác viên', N'Đội', '2010-09-09', N'Hỗ trợ công tác tổ chức, hậu cần.', 'DTN01'),
    ('HANDMADE', N'Câu lạc bộ Tình nguyện Handmade', N'Câu lạc bộ', '2012-10-20', N'Làm và bán sản phẩm thủ công gây quỹ.', 'HSV02'),
    ('GDT', N'Câu lạc bộ Giai điệu trẻ', N'Câu lạc bộ', '2008-01-09', N'Giao lưu, biểu diễn nghệ thuật.', 'HSV03'),
    ('GUITAR', N'Câu lạc bộ Guitar', N'Câu lạc bộ', '2011-11-11', N'Phát triển kỹ năng chơi đàn Guitar.', 'HSV02'),
    ('THETHAO', N'Câu lạc bộ Thể thao', N'Câu lạc bộ', '2015-04-15', N'Thúc đẩy phong trào thể dục thể thao.', 'HSV01'),
    ('TA', N'Câu lạc bộ Tiếng Anh', N'Câu lạc bộ', '2009-05-19', N'Môi trường giao tiếp tiếng Anh.', 'HSV03'),
    ('STKT', N'Câu lạc bộ Sáng tạo kỹ thuật', N'Câu lạc bộ', '2014-08-20', N'Nghiên cứu khoa học, chế tạo mô hình.', 'DTN01'),
    ('KYNANG', N'Câu lạc bộ Kỹ năng', N'Câu lạc bộ', '2013-10-15', N'Rèn luyện kỹ năng mềm cho sinh viên.', 'HSV01');

-- 3. NẠP SINH VIÊN (100 sinh viên lớp CQ.65.CNTT)
INSERT INTO SINH_VIEN (MaSV, HoTenSV, Phai, NgaySinh, MaLop, QueQuan, SDT)
VALUES
('6551071001', N'Nguyễn Văn An', N'Nam', '2004-01-10', 'CQ.65.CNTT', N'TP. Hồ Chí Minh', '0901001001'),
('6551071002', N'Trần Tuấn Anh', N'Nam', '2004-02-15', 'CQ.65.CNTT', N'Đồng Nai', '0901001002'),
('6551071003', N'Lê Thị Ngọc Ánh', N'Nữ', '2004-03-20', 'CQ.65.CNTT', N'Bình Dương', '0901001003'),
('6551071004', N'Phạm Trọng Bằng', N'Nam', '2004-04-05', 'CQ.65.CNTT', N'Bà Rịa - Vũng Tàu', '0901001004'),
('6551071005', N'Hoàng Quốc Bảo', N'Nam', '2004-05-12', 'CQ.65.CNTT', N'Khánh Hòa', '0901001005'),
('6551071006', N'Vũ Xuân Bách', N'Nam', '2004-06-18', 'CQ.65.CNTT', N'Lâm Đồng', '0901001006'),
('6551071007', N'Đặng Thanh Bình', N'Nam', '2004-07-22', 'CQ.65.CNTT', N'Bình Thuận', '0901001007'),
('6551071008', N'Bùi Ngọc Bích', N'Nữ', '2004-08-30', 'CQ.65.CNTT', N'Tiền Giang', '0901001008'),
('6551071009', N'Đỗ Hùng Cường', N'Nam', '2004-09-02', 'CQ.65.CNTT', N'Bến Tre', '0901001009'),
('6551071010', N'Nguyễn Bảo Châu', N'Nữ', '2004-10-15', 'CQ.65.CNTT', N'Tây Ninh', '0901001010'),
('6551071011', N'Trần Kim Chi', N'Nữ', '2004-11-20', 'CQ.65.CNTT', N'Cần Thơ', '0901001011'),
('6551071012', N'Lê Đình Chiến', N'Nam', '2004-12-25', 'CQ.65.CNTT', N'Long An', '0901001012'),
('6551071013', N'Phạm Văn Chính', N'Nam', '2004-01-05', 'CQ.65.CNTT', N'TP. Hồ Chí Minh', '0901001013'),
('6551071014', N'Hoàng Thành Công', N'Nam', '2004-02-10', 'CQ.65.CNTT', N'Đồng Tháp', '0901001014'),
('6551071015', N'Vũ Trí Dũng', N'Nam', '2004-03-12', 'CQ.65.CNTT', N'An Giang', '0901001015'),
('6551071016', N'Đặng Hoàng Duy', N'Nam', '2004-04-18', 'CQ.65.CNTT', N'Kiên Giang', '0901001016'),
('6551071017', N'Bùi Mỹ Duyên', N'Nữ', '2004-05-22', 'CQ.65.CNTT', N'Cà Mau', '0901001017'),
('6551071018', N'Đỗ Tấn Đạt', N'Nam', '2004-06-30', 'CQ.65.CNTT', N'Bạc Liêu', '0901001018'),
('6551071019', N'Nguyễn Hải Đăng', N'Nam', '2004-07-02', 'CQ.65.CNTT', N'Sóc Trăng', '0901001019'),
('6551071020', N'Trần Minh Điền', N'Nam', '2004-08-15', 'CQ.65.CNTT', N'Trà Vinh', '0901001020'),
('6551071021', N'Lê Anh Đức', N'Nam', '2004-09-20', 'CQ.65.CNTT', N'Vĩnh Long', '0901001021'),
('6551071022', N'Phạm Trường Giang', N'Nam', '2004-10-25', 'CQ.65.CNTT', N'Hậu Giang', '0901001022'),
('6551071023', N'Hoàng Quỳnh Giao', N'Nữ', '2004-11-05', 'CQ.65.CNTT', N'Bình Phước', '0901001023'),
('6551071024', N'Vũ Thanh Hải', N'Nam', '2004-12-10', 'CQ.65.CNTT', N'Ninh Thuận', '0901001024'),
('6551071025', N'Đặng Nhật Hào', N'Nam', '2004-01-12', 'CQ.65.CNTT', N'Đắk Lắk', '0901001025'),
('6551071026', N'Bùi Trung Hậu', N'Nam', '2004-02-18', 'CQ.65.CNTT', N'Đắk Nông', '0901001026'),
('6551071027', N'Đỗ Thu Hiền', N'Nữ', '2004-03-22', 'CQ.65.CNTT', N'Gia Lai', '0901001027'),
('6551071028', N'Nguyễn Minh Hiếu', N'Nam', '2004-04-30', 'CQ.65.CNTT', N'Kon Tum', '0901001028'),
('6551071029', N'Trần Mai Hoa', N'Nữ', '2004-05-02', 'CQ.65.CNTT', N'Lâm Đồng', '0901001029'),
('6551071030', N'Lê Thái Hòa', N'Nam', '2004-06-15', 'CQ.65.CNTT', N'Bình Thuận', '0901001030'),
('6551071031', N'Phạm Việt Hoàng', N'Nam', '2004-07-20', 'CQ.65.CNTT', N'TP. Hồ Chí Minh', '0901001031'),
('6551071032', N'Hoàng Quốc Huy', N'Nam', '2004-08-25', 'CQ.65.CNTT', N'Đồng Nai', '0901001032'),
('6551071033', N'Vũ Mạnh Hùng', N'Nam', '2004-09-05', 'CQ.65.CNTT', N'Bình Dương', '0901001033'),
('6551071034', N'Đặng Gia Hưng', N'Nam', '2004-10-10', 'CQ.65.CNTT', N'Bà Rịa - Vũng Tàu', '0901001034'),
('6551071035', N'Bùi Diễm Hương', N'Nữ', '2004-11-12', 'CQ.65.CNTT', N'Khánh Hòa', '0901001035'),
('6551071036', N'Đỗ Duy Khang', N'Nam', '2004-12-18', 'CQ.65.CNTT', N'Phú Yên', '0901001036'),
('6551071037', N'Nguyễn Quốc Khánh', N'Nam', '2004-01-22', 'CQ.65.CNTT', N'Bình Định', '0901001037'),
('6551071038', N'Trần Đăng Khoa', N'Nam', '2004-02-28', 'CQ.65.CNTT', N'Quảng Ngãi', '0901001038'),
('6551071039', N'Lê Anh Khôi', N'Nam', '2004-03-02', 'CQ.65.CNTT', N'Quảng Nam', '0901001039'),
('6551071040', N'Phạm Trung Kiên', N'Nam', '2004-04-15', 'CQ.65.CNTT', N'Đà Nẵng', '0901001040'),
('6551071041', N'Hoàng Tuấn Kiệt', N'Nam', '2004-05-20', 'CQ.65.CNTT', N'Thừa Thiên Huế', '0901001041'),
('6551071042', N'Vũ Ngọc Lan', N'Nữ', '2004-06-25', 'CQ.65.CNTT', N'Quảng Trị', '0901001042'),
('6551071043', N'Đặng Tùng Lâm', N'Nam', '2004-07-05', 'CQ.65.CNTT', N'Quảng Bình', '0901001043'),
('6551071044', N'Bùi Thùy Linh', N'Nữ', '2004-08-10', 'CQ.65.CNTT', N'Hà Tĩnh', '0901001044'),
('6551071045', N'Đỗ Hoàng Long', N'Nam', '2004-09-12', 'CQ.65.CNTT', N'Nghệ An', '0901001045'),
('6551071046', N'Nguyễn Tấn Lộc', N'Nam', '2004-10-18', 'CQ.65.CNTT', N'Thanh Hóa', '0901001046'),
('6551071047', N'Trần Hương Ly', N'Nữ', '2004-11-22', 'CQ.65.CNTT', N'Ninh Bình', '0901001047'),
('6551071048', N'Lê Thanh Mai', N'Nữ', '2004-12-30', 'CQ.65.CNTT', N'Hà Nam', '0901001048'),
('6551071049', N'Phạm Nhật Minh', N'Nam', '2004-01-02', 'CQ.65.CNTT', N'Thái Bình', '0901001049'),
('6551071050', N'Hoàng Hải Nam', N'Nam', '2004-02-15', 'CQ.65.CNTT', N'Nam Định', '0901001050'),
('6551071051', N'Vũ Thúy Nga', N'Nữ', '2004-03-20', 'CQ.65.CNTT', N'Hải Phòng', '0901001051'),
('6551071052', N'Đặng Kim Ngân', N'Nữ', '2004-04-25', 'CQ.65.CNTT', N'Quảng Ninh', '0901001052'),
('6551071053', N'Bùi Trọng Nghĩa', N'Nam', '2004-05-05', 'CQ.65.CNTT', N'Hải Dương', '0901001053'),
('6551071054', N'Đỗ Bảo Ngọc', N'Nữ', '2004-06-10', 'CQ.65.CNTT', N'Hưng Yên', '0901001054'),
('6551071055', N'Nguyễn Yến Nhi', N'Nữ', '2004-07-12', 'CQ.65.CNTT', N'Hà Nội', '0901001055'),
('6551071056', N'Trần Tuyết Nhung', N'Nữ', '2004-08-18', 'CQ.65.CNTT', N'Bắc Ninh', '0901001056'),
('6551071057', N'Lê Kiều Oanh', N'Nữ', '2004-09-22', 'CQ.65.CNTT', N'Bắc Giang', '0901001057'),
('6551071058', N'Phạm Thanh Oai', N'Nam', '2004-10-30', 'CQ.65.CNTT', N'Thái Nguyên', '0901001058'),
('6551071059', N'Hoàng Tấn Phát', N'Nam', '2004-11-02', 'CQ.65.CNTT', N'Phú Thọ', '0901001059'),
('6551071060', N'Vũ Phi Phàm', N'Nam', '2004-12-15', 'CQ.65.CNTT', N'Vĩnh Phúc', '0901001060'),
('6551071061', N'Đặng Thiên Phước', N'Nam', '2004-01-20', 'CQ.65.CNTT', N'Hòa Bình', '0901001061'),
('6551071062', N'Huỳnh Tấn Phát', N'Nam', '2004-05-17', 'CQ.65.CNTT', N'TP. Hồ Chí Minh', '0901001062'),
('6551071063', N'Đỗ Thanh Phong', N'Nam', '2004-03-05', 'CQ.65.CNTT', N'Lào Cai', '0901001063'),
('6551071064', N'Nguyễn Thiên Phú', N'Nam', '2004-04-10', 'CQ.65.CNTT', N'Yên Bái', '0901001064'),
('6551071065', N'Trần Hồng Phúc', N'Nam', '2004-05-12', 'CQ.65.CNTT', N'Lai Châu', '0901001065'),
('6551071066', N'Lê Lan Phương', N'Nữ', '2004-06-18', 'CQ.65.CNTT', N'Điện Biên', '0901001066'),
('6551071067', N'Phạm Minh Quân', N'Nam', '2004-07-22', 'CQ.65.CNTT', N'Sơn La', '0901001067'),
('6551071068', N'Hoàng Đăng Quang', N'Nam', '2004-08-30', 'CQ.65.CNTT', N'Hà Giang', '0901001068'),
('6551071069', N'Vũ Tố Quyên', N'Nữ', '2004-09-02', 'CQ.65.CNTT', N'Cao Bằng', '0901001069'),
('6551071070', N'Đặng Thanh Sang', N'Nam', '2004-10-15', 'CQ.65.CNTT', N'Bắc Kạn', '0901001070'),
('6551071071', N'Bùi Thái Sơn', N'Nam', '2004-11-20', 'CQ.65.CNTT', N'Lạng Sơn', '0901001071'),
('6551071072', N'Đỗ Thu Sương', N'Nữ', '2004-12-25', 'CQ.65.CNTT', N'Tuyên Quang', '0901001072'),
('6551071073', N'Nguyễn Thanh Tâm', N'Nữ', '2004-01-05', 'CQ.65.CNTT', N'TP. Hồ Chí Minh', '0901001073'),
('6551071074', N'Trần Đức Tài', N'Nam', '2004-02-10', 'CQ.65.CNTT', N'Đồng Nai', '0901001074'),
('6551071075', N'Lê Phương Thảo', N'Nữ', '2004-03-12', 'CQ.65.CNTT', N'Bình Dương', '0901001075'),
('6551071076', N'Phạm Quốc Thái', N'Nam', '2004-04-18', 'CQ.65.CNTT', N'Bà Rịa - Vũng Tàu', '0901001076'),
('6551071077', N'Hoàng Quyết Thắng', N'Nam', '2004-05-22', 'CQ.65.CNTT', N'Khánh Hòa', '0901001077'),
('6551071078', N'Vũ Trấn Thành', N'Nam', '2004-06-30', 'CQ.65.CNTT', N'Lâm Đồng', '0901001078'),
('6551071079', N'Đặng Quốc Thịnh', N'Nam', '2004-07-02', 'CQ.65.CNTT', N'Bình Thuận', '0901001079'),
('6551071080', N'Bùi Hoài Thu', N'Nữ', '2004-08-15', 'CQ.65.CNTT', N'Tiền Giang', '0901001080'),
('6551071081', N'Đỗ Thanh Thủy', N'Nữ', '2004-09-20', 'CQ.65.CNTT', N'Bến Tre', '0901001081'),
('6551071082', N'Nguyễn Nhật Tiến', N'Nam', '2004-10-25', 'CQ.65.CNTT', N'Tây Ninh', '0901001082'),
('6551071083', N'Trần Vĩnh Toàn', N'Nam', '2004-11-05', 'CQ.65.CNTT', N'Cần Thơ', '0901001083'),
('6551071084', N'Lê Thu Trang', N'Nữ', '2004-12-10', 'CQ.65.CNTT', N'Long An', '0901001084'),
('6551071085', N'Phạm Minh Trí', N'Nam', '2004-01-12', 'CQ.65.CNTT', N'Đồng Tháp', '0901001085'),
('6551071086', N'Hoàng Quốc Trung', N'Nam', '2004-02-18', 'CQ.65.CNTT', N'An Giang', '0901001086'),
('6551071087', N'Vũ Đan Trường', N'Nam', '2004-03-22', 'CQ.65.CNTT', N'Kiên Giang', '0901001087'),
('6551071088', N'Đặng Anh Tuấn', N'Nam', '2004-04-30', 'CQ.65.CNTT', N'Cà Mau', '0901001088'),
('6551071089', N'Bùi Cẩm Tú', N'Nữ', '2004-05-02', 'CQ.65.CNTT', N'Bạc Liêu', '0901001089'),
('6551071090', N'Đỗ Thanh Tùng', N'Nam', '2004-06-15', 'CQ.65.CNTT', N'Sóc Trăng', '0901001090'),
('6551071091', N'Nguyễn Tú Uyên', N'Nữ', '2004-07-20', 'CQ.65.CNTT', N'Trà Vinh', '0901001091'),
('6551071092', N'Trần Thế Vinh', N'Nam', '2004-08-25', 'CQ.65.CNTT', N'Vĩnh Long', '0901001092'),
('6551071093', N'Lê Quốc Việt', N'Nam', '2004-09-05', 'CQ.65.CNTT', N'Hậu Giang', '0901001093'),
('6551071094', N'Phạm Tuấn Vũ', N'Nam', '2004-10-10', 'CQ.65.CNTT', N'Bình Phước', '0901001094'),
('6551071095', N'Hoàng Triệu Vỹ', N'Nam', '2004-11-12', 'CQ.65.CNTT', N'Ninh Thuận', '0901001095'),
('6551071096', N'Vũ Thanh Xuân', N'Nữ', '2004-12-18', 'CQ.65.CNTT', N'Đắk Lắk', '0901001096'),
('6551071097', N'Đặng Hoàng Yến', N'Nữ', '2004-01-22', 'CQ.65.CNTT', N'Đắk Nông', '0901001097'),
('6551071098', N'Bùi Kim Yến', N'Nữ', '2004-02-28', 'CQ.65.CNTT', N'Gia Lai', '0901001098'),
('6551071099', N'Đỗ Thái Yên', N'Nam', '2004-03-02', 'CQ.65.CNTT', N'Kon Tum', '0901001099'),
('6551071100', N'Nguyễn Như Ý', N'Nữ', '2004-04-15', 'CQ.65.CNTT', N'TP. Hồ Chí Minh', '0901001100');

UPDATE SINH_VIEN SET Email = MaSV + '@student.utc2.edu.vn';
GO

-- 4. NẠP HOẠT ĐỘNG
INSERT INTO HOAT_DONG (MaHD, TenHD, LoaiHD, DiaDiem, NgayBatDau, NgayKetThuc, NganSachDuKien, NganSachThucTe, NguonKinhPhi, MaCBDuyet, NgayDuyet, TrangThai)
VALUES
    ('HD01', N'Chiến dịch Xuân Tình Nguyện 2026', N'Tình nguyện', N'Mặt trận TP. Thủ Đức', '2026-01-10', '2026-01-25', 50000000, 48500000, N'Nhà trường và Vận động tài trợ', 'HSV01', '2025-12-15', N'Đã hoàn thành'),
    ('HD02', N'Ngày hội Tuyển thành viên Gen 15', N'Tuyển sinh', N'Sảnh Giảng đường Đa năng', '2026-09-15', '2026-09-20', 2000000, NULL, N'Quỹ CLB', 'DTN01', '2026-09-01', N'Sắp diễn ra'),
    ('HD03', N'Cuộc thi Sáng tạo Công nghệ (Hackathon UTC2)', N'Học thuật', N'Hội trường D', '2026-05-15', '2026-05-17', 30000000, 31000000, N'Tài trợ Doanh nghiệp', 'DTN01', '2026-04-10', N'Đã hoàn thành'),
    ('HD04', N'Đêm nhạc Giai điệu tháng 5', N'Văn nghệ', N'Sân khấu ngoài trời', '2026-05-25', '2026-05-25', 15000000, NULL, N'Bán vé & Tài trợ', 'HSV03', '2026-05-05', N'Sắp diễn ra'),
    ('HD05', N'Giải bóng đá sinh viên UTC2', N'Thể thao', N'Sân bóng đá UTC2', '2026-03-01', '2026-04-15', 20000000, 19500000, N'Nhà trường cấp', 'HSV01', '2026-02-15', N'Đã hoàn thành'),
    ('HD06', N'Đêm nhạc Acoustic gây quỹ', N'Văn nghệ', N'Sân trường', '2025-11-20', '2025-11-20', 5000000, 4500000, N'Quỹ CLB', 'HSV02', '2025-11-01', N'Đã hoàn thành'),
    ('HD07', N'Hội thảo Kỹ năng phỏng vấn', N'Học thuật', N'Hội trường A', '2025-12-05', '2025-12-05', 3000000, 3000000, N'Nhà trường cấp', 'HSV01', '2025-11-20', N'Đã hoàn thành'),
    ('HD08', N'Cuộc thi English Rung chuông vàng', N'Học thuật', N'Sân D', '2026-04-10', '2026-04-10', 8000000, 8200000, N'Quỹ Hội Sinh viên', 'HSV03', '2026-03-15', N'Đã hoàn thành'),
    ('HD09', N'Gian hàng Handmade 8/3', N'Gây quỹ', N'Sảnh E', '2026-03-07', '2026-03-08', 2000000, 1500000, N'Quỹ CLB', 'HSV02', '2026-02-25', N'Đã hoàn thành'),
    ('HD10', N'Tập huấn Cán bộ Đoàn Hội', N'Huấn luyện', N'Hội trường D', '2026-02-28', '2026-03-02', 10000000, 10000000, N'Nhà trường cấp', 'DTN01', '2026-02-10', N'Đã hoàn thành');

-- 5. NẠP LỊCH SINH HOẠT 
INSERT INTO LICH_SINH_HOAT (MaCLB, ThuTrongTuan, ThoiGianBatDau, ThoiGianKetThuc, DiaDiem)
VALUES
    ('CTXH', N'Thứ 3', '18:00:00', '20:30:00', N'Sảnh E'),
    ('CTXH', N'Thứ 5', '18:00:00', '20:30:00', N'Sảnh E'),
    ('STKT', N'Thứ 6', '17:30:00', '20:00:00', N'Phòng Lab Máy tính'), 
    ('TA', N'Thứ 4', '18:30:00', '21:00:00', N'Phòng 304ĐN'),
    ('TA', N'Chủ nhật', '09:00:00', '11:30:00', N'Sảnh E'),
    ('GDT', N'Thứ 7', '15:00:00', '18:00:00', N'Phòng Gương'),
    ('CTV', N'Thứ 4', '17:30:00', '20:00:00', N'Phòng Họp A'),
    ('HANDMADE', N'Thứ 7', '08:00:00', '11:00:00', N'Sân D'),
    ('GUITAR', N'Chủ nhật', '16:00:00', '19:00:00', N'Sân cỏ nhân tạo'),
    ('KYNANG', N'Thứ 5', '18:00:00', '20:30:00', N'Hội trường C'),
    ('THETHAO', N'Thứ 2', '17:30:00', '19:30:00', N'Sân bóng đá UTC2'); 

-- 6. NẠP THAM GIA 
INSERT INTO THAM_GIA (MaSV, MaCLB, NgayGiaNhap, NgayRoiDi, TrangThaiHoatDong, XepLoai)
VALUES
    ('6551071062', 'STKT', '2024-10-01', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071062', 'TA', '2024-10-05', '2025-05-01', N'Đã nghỉ', N'Khá'),
    ('6551071001', 'CTXH', '2024-09-20', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071002', 'THETHAO', '2024-10-15', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071010', 'GDT', '2025-02-10', NULL, N'Đang tham gia', N'Khá'),
    ('6551071015', 'STKT', '2025-09-15', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071030', 'HANDMADE', '2024-11-01', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071011', 'TA', '2024-10-10', NULL, N'Đang tham gia', N'Khá'),
    ('6551071012', 'TA', '2024-10-10', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071013', 'KYNANG', '2025-02-15', NULL, N'Đang tham gia', N'Trung bình'),
    ('6551071014', 'CTV', '2024-09-05', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071016', 'HANDMADE', '2024-11-20', '2025-08-15', N'Đã nghỉ', N'Khá'),
    ('6551071017', 'GUITAR', '2024-10-25', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071018', 'THETHAO', '2025-01-10', NULL, N'Đang tham gia', N'Khá'),
    ('6551071020', 'STKT', '2025-09-15', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071022', 'CTXH', '2024-09-20', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071025', 'CTXH', '2024-09-20', NULL, N'Đang tham gia', N'Khá'),
    ('6551071027', 'GDT', '2025-02-10', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071062', 'CTV', '2024-09-01', '2025-01-01', N'Đã nghỉ', N'Tích cực'), 
    ('6551071099', 'KYNANG', '2024-10-05', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071100', 'TA', '2024-10-05', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071003', 'GDT', '2024-09-15', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071004', 'GUITAR', '2024-10-01', NULL, N'Đang tham gia', N'Khá'),
    ('6551071005', 'STKT', '2025-01-15', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071006', 'THETHAO', '2024-09-20', NULL, N'Đang tham gia', N'Trung bình'),
    ('6551071007', 'CTXH', '2024-10-10', '2025-05-30', N'Đã nghỉ', N'Khá'),
    ('6551071008', 'HANDMADE', '2024-11-05', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071009', 'CTV', '2024-09-25', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071019', 'TA', '2024-10-12', NULL, N'Đang tham gia', N'Khá'),
    ('6551071021', 'KYNANG', '2024-11-11', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071023', 'CTXH', '2024-09-20', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071024', 'STKT', '2025-02-20', NULL, N'Đang tham gia', N'Khá'),
    ('6551071026', 'GDT', '2025-01-10', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071028', 'GUITAR', '2024-10-15', NULL, N'Đang tham gia', N'Khá'),
    ('6551071029', 'THETHAO', '2024-09-10', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071031', 'HANDMADE', '2024-12-01', NULL, N'Đang tham gia', N'Trung bình'),
    ('6551071032', 'CTV', '2024-09-05', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071033', 'TA', '2024-10-10', '2025-08-01', N'Đã nghỉ', N'Khá'),
    ('6551071034', 'KYNANG', '2024-11-20', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071035', 'CTXH', '2024-09-20', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071036', 'STKT', '2025-01-15', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071037', 'GDT', '2024-09-15', NULL, N'Đang tham gia', N'Khá'),
    ('6551071038', 'GUITAR', '2024-10-01', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071039', 'THETHAO', '2024-09-20', NULL, N'Đang tham gia', N'Khá'),
    ('6551071040', 'HANDMADE', '2024-11-05', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071041', 'CTV', '2024-09-25', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071042', 'TA', '2024-10-12', NULL, N'Đang tham gia', N'Trung bình'),
    ('6551071043', 'KYNANG', '2024-11-11', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071044', 'CTXH', '2024-09-20', '2025-06-15', N'Đã nghỉ', N'Khá'),
    ('6551071045', 'STKT', '2025-02-20', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071046', 'GDT', '2025-01-10', NULL, N'Đang tham gia', N'Khá'),
    ('6551071047', 'GUITAR', '2024-10-15', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071048', 'THETHAO', '2024-09-10', NULL, N'Đang tham gia', N'Trung bình'),
    ('6551071049', 'HANDMADE', '2024-12-01', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071050', 'CTV', '2024-09-05', NULL, N'Đang tham gia', N'Khá'),
    ('6551071051', 'TA', '2024-10-10', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071052', 'KYNANG', '2024-11-20', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071003', 'TA', '2025-02-01', NULL, N'Đang tham gia', N'Tích cực'),
    ('6551071042', 'GDT', '2025-03-01', NULL, N'Đang tham gia', N'Khá'),
    ('6551071031', 'STKT', '2025-04-10', NULL, N'Đang tham gia', N'Tích cực');

-- 7. NẠP TỔ CHỨC
INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
VALUES
    ('CTXH', 'HD01', N'Trưởng ban tổ chức'),
    ('CTV', 'HD02', N'Hỗ trợ công tác hậu cần'),
    ('STKT', 'HD03', N'Đơn vị chủ trì chuyên môn'),
    ('GDT', 'HD04', N'Trưởng ban tổ chức'),
    ('THETHAO', 'HD05', N'Trưởng ban tổ chức'),
    ('GUITAR', 'HD06', N'Trưởng ban tổ chức'),
    ('HANDMADE', 'HD06', N'Đồng tổ chức'), 
    ('KYNANG', 'HD07', N'Trưởng ban tổ chức'),
    ('TA', 'HD08', N'Trưởng ban tổ chức'),
    ('HANDMADE', 'HD09', N'Trưởng ban tổ chức'),
    ('CTV', 'HD10', N'Trưởng ban hậu cần');

-- 8. NẠP ĐIỂM DANH
INSERT INTO DIEM_DANH (MaSV, MaHD, NgayDiemDanh, VaiTroSuKien, TrangThaiDiemDanh)
VALUES
    ('6551071062', 'HD03', '2026-05-15', N'Ban Giám khảo Sinh viên', N'Có mặt'), 
    ('6551071062', 'HD03', '2026-05-16', N'Ban Giám khảo Sinh viên', N'Có mặt'), 
    ('6551071062', 'HD03', '2026-05-17', N'Ban Giám khảo Sinh viên', N'Có mặt'), 
    ('6551071015', 'HD03', '2026-05-15', N'Thí sinh dự thi', N'Có mặt'),
    ('6551071015', 'HD03', '2026-05-17', N'Thí sinh dự thi', N'Có mặt'), 
    ('6551071001', 'HD01', '2026-01-10', N'Chiến sĩ', N'Có mặt'), 
    ('6551071001', 'HD01', '2026-01-11', N'Chiến sĩ', N'Có phép'), 
    ('6551071030', 'HD01', '2026-01-10', N'Chiến sĩ', N'Vắng mặt'),
    ('6551071022', 'HD01', '2026-01-15', N'Chiến sĩ', N'Có mặt'),
    ('6551071011', 'HD08', '2026-04-10', N'Thí sinh', N'Có mặt'),
    ('6551071100', 'HD08', '2026-04-10', N'MC', N'Có mặt'),
    ('6551071013', 'HD07', '2025-12-05', N'Học viên', N'Có mặt'),
    ('6551071099', 'HD07', '2025-12-05', N'Ban tổ chức', N'Có mặt'),
    ('6551071004', 'HD06', '2025-11-20', N'Nghệ sĩ biểu diễn', N'Có mặt'),
    ('6551071006', 'HD05', '2026-03-01', N'Cầu thủ', N'Có mặt'),
    ('6551071007', 'HD01', '2026-01-10', N'Chiến sĩ', N'Vắng mặt'),
    ('6551071032', 'HD10', '2026-02-28', N'Học viên', N'Có mặt'),
    ('6551071041', 'HD10', '2026-02-28', N'Học viên', N'Có phép'),
    ('6551071016', 'HD09', '2026-03-07', N'Bán hàng', N'Có phép'),
    ('6551071017', 'HD06', '2025-11-20', N'Nghệ sĩ biểu diễn', N'Có mặt'),
    ('6551071030', 'HD06', '2025-11-20', N'Ban tổ chức', N'Có mặt'),
    ('6551071014', 'HD10', '2026-02-28', N'Học viên', N'Vắng mặt'),
    ('6551071025', 'HD01', '2026-01-10', N'Chiến sĩ', N'Có mặt');

-- 9. NẠP LỊCH SỬ CHỨC VỤ
INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem, NgayKetThuc)
VALUES
    ('6551071062', 'STKT', '2024-2025', N'Trưởng ban Kỹ thuật', '2024-10-01', NULL),
    ('6551071062', 'TA', '2024-2025', N'Thành viên', '2024-10-05', '2025-05-01'),
    ('6551071001', 'CTXH', '2024-2025', N'Thành viên', '2024-09-20', NULL),
    ('6551071002', 'THETHAO', '2024-2025', N'Đội trưởng Bóng đá', '2024-10-15', NULL),
    ('6551071010', 'GDT', '2024-2025', N'Thành viên', '2025-02-10', NULL),
    ('6551071015', 'STKT', '2024-2025', N'Thành viên', '2025-09-15', NULL),
    ('6551071030', 'HANDMADE', '2024-2025', N'Phó chủ nhiệm', '2024-11-01', NULL),
    ('6551071011', 'TA', '2024-2025', N'Thành viên', '2024-10-10', NULL),
    ('6551071012', 'TA', '2024-2025', N'Thành viên', '2024-10-10', NULL),
    ('6551071013', 'KYNANG', '2024-2025', N'Thành viên', '2025-02-15', NULL),
    ('6551071014', 'CTV', '2024-2025', N'Thành viên', '2024-09-05', NULL),
    ('6551071016', 'HANDMADE', '2024-2025', N'Thành viên', '2024-11-20', '2025-08-15'),
    ('6551071017', 'GUITAR', '2024-2025', N'Phó ban', '2024-10-25', NULL),
    ('6551071018', 'THETHAO', '2024-2025', N'Thành viên', '2025-01-10', NULL),
    ('6551071020', 'STKT', '2024-2025', N'Thành viên', '2025-09-15', NULL),
    ('6551071022', 'CTXH', '2024-2025', N'Thành viên', '2024-09-20', NULL),
    ('6551071025', 'CTXH', '2024-2025', N'Thành viên', '2024-09-20', NULL),
    ('6551071027', 'GDT', '2024-2025', N'Thành viên', '2025-02-10', NULL),
    ('6551071062', 'CTV', '2024-2025', N'Thành viên', '2024-09-01', '2025-01-01'),
    ('6551071099', 'KYNANG', '2024-2025', N'Phó ban', '2024-10-05', NULL),
    ('6551071100', 'TA', '2024-2025', N'Phó ban', '2024-10-05', NULL),
    ('6551071003', 'GDT', '2024-2025', N'Thành viên', '2024-09-15', NULL),
    ('6551071004', 'GUITAR', '2024-2025', N'Thành viên', '2024-10-01', NULL),
    ('6551071005', 'STKT', '2024-2025', N'Thành viên', '2025-01-15', NULL),
    ('6551071006', 'THETHAO', '2024-2025', N'Thành viên', '2024-09-20', NULL),
    ('6551071007', 'CTXH', '2024-2025', N'Thành viên', '2024-10-10', '2025-05-30'),
    ('6551071008', 'HANDMADE', '2024-2025', N'Thành viên', '2024-11-05', NULL),
    ('6551071009', 'CTV', '2024-2025', N'Thành viên', '2024-09-25', NULL),
    ('6551071019', 'TA', '2024-2025', N'Thành viên', '2024-10-12', NULL),
    ('6551071021', 'KYNANG', '2024-2025', N'Thành viên', '2024-11-11', NULL),
    ('6551071023', 'CTXH', '2024-2025', N'Thành viên', '2024-09-20', NULL),
    ('6551071024', 'STKT', '2024-2025', N'Thành viên', '2025-02-20', NULL),
    ('6551071026', 'GDT', '2024-2025', N'Thành viên', '2025-01-10', NULL),
    ('6551071028', 'GUITAR', '2024-2025', N'Thành viên', '2024-10-15', NULL),
    ('6551071029', 'THETHAO', '2024-2025', N'Phó ban', '2024-09-10', NULL),
    ('6551071031', 'HANDMADE', '2024-2025', N'Thành viên', '2024-12-01', NULL),
    ('6551071032', 'CTV', '2024-2025', N'Thành viên', '2024-09-05', NULL),
    ('6551071033', 'TA', '2024-2025', N'Thành viên', '2024-10-10', '2025-08-01'),
    ('6551071034', 'KYNANG', '2024-2025', N'Thành viên', '2024-11-20', NULL),
    ('6551071035', 'CTXH', '2024-2025', N'Thành viên', '2024-09-20', NULL),
    ('6551071036', 'STKT', '2024-2025', N'Thành viên', '2025-01-15', NULL),
    ('6551071037', 'GDT', '2024-2025', N'Thành viên', '2024-09-15', NULL),
    ('6551071038', 'GUITAR', '2024-2025', N'Thành viên', '2024-10-01', NULL),
    ('6551071039', 'THETHAO', '2024-2025', N'Thành viên', '2024-09-20', NULL),
    ('6551071040', 'HANDMADE', '2024-2025', N'Thành viên', '2024-11-05', NULL),
    ('6551071041', 'CTV', '2024-2025', N'Thành viên', '2024-09-25', NULL),
    ('6551071042', 'TA', '2024-2025', N'Thành viên', '2024-10-12', NULL),
    ('6551071043', 'KYNANG', '2024-2025', N'Thành viên', '2024-11-11', NULL),
    ('6551071044', 'CTXH', '2024-2025', N'Thành viên', '2024-09-20', '2025-06-15'),
    ('6551071045', 'STKT', '2024-2025', N'Thành viên', '2025-02-20', NULL),
    ('6551071046', 'GDT', '2024-2025', N'Thành viên', '2025-01-10', NULL),
    ('6551071047', 'GUITAR', '2024-2025', N'Thành viên', '2024-10-15', NULL),
    ('6551071048', 'THETHAO', '2024-2025', N'Thành viên', '2024-09-10', NULL),
    ('6551071049', 'HANDMADE', '2024-2025', N'Thành viên', '2024-12-01', NULL),
    ('6551071050', 'CTV', '2024-2025', N'Thành viên', '2024-09-05', NULL),
    ('6551071051', 'TA', '2024-2025', N'Thành viên', '2024-10-10', NULL),
    ('6551071052', 'KYNANG', '2024-2025', N'Ủy viên', '2024-11-20', NULL),
    ('6551071003', 'TA', '2024-2025', N'Thành viên', '2025-02-01', NULL),
    ('6551071042', 'GDT', '2024-2025', N'Thành viên', '2025-03-01', NULL),
    ('6551071031', 'STKT', '2024-2025', N'Thành viên', '2025-04-10', NULL);

-- 10. NẠP KHEN THƯỞNG KỶ LUẬT
INSERT INTO KHEN_THUONG_KY_LUAT (SoQuyetDinh, NgayCap, LoaiQuyetDinh, CapBanHanh, HinhThuc, MaSV, MaCLB, LyDo)
VALUES
    ('102/QĐ-ĐTN', '2026-03-26', N'Khen thưởng', N'Đoàn trường', N'Giấy khen', NULL, 'CTXH', N'Đạt thành tích xuất sắc trong chiến dịch Xuân Tình Nguyện 2026.'),
    ('150/QĐ-HSV', '2025-11-15', N'Khen thưởng', N'Hội Sinh viên', N'Bằng khen', '6551071062', NULL, N'Cá nhân có đóng góp nổi bật trong công tác phát triển CLB Sáng tạo Kỹ thuật.'),
    ('45/QĐ-KL', '2025-05-10', N'Kỷ luật', N'Đoàn trường', N'Cảnh cáo', '6551071007', NULL, N'Vắng mặt không phép nhiều lần trong các kỳ sinh hoạt bắt buộc.'),
    ('50/QĐ-HSV', '2025-08-20', N'Khen thưởng', N'Hội Sinh viên', N'Giấy khen', NULL, 'GDT', N'Đạt giải Nhất trong hội diễn văn nghệ chào tân sinh viên.'),
    ('88/QĐ-KT', '2026-05-20', N'Khen thưởng', N'Nhà trường', N'Bằng khen', '6551071001', NULL, N'Thành tích xuất sắc trong công tác Đoàn và phong trào thanh niên.');
GO

-- 11. NẠP DỮ LIỆU TÀI KHOẢN MẪU CHO 3 PORTAL PHÂN QUYỀN
IF NOT EXISTS (SELECT 1 FROM TAI_KHOAN WHERE TenDangNhap = 'admin_doan')
    INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB)
    VALUES ('admin_doan', '123456', N'Thầy Thiều Trung Din', 'ADMIN', NULL, NULL, 'DTN01');

IF NOT EXISTS (SELECT 1 FROM TAI_KHOAN WHERE TenDangNhap = 'bcn_gdt')
    INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB, BatBuocDoiMatKhau)
    VALUES ('bcn_gdt', '123456', N'CN Lê Thị Ngọc Ánh', 'CHU_NHIEM', 'GDT', '6551071003', NULL, 0);

IF NOT EXISTS (SELECT 1 FROM TAI_KHOAN WHERE TenDangNhap = 'sv_phat')
    INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB, BatBuocDoiMatKhau)
    VALUES ('sv_phat', '123456', N'Huỳnh Tấn Phát', 'SINH_VIEN', NULL, '6551071062', NULL, 0);

-- 12. ĐỒNG BỘ BỔ NHIỆM CHỦ NHIỆM & TÀI KHOẢN CHU_NHIEM CHO 8 CLB CÒN LẠI (MẬT KHẨU ĐÃ BĂM CHUẨN PASSWORDHASHER V3: 123456)
IF NOT EXISTS (SELECT 1 FROM LICH_SU_CHUC_VU WHERE MaCLB = 'GDT' AND ChucVu = N'Chủ nhiệm' AND NgayKetThuc IS NULL)
BEGIN
    UPDATE LICH_SU_CHUC_VU SET NgayKetThuc = '2026-11-24' WHERE MaSV = '6551071003' AND MaCLB = 'GDT' AND NgayKetThuc IS NULL;
    INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem, NgayKetThuc) VALUES ('6551071003', 'GDT', '2026-2027', N'Chủ nhiệm', '2026-11-24', NULL);
END;

DECLARE @SeedChuNhiem TABLE (MaCLB VARCHAR(15), MaSV VARCHAR(15), TenDangNhap VARCHAR(50), HoTenCN NVARCHAR(100), MatKhauHash VARCHAR(255));
INSERT INTO @SeedChuNhiem VALUES
    ('CTV',      '6551071032', 'cn_ctv',      N'CN Hoàng Quốc Huy',  'AQAAAAEAAYagAAAAELxZCcgRrSWK2x/OaDHpB1teSPd6TP0gVau+W8kWSFs3+JXgfX79o6ROWAoYBtKuRg=='),
    ('CTXH',     '6551071001', 'cn_ctxh',     N'CN Nguyễn Văn An',    'AQAAAAEAAYagAAAAEMFFXEj6/tpkIoHIl0q2BpOgrkdPmAJiNNrp8XwozYW4ZmDC6Kfo1EMhmMKcYSZdtg=='),
    ('GUITAR',   '6551071017', 'cn_guitar',   N'CN Bùi Mỹ Duyên',     'AQAAAAEAAYagAAAAEKPYZhaa45+LOa4UEGAWyzhOV/yUNySVt+BGQ1wo3ack3oFXecf713AskptzcaUAbA=='),
    ('HANDMADE', '6551071030', 'cn_handmade', N'CN Lê Thái Hòa',      'AQAAAAEAAYagAAAAELY8rGNx18ZrxSCnM3v/FZQ6QQvsnLK+UPLkqy2XyqDVzy0fgWMttH+WhTD/QUf9Sg=='),
    ('KYNANG',   '6551071099', 'cn_kynang',   N'CN Đỗ Thái Yên',      'AQAAAAEAAYagAAAAEJGlIV/tx8XpvoUlaTSrUTtaE75PGLMKh8V9nNJKZEYZEBptbfSup2hGHiWjpqcSiA=='),
    ('STKT',     '6551071062', 'cn_stkt',     N'CN Huỳnh Tấn Phát',   'AQAAAAEAAYagAAAAEJEd0OT8bOB4iGJZ9ukOhc6/APJard7Buvcq4botklUL11PwIK8TTrbzgHKppivOOw=='),
    ('TA',       '6551071100', 'cn_ta',       N'CN Nguyễn Như Ý',     'AQAAAAEAAYagAAAAEGFoGsPd/Ig9957ZYzFJtMXnBurJGIyzJ8dU9OIZ573d+jVhGeDVU5+YV4I12/u2iA=='),
    ('THETHAO',  '6551071029', 'cn_thethao',  N'CN Trần Mai Hoa',     'AQAAAAEAAYagAAAAEK36/njX4L+XykoChKEKbeEQfsNowPsgVhEu8nvLJnE/Ods8VT7klY6y29ea08rgKg==');

UPDATE l
SET l.NgayKetThuc = '2026-11-28'
FROM LICH_SU_CHUC_VU l
JOIN @SeedChuNhiem s ON l.MaSV = s.MaSV AND l.MaCLB = s.MaCLB
WHERE l.NgayKetThuc IS NULL AND l.NhiemKy <> '2026-2027';

INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem, NgayKetThuc)
SELECT s.MaSV, s.MaCLB, '2026-2027', N'Chủ nhiệm', '2026-11-28', NULL
FROM @SeedChuNhiem s
WHERE NOT EXISTS (SELECT 1 FROM LICH_SU_CHUC_VU l WHERE l.MaCLB = s.MaCLB AND l.ChucVu = N'Chủ nhiệm' AND l.NgayKetThuc IS NULL)
  AND NOT EXISTS (SELECT 1 FROM LICH_SU_CHUC_VU l WHERE l.MaSV = s.MaSV AND l.MaCLB = s.MaCLB AND l.NhiemKy = '2026-2027');

INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB, BatBuocDoiMatKhau)
SELECT s.TenDangNhap, s.MatKhauHash, s.HoTenCN, 'CHU_NHIEM', s.MaCLB, s.MaSV, NULL, 0
FROM @SeedChuNhiem s
WHERE NOT EXISTS (SELECT 1 FROM TAI_KHOAN t WHERE t.TenDangNhap = s.TenDangNhap)
  AND NOT EXISTS (SELECT 1 FROM TAI_KHOAN t WHERE t.MaCLB = s.MaCLB AND t.VaiTro = 'CHU_NHIEM');
GO

-- ==============================================================================
-- PHẦN III: CÁC CÂU LỆNH KIỂM TRA VÀ TRUY VẤN DỮ LIỆU (ĐÃ CHUYỂN THÀNH COMMENT)
-- ==============================================================================

-- SELECT * FROM CAN_BO;
-- SELECT * FROM SINH_VIEN;
-- SELECT * FROM CLB_DOI_NHOM;
-- SELECT * FROM HOAT_DONG;
-- SELECT * FROM LICH_SINH_HOAT;
-- SELECT * FROM THAM_GIA;
-- SELECT * FROM TO_CHUC;
-- SELECT * FROM DIEM_DANH;
-- SELECT * FROM LICH_SU_CHUC_VU;
-- SELECT * FROM KHEN_THUONG_KY_LUAT;

-- Truy vấn 1: Hiển thị danh sách sinh viên
-- SELECT MaSV, HoTenSV, Phai, NgaySinh, MaLop, Email
-- FROM SINH_VIEN;

-- Truy vấn 2: Hiển thị danh sách các CLB/Đội/Nhóm
-- SELECT MaCLB, TenCLB, PhanLoai, NgayThanhLap, TrangThaiHoatDong
-- FROM CLB_DOI_NHOM;

-- Truy vấn 3: Tìm các sinh viên nữ đang tham gia CLB
-- SELECT DISTINCT SV.MaSV, SV.HoTenSV, SV.Phai, SV.MaLop
-- FROM SINH_VIEN SV
-- JOIN THAM_GIA TG ON SV.MaSV = TG.MaSV
-- WHERE SV.Phai = N'Nữ'
--   AND TG.TrangThaiHoatDong = N'Đang tham gia';

-- Truy vấn 4: Tìm các hoạt động đã hoàn thành có ngân sách thực tế vượt dự kiến
-- SELECT MaHD, TenHD, NganSachDuKien, NganSachThucTe,
--        (NganSachThucTe - NganSachDuKien) AS ChenhLech
-- FROM HOAT_DONG
-- WHERE TrangThai = N'Đã hoàn thành'
--   AND NganSachThucTe > NganSachDuKien;

-- Truy vấn 5: Danh sách sinh viên đang tham gia CLB, sắp xếp theo tên và ngày gia nhập
-- SELECT SV.MaSV, SV.HoTenSV, CLB.TenCLB, TG.TrangThaiHoatDong, TG.NgayGiaNhap
-- FROM THAM_GIA TG
-- JOIN SINH_VIEN SV ON TG.MaSV = SV.MaSV
-- JOIN CLB_DOI_NHOM CLB ON TG.MaCLB = CLB.MaCLB
-- WHERE TG.TrangThaiHoatDong = N'Đang tham gia'
-- ORDER BY SV.HoTenSV ASC, TG.NgayGiaNhap ASC;

-- Truy vấn 6: Hiển thị sinh viên kèm CLB đang tham gia và cán bộ phụ trách
-- SELECT SV.MaSV, SV.HoTenSV, CLB.TenCLB, CLB.PhanLoai,
--        CB.HoTen AS CanBoPhuTrach, CB.ChucVu
-- FROM THAM_GIA TG
-- JOIN SINH_VIEN SV ON TG.MaSV = SV.MaSV
-- JOIN CLB_DOI_NHOM CLB ON TG.MaCLB = CLB.MaCLB
-- JOIN CAN_BO CB ON CLB.MaCB = CB.MaCB
-- WHERE TG.TrangThaiHoatDong = N'Đang tham gia';

-- Truy vấn 7: Hiển thị lịch sinh hoạt kèm tên CLB và cán bộ phụ trách
-- SELECT CLB.TenCLB, CLB.PhanLoai, LSH.ThuTrongTuan,
--        LSH.ThoiGianBatDau, LSH.ThoiGianKetThuc, LSH.DiaDiem,
--        CB.HoTen AS CanBoQuanLy
-- FROM LICH_SINH_HOAT LSH
-- JOIN CLB_DOI_NHOM CLB ON LSH.MaCLB = CLB.MaCLB
-- JOIN CAN_BO CB ON CLB.MaCB = CB.MaCB
-- ORDER BY CLB.TenCLB, LSH.ThuTrongTuan;

-- Truy vấn 8: Hiển thị điểm danh kèm tên sinh viên, tên hoạt động và CLB tổ chức
-- SELECT SV.HoTenSV, HD.TenHD, HD.LoaiHD,
--        DD.NgayDiemDanh, DD.VaiTroSuKien, DD.TrangThaiDiemDanh,
--        CLB.TenCLB AS CLBToChuc
-- FROM DIEM_DANH DD
-- JOIN SINH_VIEN SV ON DD.MaSV = SV.MaSV
-- JOIN HOAT_DONG HD ON DD.MaHD = HD.MaHD
-- JOIN TO_CHUC TC ON HD.MaHD = TC.MaHD
-- JOIN CLB_DOI_NHOM CLB ON TC.MaCLB = CLB.MaCLB
-- ORDER BY SV.HoTenSV;

-- Truy vấn 9: Thống kê số lượng thành viên đang hoạt động theo từng CLB
-- SELECT CLB.TenCLB, CLB.PhanLoai,
--        COUNT(TG.MaSV) AS SoThanhVienHienTai
-- FROM CLB_DOI_NHOM CLB
-- LEFT JOIN THAM_GIA TG ON CLB.MaCLB = TG.MaCLB
--        AND TG.TrangThaiHoatDong = N'Đang tham gia'
-- GROUP BY CLB.MaCLB, CLB.TenCLB, CLB.PhanLoai
-- ORDER BY SoThanhVienHienTai DESC;

-- Truy vấn 10: Thống kê số hoạt động và tổng ngân sách thực tế theo từng CLB
-- SELECT CLB.TenCLB,
--        COUNT(TC.MaHD) AS SoHoatDong,
--        ISNULL(SUM(HD.NganSachThucTe), 0) AS TongNganSachThucTe
-- FROM CLB_DOI_NHOM CLB
-- LEFT JOIN TO_CHUC TC ON CLB.MaCLB = TC.MaCLB
-- LEFT JOIN HOAT_DONG HD ON TC.MaHD = HD.MaHD
-- GROUP BY CLB.MaCLB, CLB.TenCLB
-- ORDER BY SoHoatDong DESC;

-- Truy vấn 11: Tìm sinh viên tham gia từ 2 CLB trở lên (đang hoạt động)
-- SELECT SV.MaSV, SV.HoTenSV,
--        COUNT(TG.MaCLB) AS SoCLBThamGia
-- FROM SINH_VIEN SV
-- JOIN THAM_GIA TG ON SV.MaSV = TG.MaSV
-- WHERE TG.TrangThaiHoatDong = N'Đang tham gia'
-- GROUP BY SV.MaSV, SV.HoTenSV
-- HAVING COUNT(TG.MaCLB) >= 2
-- ORDER BY SoCLBThamGia DESC;

-- Truy vấn 12: Tìm các CLB có tỉ lệ thành viên xếp loại "Tích cực" trên 50%
-- SELECT CLB.TenCLB,
--        COUNT(TG.MaSV) AS TongThanhVien,
--        SUM(CASE WHEN TG.XepLoai = N'Tích cực' THEN 1 ELSE 0 END) AS SoTichCuc,
--        CAST(
--            SUM(CASE WHEN TG.XepLoai = N'Tích cực' THEN 1 ELSE 0 END) * 100.0
--            / COUNT(TG.MaSV) AS DECIMAL(5,1)
--        ) AS TiLeTichCuc_PhanTram
-- FROM CLB_DOI_NHOM CLB
-- JOIN THAM_GIA TG ON CLB.MaCLB = TG.MaCLB
-- WHERE TG.TrangThaiHoatDong = N'Đang tham gia'
-- GROUP BY CLB.MaCLB, CLB.TenCLB
-- HAVING SUM(CASE WHEN TG.XepLoai = N'Tích cực' THEN 1 ELSE 0 END) * 100.0
--        / COUNT(TG.MaSV) > 50
-- ORDER BY TiLeTichCuc_PhanTram DESC;

-- Truy vấn 13: Tìm CLB có số lượng thành viên đang hoạt động nhiều nhất
-- SELECT CLB.TenCLB, CLB.PhanLoai,
--        COUNT(TG.MaSV) AS SoThanhVien
-- FROM CLB_DOI_NHOM CLB
-- JOIN THAM_GIA TG ON CLB.MaCLB = TG.MaCLB
-- WHERE TG.TrangThaiHoatDong = N'Đang tham gia'
-- GROUP BY CLB.MaCLB, CLB.TenCLB, CLB.PhanLoai
-- HAVING COUNT(TG.MaSV) >= ALL (
--     SELECT COUNT(MaSV)
--     FROM THAM_GIA
--     WHERE TrangThaiHoatDong = N'Đang tham gia'
--     GROUP BY MaCLB
-- );

-- Truy vấn 14: Tìm sinh viên vừa được khen thưởng vừa đang giữ chức vụ lãnh đạo CLB
-- SELECT SV.MaSV, SV.HoTenSV, SV.Email,
--        LSCV.MaCLB, LSCV.ChucVu, LSCV.NhiemKy,
--        KT.HinhThuc AS HinhThucKhen, KT.CapBanHanh, KT.LyDo
-- FROM SINH_VIEN SV
-- JOIN LICH_SU_CHUC_VU LSCV ON SV.MaSV = LSCV.MaSV
-- JOIN KHEN_THUONG_KY_LUAT KT ON SV.MaSV = KT.MaSV
-- WHERE LSCV.NgayKetThuc IS NULL
--   AND LSCV.ChucVu != N'Thành viên'
--   AND KT.LoaiQuyetDinh = N'Khen thưởng'
-- ORDER BY SV.HoTenSV;


-- ==============================================================================
-- PHẦN IV: CÁC KHUNG NHÌN (VIEWS)
-- ==============================================================================

-- 1. View Thống kê tổng quan tình hình hoạt động của từng CLB/Đội/Nhóm
-- Giúp Đoàn - Hội theo dõi số lượng thành viên, số hoạt động và tổng kinh phí
GO
CREATE VIEW v_ThongKeTongQuanCLB
AS
SELECT 
    c.MaCLB,
    c.TenCLB,
    c.PhanLoai,
    c.NgayThanhLap,
    c.TrangThaiHoatDong,
    cb.HoTen AS CanBoPhuTrach,
    cb.ChucVu AS ChucVuCB,
    ISNULL(tv.SoThanhVienHienTai, 0) AS SoThanhVienHienTai,
    ISNULL(hd.SoHoatDongToChuc, 0) AS SoHoatDongToChuc,
    ISNULL(hd.TongKinhPhiThucTe, 0) AS TongKinhPhiThucTe
FROM CLB_DOI_NHOM c
LEFT JOIN CAN_BO cb ON c.MaCB = cb.MaCB
LEFT JOIN (
    SELECT MaCLB, COUNT(MaSV) AS SoThanhVienHienTai
    FROM THAM_GIA
    WHERE TrangThaiHoatDong = N'Đang tham gia'
    GROUP BY MaCLB
) tv ON c.MaCLB = tv.MaCLB
LEFT JOIN (
    SELECT tc.MaCLB, COUNT(tc.MaHD) AS SoHoatDongToChuc, SUM(ISNULL(h.NganSachThucTe, 0)) AS TongKinhPhiThucTe
    FROM TO_CHUC tc
    JOIN HOAT_DONG h ON tc.MaHD = h.MaHD
    GROUP BY tc.MaCLB
) hd ON c.MaCLB = hd.MaCLB;
GO

-- 2. View Danh sách chi tiết thành viên CLB kèm chức vụ hiện tại
-- Thể hiện sinh viên, liên kết chức vụ đang giữ (nếu có) và xếp loại hoạt động
CREATE VIEW v_DanhSachThanhVienChiTiet
AS
SELECT 
    sv.MaSV,
    sv.HoTenSV,
    sv.Phai,
    sv.MaLop,
    sv.SDT,
    sv.Email,
    clb.MaCLB,
    clb.TenCLB,
    clb.PhanLoai,
    tg.NgayGiaNhap,
    tg.NgayRoiDi,
    tg.TrangThaiHoatDong,
    tg.XepLoai,
    tg.HinhThucRoi,
    tg.LyDoRoi,
    tg.NguoiQuyetDinhRoi,
    ISNULL(lscv.ChucVu, N'Thành viên') AS ChucVuHienTai,
    lscv.NhiemKy
FROM THAM_GIA tg
JOIN SINH_VIEN sv ON tg.MaSV = sv.MaSV
JOIN CLB_DOI_NHOM clb ON tg.MaCLB = clb.MaCLB
LEFT JOIN LICH_SU_CHUC_VU lscv ON tg.MaSV = lscv.MaSV 
    AND tg.MaCLB = lscv.MaCLB 
    AND lscv.NgayKetThuc IS NULL;
GO

-- 3. View Theo dõi hoạt động sự kiện: ngân sách, chênh lệch và số lượng tham gia
CREATE VIEW v_TheoDoiHoatDongSuKien
AS
SELECT 
    hd.MaHD,
    hd.TenHD,
    hd.LoaiHD,
    hd.DiaDiem,
    hd.NgayBatDau,
    hd.NgayKetThuc,
    hd.TrangThai,
    cb.HoTen AS CanBoDuyet,
    hd.NgayDuyet,
    hd.NganSachDuKien,
    hd.NganSachThucTe,
    (ISNULL(hd.NganSachThucTe, 0) - ISNULL(hd.NganSachDuKien, 0)) AS ChenhLechNganSach,
    ISNULL(tc.SoCLBToChuc, 0) AS SoCLBToChuc,
    ISNULL(dd.SoLuotCoMat, 0) AS SoLuotCoMat
FROM HOAT_DONG hd
LEFT JOIN CAN_BO cb ON hd.MaCBDuyet = cb.MaCB
LEFT JOIN (
    SELECT MaHD, COUNT(MaCLB) AS SoCLBToChuc
    FROM TO_CHUC
    GROUP BY MaHD
) tc ON hd.MaHD = tc.MaHD
LEFT JOIN (
    SELECT MaHD, COUNT(DISTINCT MaSV) AS SoLuotCoMat
    FROM DIEM_DANH
    WHERE TrangThaiDiemDanh = N'Có mặt'
    GROUP BY MaHD
) dd ON hd.MaHD = dd.MaHD;
GO

-- 4. View Hồ sơ thành tích sinh viên: tổng hợp quá trình tham gia, hoạt động và khen thưởng/kỷ luật
CREATE VIEW v_HoSoThanhTichSinhVien
AS
SELECT 
    sv.MaSV,
    sv.HoTenSV,
    sv.Phai,
    sv.MaLop,
    sv.SDT,
    sv.Email,
    ISNULL(tg.SoCLBDangThamGia, 0) AS SoCLBDangThamGia,
    ISNULL(dd.SoSuKienCoMat, 0) AS SoSuKienCoMat,
    ISNULL(kt.SoLanKhenThuong, 0) AS SoLanKhenThuong,
    ISNULL(kl.SoLanKyLuat, 0) AS SoLanKyLuat
FROM SINH_VIEN sv
LEFT JOIN (
    SELECT MaSV, COUNT(MaCLB) AS SoCLBDangThamGia
    FROM THAM_GIA
    WHERE TrangThaiHoatDong = N'Đang tham gia'
    GROUP BY MaSV
) tg ON sv.MaSV = tg.MaSV
LEFT JOIN (
    SELECT MaSV, COUNT(DISTINCT MaHD) AS SoSuKienCoMat
    FROM DIEM_DANH
    WHERE TrangThaiDiemDanh = N'Có mặt'
    GROUP BY MaSV
) dd ON sv.MaSV = dd.MaSV
LEFT JOIN (
    SELECT MaSV, COUNT(*) AS SoLanKhenThuong
    FROM KHEN_THUONG_KY_LUAT
    WHERE LoaiQuyetDinh = N'Khen thưởng' AND MaSV IS NOT NULL
    GROUP BY MaSV
) kt ON sv.MaSV = kt.MaSV
LEFT JOIN (
    SELECT MaSV, COUNT(*) AS SoLanKyLuat
    FROM KHEN_THUONG_KY_LUAT
    WHERE LoaiQuyetDinh = N'Kỷ luật' AND MaSV IS NOT NULL
    GROUP BY MaSV
) kl ON sv.MaSV = kl.MaSV;
GO

-- 5. View Lịch sinh hoạt định kỳ toàn trường kèm thông tin phụ trách
CREATE VIEW v_LichSinhHoatToanTruong
AS
SELECT 
    lsh.ThuTrongTuan,
    lsh.ThoiGianBatDau,
    lsh.ThoiGianKetThuc,
    lsh.DiaDiem,
    clb.MaCLB,
    clb.TenCLB,
    clb.PhanLoai,
    cb.HoTen AS CanBoPhuTrach,
    cb.SDT AS SDTCanBo
FROM LICH_SINH_HOAT lsh
JOIN CLB_DOI_NHOM clb ON lsh.MaCLB = clb.MaCLB
JOIN CAN_BO cb ON clb.MaCB = cb.MaCB;
GO


-- ==============================================================================
-- PHẦN V: CÁC HÀM (FUNCTIONS)
-- ==============================================================================

-- 1. Scalar Function: Đếm số lượng thành viên đang hoạt động của một CLB
CREATE FUNCTION fn_DemThanhVienHienTai (@MaCLB VARCHAR(15))
RETURNS INT
AS
BEGIN
    DECLARE @SoLuong INT;
    SELECT @SoLuong = COUNT(*)
    FROM THAM_GIA
    WHERE MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang tham gia';
    RETURN ISNULL(@SoLuong, 0);
END;
GO

-- 2. Scalar Function: Tính tổng chi phí thực tế các hoạt động do CLB tổ chức
CREATE FUNCTION fn_TongKinhPhiThucTeCLB (@MaCLB VARCHAR(15))
RETURNS DECIMAL(15, 0)
AS
BEGIN
    DECLARE @TongTien DECIMAL(15, 0);
    SELECT @TongTien = SUM(ISNULL(hd.NganSachThucTe, 0))
    FROM TO_CHUC tc
    JOIN HOAT_DONG hd ON tc.MaHD = hd.MaHD
    WHERE tc.MaCLB = @MaCLB;
    RETURN ISNULL(@TongTien, 0);
END;
GO

-- 3. Scalar Function: Đánh giá mức độ tích cực của sinh viên qua số lần tham gia hoạt động
CREATE FUNCTION fn_DanhGiaTichCucSinhVien (@MaSV VARCHAR(15))
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @SoLanCoMat INT;
    SELECT @SoLanCoMat = COUNT(*)
    FROM DIEM_DANH
    WHERE MaSV = @MaSV AND TrangThaiDiemDanh = N'Có mặt';

    DECLARE @KetQua NVARCHAR(50);
    IF @SoLanCoMat >= 3
        SET @KetQua = N'Rất tích cực';
    ELSE IF @SoLanCoMat >= 1
        SET @KetQua = N'Tích cực';
    ELSE
        SET @KetQua = N'Cần cải thiện';

    RETURN @KetQua;
END;
GO

-- 3.1 Scalar Function: Đếm số buổi sự kiện sinh viên đã tham gia có mặt
CREATE OR ALTER FUNCTION fn_DemSoBuoiCoMatSinhVien (@MaSV VARCHAR(15))
RETURNS INT
AS
BEGIN
    DECLARE @SoBuoi INT;
    SELECT @SoBuoi = COUNT(*)
    FROM DIEM_DANH
    WHERE MaSV = @MaSV AND TrangThaiDiemDanh = N'Có mặt';
    RETURN ISNULL(@SoBuoi, 0);
END;
GO

-- 4. Inline Table-Valued Function: Tìm kiếm hoạt động theo khoảng thời gian tổ chức
CREATE FUNCTION fn_DanhSachHoatDongTrongKhoang (
    @TuNgay DATE,
    @DenNgay DATE
)
RETURNS TABLE
AS
RETURN (
    SELECT 
        hd.MaHD,
        hd.TenHD,
        hd.LoaiHD,
        hd.DiaDiem,
        hd.NgayBatDau,
        hd.NgayKetThuc,
        hd.TrangThai,
        hd.NganSachDuKien,
        hd.NganSachThucTe
    FROM HOAT_DONG hd
    WHERE hd.NgayBatDau >= @TuNgay AND hd.NgayKetThuc <= @DenNgay
);
GO

-- 5. Multi-Statement Table-Valued Function: Lấy lịch sử tham gia toàn diện của sinh viên
CREATE FUNCTION fn_LichSuSinhVienToanDien (@MaSV VARCHAR(15))
RETURNS @KetQua TABLE (
    MaSV VARCHAR(15),
    HoTenSV NVARCHAR(100),
    LoaiThongTin NVARCHAR(50),
    TenDoiTuong NVARCHAR(200),
    VaiTroHoacChucVu NVARCHAR(100),
    ThoiGian NVARCHAR(100),
    TrangThaiHoacHinhThuc NVARCHAR(100)
)
AS
BEGIN
    DECLARE @HoTenSV NVARCHAR(100);
    SELECT @HoTenSV = HoTenSV FROM SINH_VIEN WHERE MaSV = @MaSV;

    DECLARE @Tam TABLE (
        MaSV VARCHAR(15),
        HoTenSV NVARCHAR(100),
        LoaiThongTin NVARCHAR(50),
        TenDoiTuong NVARCHAR(200),
        VaiTroHoacChucVu NVARCHAR(100),
        ThoiGian NVARCHAR(100),
        TrangThaiHoacHinhThuc NVARCHAR(100),
        NgayMoc DATE,
        ThuTuLoai INT
    );

    -- 1. Thông tin CLB tham gia
    INSERT INTO @Tam
    SELECT 
        @MaSV, @HoTenSV, N'Câu lạc bộ', clb.TenCLB, 
        ISNULL(lscv.ChucVu, N'Thành viên'),
        CONVERT(NVARCHAR(10), tg.NgayGiaNhap, 103) + N' -> ' + ISNULL(CONVERT(NVARCHAR(10), tg.NgayRoiDi, 103), N'Hiện tại'),
        tg.TrangThaiHoatDong,
        tg.NgayGiaNhap,
        1
    FROM THAM_GIA tg
    JOIN CLB_DOI_NHOM clb ON tg.MaCLB = clb.MaCLB
    LEFT JOIN LICH_SU_CHUC_VU lscv ON tg.MaSV = lscv.MaSV AND tg.MaCLB = lscv.MaCLB AND lscv.NgayKetThuc IS NULL
    WHERE tg.MaSV = @MaSV;

    -- 2. Thông tin sự kiện đã điểm danh
    INSERT INTO @Tam
    SELECT 
        @MaSV, @HoTenSV, N'Hoạt động sự kiện', hd.TenHD,
        dd.VaiTroSuKien,
        CONVERT(NVARCHAR(10), dd.NgayDiemDanh, 103),
        dd.TrangThaiDiemDanh,
        dd.NgayDiemDanh,
        2
    FROM DIEM_DANH dd
    JOIN HOAT_DONG hd ON dd.MaHD = hd.MaHD
    WHERE dd.MaSV = @MaSV;

    -- 3. Thông tin khen thưởng / kỷ luật
    INSERT INTO @Tam
    SELECT 
        @MaSV, @HoTenSV, ktkl.LoaiQuyetDinh, ktkl.SoQuyetDinh,
        ktkl.CapBanHanh,
        CONVERT(NVARCHAR(10), ktkl.NgayCap, 103),
        ktkl.HinhThuc,
        ktkl.NgayCap,
        3
    FROM KHEN_THUONG_KY_LUAT ktkl
    WHERE ktkl.MaSV = @MaSV;

    INSERT INTO @KetQua
    SELECT MaSV, HoTenSV, LoaiThongTin, TenDoiTuong, VaiTroHoacChucVu, ThoiGian, TrangThaiHoacHinhThuc
    FROM @Tam
    ORDER BY NgayMoc ASC, ThuTuLoai ASC, TenDoiTuong ASC;

    RETURN;
END;
GO

-- PHẦN VI: CÁC THỦ TỤC LƯU TRỮ (STORED PROCEDURES)
-- 1. Procedure: Tiếp nhận sinh viên gia nhập CLB
-- Có kiểm tra tính hợp lệ của SV, CLB và tự động tạo phân công thành viên
CREATE PROCEDURE sp_ThemThanhVienCLB
    @MaSV VARCHAR(15),
    @MaCLB VARCHAR(15),
    @NgayGiaNhap DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @NgayGiaNhap IS NULL
        SET @NgayGiaNhap = CAST(GETDATE() AS DATE);
        
    -- Kiểm tra sinh viên có tồn tại
    IF NOT EXISTS (SELECT 1 FROM SINH_VIEN WHERE MaSV = @MaSV)
    BEGIN
        RAISERROR(N'Lỗi: Sinh viên với mã %s không tồn tại trong hệ thống!', 16, 1, @MaSV);
        RETURN;
    END;

    -- Kiểm tra CLB có tồn tại và đang hoạt động
    IF NOT EXISTS (SELECT 1 FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang hoạt động')
    BEGIN
        RAISERROR(N'Lỗi: CLB %s không tồn tại hoặc đã ngừng hoạt động!', 16, 1, @MaCLB);
        RETURN;
    END;

    -- Kiểm tra sinh viên có đang tham gia CLB này không
    IF EXISTS (SELECT 1 FROM THAM_GIA WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang tham gia')
    BEGIN
        RAISERROR(N'Lỗi: Sinh viên %s hiện đang là thành viên của CLB %s rồi!', 16, 1, @MaSV, @MaCLB);
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Thêm vào bảng THAM_GIA
        INSERT INTO THAM_GIA (MaSV, MaCLB, NgayGiaNhap, NgayRoiDi, TrangThaiHoatDong, XepLoai)
        VALUES (@MaSV, @MaCLB, @NgayGiaNhap, NULL, N'Đang tham gia', N'Chưa đánh giá');

        -- Tự động thêm chức vụ Thành viên vào LICH_SU_CHUC_VU
        DECLARE @NhiemKy VARCHAR(20) = CAST(YEAR(@NgayGiaNhap) AS VARCHAR(4)) + '-' + CAST(YEAR(@NgayGiaNhap) + 1 AS VARCHAR(4));
        
        IF NOT EXISTS (SELECT 1 FROM LICH_SU_CHUC_VU WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy)
        BEGIN
            INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem, NgayKetThuc)
            VALUES (@MaSV, @MaCLB, @NhiemKy, N'Thành viên', @NgayGiaNhap, NULL);
        END;

        COMMIT TRANSACTION;
        PRINT N'Thêm sinh viên ' + @MaSV + N' vào CLB ' + @MaCLB + N' thành công!';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrMsg, 16, 1);
    END CATCH;
END;
GO

-- 2. Procedure: Cập nhật sinh viên rời CLB (kết thúc sinh hoạt, lưu vết lý do và kết thúc chức vụ nếu có)
CREATE PROCEDURE sp_CapNhatRoiCLB
    @MaSV VARCHAR(15),
    @MaCLB VARCHAR(15),
    @NgayRoiDi DATE = NULL,
    @HinhThucRoi NVARCHAR(50),
    @LyDoRoi NVARCHAR(500),
    @NguoiQuyetDinhRoi NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF @NgayRoiDi IS NULL
        SET @NgayRoiDi = CAST(GETDATE() AS DATE);

    -- Kiểm tra validation hình thức và lý do rời CLB
    IF @HinhThucRoi IS NULL OR LTRIM(RTRIM(@HinhThucRoi)) NOT IN (N'Tự nguyện xin rút', N'Buộc thôi sinh hoạt')
    BEGIN
        RAISERROR(N'LỖI: Hình thức rời CLB phải là "Tự nguyện xin rút" hoặc "Buộc thôi sinh hoạt"!', 16, 1);
        RETURN;
    END;

    IF @LyDoRoi IS NULL OR LTRIM(RTRIM(@LyDoRoi)) = N''
    BEGIN
        RAISERROR(N'LỖI: Bắt buộc phải cung cấp lý do cho thành viên rời CLB!', 16, 1);
        RETURN;
    END;

    IF @NguoiQuyetDinhRoi IS NULL OR LTRIM(RTRIM(@NguoiQuyetDinhRoi)) = N''
        SET @NguoiQuyetDinhRoi = N'Ban Chủ Nhiệm CLB';

    -- Kiểm tra sinh viên có đang tham gia CLB không
    IF NOT EXISTS (SELECT 1 FROM THAM_GIA WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang tham gia')
    BEGIN
        RAISERROR(N'Lỗi: Sinh viên %s hiện không tham gia CLB %s!', 16, 1, @MaSV, @MaCLB);
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Kết thúc chức vụ hiện tại trong CLB nếu có TRƯỚC (tránh kích hoạt nhầm TRG_KiemTraDieuKienBoNhiem)
        UPDATE LICH_SU_CHUC_VU
        SET NgayKetThuc = @NgayRoiDi
        WHERE MaSV = @MaSV 
          AND MaCLB = @MaCLB 
          AND NgayKetThuc IS NULL;

        -- 2. Cập nhật bảng THAM_GIA sang trạng thái 'Đã nghỉ' kèm thông tin lý do rời SAU
        UPDATE THAM_GIA
        SET TrangThaiHoatDong = N'Đã nghỉ',
            NgayRoiDi = @NgayRoiDi,
            HinhThucRoi = LTRIM(RTRIM(@HinhThucRoi)),
            LyDoRoi = LTRIM(RTRIM(@LyDoRoi)),
            NguoiQuyetDinhRoi = LTRIM(RTRIM(@NguoiQuyetDinhRoi))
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

-- 3. Procedure: Cán bộ phê duyệt hoặc từ chối kế hoạch hoạt động
CREATE PROCEDURE sp_DuyetHoatDong
    @MaHD VARCHAR(15),
    @MaCB VARCHAR(10),
    @TrangThaiDuyet NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF @TrangThaiDuyet NOT IN (N'Đã duyệt', N'Từ chối')
    BEGIN
        RAISERROR(N'Lỗi: Trạng thái duyệt chỉ có thể là "Đã duyệt" hoặc "Từ chối"!', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM CAN_BO WHERE MaCB = @MaCB)
    BEGIN
        RAISERROR(N'Lỗi: Cán bộ %s không tồn tại!', 16, 1, @MaCB);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM HOAT_DONG WHERE MaHD = @MaHD)
    BEGIN
        RAISERROR(N'Lỗi: Hoạt động %s không tồn tại!', 16, 1, @MaHD);
        RETURN;
    END;

    UPDATE HOAT_DONG
    SET TrangThai = @TrangThaiDuyet,
        MaCBDuyet = @MaCB,
        NgayDuyet = CAST(GETDATE() AS DATE)
    WHERE MaHD = @MaHD;

    PRINT N'Cập nhật duyệt hoạt động ' + @MaHD + N' thành công! Trạng thái: ' + @TrangThaiDuyet;
END;
GO

-- 4. Procedure: Ghi nhận hoặc cập nhật điểm danh sinh viên trong hoạt động
CREATE PROCEDURE sp_GhiNhanDiemDanh
    @MaSV VARCHAR(15),
    @MaHD VARCHAR(15),
    @NgayDiemDanh DATE,
    @VaiTroSuKien NVARCHAR(100),
    @TrangThaiDiemDanh NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM SINH_VIEN WHERE MaSV = @MaSV)
    BEGIN
        RAISERROR(N'Lỗi: Sinh viên %s không tồn tại!', 16, 1, @MaSV);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM HOAT_DONG WHERE MaHD = @MaHD)
    BEGIN
        RAISERROR(N'Lỗi: Hoạt động %s không tồn tại!', 16, 1, @MaHD);
        RETURN;
    END;

    DECLARE @NgayBatDau DATE, @NgayKetThuc DATE;
    SELECT @NgayBatDau = NgayBatDau, @NgayKetThuc = NgayKetThuc FROM HOAT_DONG WHERE MaHD = @MaHD;

    IF @NgayDiemDanh < @NgayBatDau OR @NgayDiemDanh > @NgayKetThuc
    BEGIN
        RAISERROR(N'Lỗi: Ngày điểm danh phải nằm trong khoảng thời gian diễn ra hoạt động!', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM DIEM_DANH WHERE MaSV = @MaSV AND MaHD = @MaHD AND NgayDiemDanh = @NgayDiemDanh)
    BEGIN
        UPDATE DIEM_DANH
        SET VaiTroSuKien = @VaiTroSuKien,
            TrangThaiDiemDanh = @TrangThaiDiemDanh
        WHERE MaSV = @MaSV AND MaHD = @MaHD AND NgayDiemDanh = @NgayDiemDanh;
        PRINT N'Cập nhật điểm danh thành công cho sinh viên ' + @MaSV;
    END
    ELSE
    BEGIN
        INSERT INTO DIEM_DANH (MaSV, MaHD, NgayDiemDanh, VaiTroSuKien, TrangThaiDiemDanh)
        VALUES (@MaSV, @MaHD, @NgayDiemDanh, @VaiTroSuKien, @TrangThaiDiemDanh);
        PRINT N'Thêm mới điểm danh thành công cho sinh viên ' + @MaSV;
    END;
END;
GO

-- 5. Procedure: Xuất báo cáo tổng kết chi tiết cho một CLB
CREATE PROCEDURE sp_BaoCaoTongKetCLB
    @MaCLB VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB)
    BEGIN
        RAISERROR(N'Lỗi: Không tìm thấy CLB với mã %s!', 16, 1, @MaCLB);
        RETURN;
    END;

    -- 1. Thông tin chung CLB
    SELECT 
        c.MaCLB, c.TenCLB, c.PhanLoai, c.NgayThanhLap, c.TrangThaiHoatDong,
        cb.HoTen AS CanBoPhuTrach, cb.ChucVu, cb.SDT
    FROM CLB_DOI_NHOM c
    LEFT JOIN CAN_BO cb ON c.MaCB = cb.MaCB
    WHERE c.MaCLB = @MaCLB;

    -- 2. Thống kê thành viên
    SELECT 
        COUNT(CASE WHEN TrangThaiHoatDong = N'Đang tham gia' THEN 1 END) AS DangThamGia,
        COUNT(CASE WHEN TrangThaiHoatDong = N'Đã nghỉ' THEN 1 END) AS DaNghi,
        COUNT(CASE WHEN XepLoai = N'Tích cực' AND TrangThaiHoatDong = N'Đang tham gia' THEN 1 END) AS SoThanhVienTichCuc
    FROM THAM_GIA
    WHERE MaCLB = @MaCLB;

    -- 3. Các hoạt động đã tham gia tổ chức
    SELECT 
        hd.MaHD, hd.TenHD, tc.VaiTroToChuc, hd.NgayBatDau, hd.NgayKetThuc,
        hd.TrangThai, hd.NganSachDuKien, hd.NganSachThucTe
    FROM TO_CHUC tc
    JOIN HOAT_DONG hd ON tc.MaHD = hd.MaHD
    WHERE tc.MaCLB = @MaCLB;

    -- 4. Khen thưởng / Kỷ luật của CLB
    SELECT SoQuyetDinh, NgayCap, LoaiQuyetDinh, CapBanHanh, HinhThuc, LyDo
    FROM KHEN_THUONG_KY_LUAT
    WHERE MaCLB = @MaCLB;
END;
GO

-- PHẦN VII: CÁC RÀNG BUỘC TOÀN VẸN BỔ SUNG (TRIGGERS)
-- 1. Trigger: Kiểm tra ngày điểm danh phải nằm trong khoảng thời gian diễn ra hoạt động
CREATE TRIGGER TRG_KiemTraNgayDiemDanh
ON DIEM_DANH
FOR INSERT, UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN HOAT_DONG hd ON i.MaHD = hd.MaHD
        WHERE i.NgayDiemDanh < hd.NgayBatDau OR i.NgayDiemDanh > hd.NgayKetThuc
    )
    BEGIN
        RAISERROR (N'LỖI: Ngày điểm danh phải nằm trong khoảng thời gian diễn ra sự kiện!', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 2. Trigger: Kiểm tra ngày gia nhập CLB không được trước ngày thành lập CLB
CREATE TRIGGER TRG_KiemTraNgayGiaNhapCLB
ON THAM_GIA
FOR INSERT, UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN CLB_DOI_NHOM c ON i.MaCLB = c.MaCLB
        WHERE i.NgayGiaNhap < c.NgayThanhLap
    )
    BEGIN
        RAISERROR (N'LỖI: Ngày gia nhập CLB không được trước ngày thành lập của CLB đó!', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 3. Trigger: Kiểm tra điều kiện bổ nhiệm chức vụ
-- Chỉ được bổ nhiệm chức vụ cho sinh viên đang tham gia hoạt động trong CLB đó
CREATE TRIGGER TRG_KiemTraDieuKienBoNhiem
ON LICH_SU_CHUC_VU
FOR INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ kiểm tra điều kiện bổ nhiệm đối với các chức vụ mới hoặc đang đảm nhiệm (NgayKetThuc IS NULL)
    -- Không áp dụng cho thao tác kết thúc chức vụ / miễn nhiệm / rời CLB (NgayKetThuc IS NOT NULL)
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

-- 4. Trigger: Tự động đồng bộ trạng thái hoạt động khi cập nhật ngày rời CLB
CREATE TRIGGER TRG_DongBoTrangThaiThamGia
ON THAM_GIA
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL() > 1 RETURN;

    -- Nếu NgayRoiDi có giá trị nhưng TrangThaiHoatDong vẫn là 'Đang tham gia', tự động chuyển thành 'Đã nghỉ'
    IF UPDATE(NgayRoiDi)
    BEGIN
        UPDATE tg
        SET tg.TrangThaiHoatDong = N'Đã nghỉ'
        FROM THAM_GIA tg
        JOIN inserted i ON tg.MaSV = i.MaSV AND tg.MaCLB = i.MaCLB AND tg.NgayGiaNhap = i.NgayGiaNhap
        WHERE i.NgayRoiDi IS NOT NULL AND tg.TrangThaiHoatDong = N'Đang tham gia';
    END
END;
GO

-- 5. Trigger: Kiểm tra ngân sách hoạt động hợp lệ (không âm) và cập nhật ngân sách thực tế khi hoàn thành
CREATE TRIGGER TRG_KiemTraNganSachHoatDong
ON HOAT_DONG
FOR INSERT, UPDATE
AS
BEGIN
    -- Kiểm tra ngân sách không âm
    IF EXISTS (
        SELECT 1 FROM inserted 
        WHERE NganSachDuKien < 0 OR NganSachThucTe < 0
    )
    BEGIN
        RAISERROR (N'LỖI: Ngân sách dự kiến và thực tế không được là số âm!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    -- Kiểm tra nếu trạng thái 'Đã hoàn thành' thì phải có ngân sách thực tế
    IF EXISTS (
        SELECT 1 FROM inserted 
        WHERE TrangThai = N'Đã hoàn thành' AND NganSachThucTe IS NULL
    )
    BEGIN
        RAISERROR (N'LỖI: Hoạt động đã hoàn thành phải cập nhật ngân sách thực tế!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;
END;
GO

-- PHẦN VIII: HƯỚNG DẪN KIỂM THỬ (DEMO SCRIPTS)
-- 1. Kiểm tra các View:
SELECT * FROM v_ThongKeTongQuanCLB;
SELECT * FROM v_DanhSachThanhVienChiTiet;
SELECT * FROM v_TheoDoiHoatDongSuKien;
SELECT * FROM v_HoSoThanhTichSinhVien;
SELECT * FROM v_LichSinhHoatToanTruong;

-- 2. Kiểm tra các Function:
-- Đếm số thành viên đang tham gia Đội Công tác xã hội:
SELECT dbo.fn_DemThanhVienHienTai('CTXH') AS SoThanhVienCTXH;

-- Tính tổng kinh phí thực tế của CLB Sáng tạo Kỹ thuật:
SELECT dbo.fn_TongKinhPhiThucTeCLB('STKT') AS TongKinhPhiSTKT;

-- Đánh giá tích cực của sinh viên:
SELECT MaSV, HoTenSV, dbo.fn_DanhGiaTichCucSinhVien(MaSV) AS DanhGia
FROM SINH_VIEN;

-- Xem các hoạt động diễn ra trong năm 2026:
SELECT * FROM dbo.fn_DanhSachHoatDongTrongKhoang('2026-01-01', '2026-12-31');

-- Xem lịch sử toàn diện của sinh viên Huỳnh Tấn Phát:
SELECT * FROM dbo.fn_LichSuSinhVienToanDien('6551071062');

-- 3. Kiểm tra các Stored Procedure:
-- Thêm sinh viên mới vào CLB:
EXEC sp_ThemThanhVienCLB @MaSV = '6551071063', @MaCLB = 'STKT';

-- Cho sinh viên rời CLB:
EXEC sp_CapNhatRoiCLB 
    @MaSV = '6551071063', 
    @MaCLB = 'STKT',
    @NgayRoiDi = NULL,
    @HinhThucRoi = N'Tự nguyện xin rút',
    @LyDoRoi = N'Bận lịch học tập & thi cử',
    @NguoiQuyetDinhRoi = N'Ban Chủ Nhiệm CLB';

-- Phê duyệt hoạt động:
EXEC sp_DuyetHoatDong @MaHD = 'HD02', @MaCB = 'DTN01', @TrangThaiDuyet = N'Đã duyệt';

-- Điểm danh sinh viên:
EXEC sp_GhiNhanDiemDanh @MaSV = '6551071062', @MaHD = 'HD03', @NgayDiemDanh = '2026-05-15', @VaiTroSuKien = N'Ban Giám khảo', @TrangThaiDiemDanh = N'Có mặt';

-- Xuất báo cáo tổng kết của CLB:
EXEC sp_BaoCaoTongKetCLB @MaCLB = 'CTXH';

-- 4. Kiểm tra các Trigger:
-- Thử thêm sinh viên vào CLB với ngày gia nhập trước ngày thành lập (Trigger sẽ chặn và báo lỗi):
INSERT INTO THAM_GIA (MaSV, MaCLB, NgayGiaNhap, TrangThaiHoatDong) VALUES ('6551071064', 'CTXH', '2000-01-01', N'Đang tham gia');

-- Thử bổ nhiệm chức vụ cho sinh viên chưa tham gia CLB (Trigger sẽ chặn và báo lỗi):
INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem) VALUES ('6551071064', 'GDT', '2024-2025', N'Trưởng ban', '2024-10-01');

SELECT MaHD, TrangThai, NgayKetThuc, NganSachDuKien, NganSachThucTe FROM HOAT_DONG WHERE MaHD IN ('HD02','HD04');
EXEC sp_CapNhatTrangThaiHoatDong;
SELECT MaHD, TrangThai FROM HOAT_DONG WHERE MaHD IN ('HD02','HD04');

EXEC sp_helptext 'sp_CapNhatTrangThaiHoatDong';
SELECT name, is_instead_of_trigger, is_disabled FROM sys.triggers WHERE parent_id = OBJECT_ID('HOAT_DONG');

BEGIN TRAN;
UPDATE HOAT_DONG SET TrangThai = N'Đã hoàn thành' WHERE MaHD = 'HD02';
SELECT MaHD, TrangThai FROM HOAT_DONG WHERE MaHD = 'HD02';
ROLLBACK;

SELECT MaHD FROM HOAT_DONG WHERE TrangThai = N'Đang diễn ra';

BACKUP DATABASE QuanLyCLB_UTC2 TO DISK = 'C:\Backup\QuanLyCLB_truoc_D.bak' WITH INIT;
BACKUP DATABASE QuanLyCLB_UTC2 TO DISK = 'C:\Backup\QuanLyCLB_CHUAN_DEMO.bak' WITH INIT;