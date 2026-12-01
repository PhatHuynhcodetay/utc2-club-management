SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

BEGIN TRANSACTION;

-- ==============================================================================
-- SEED 5 SỰ KIỆN CÔNG KHAI SẮP DIỄN RA (12/12/2026 - 17/01/2027) - IDEMPOTENT
-- ==============================================================================

-- 1. HD12: STKT - Cuộc thi Sáng tạo Robocon & Ứng dụng AI Sinh viên UTC2
INSERT INTO HOAT_DONG (
    MaHD, TenHD, LoaiHD, DiaDiem, NgayBatDau, NgayKetThuc,
    NganSachDuKien, NganSachThucTe, NguonKinhPhi, MaCBDuyet, NgayDuyet, TrangThai
)
SELECT
    'HD12',
    N'Cuộc thi Sáng tạo Robocon & Ứng dụng AI Sinh viên UTC2',
    N'Học thuật',
    N'Hội trường C1',
    CAST('2026-12-12' AS DATE),
    CAST('2026-12-12' AS DATE),
    12000000,
    NULL,
    N'Ngân sách Đoàn - Hội & Tài trợ doanh nghiệp',
    'DTN01',
    CAST('2026-12-01' AS DATE),
    N'Sắp diễn ra'
WHERE NOT EXISTS (SELECT 1 FROM HOAT_DONG WHERE MaHD = 'HD12');

INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
SELECT 'STKT', 'HD12', N'Trưởng ban tổ chức'
WHERE NOT EXISTS (SELECT 1 FROM TO_CHUC WHERE MaCLB = 'STKT' AND MaHD = 'HD12');

-- 2. HD13: CTXH - Chiến dịch Xuân Tình Nguyện & Ngày hội Hiến máu Nhân đạo 2027
INSERT INTO HOAT_DONG (
    MaHD, TenHD, LoaiHD, DiaDiem, NgayBatDau, NgayKetThuc,
    NganSachDuKien, NganSachThucTe, NguonKinhPhi, MaCBDuyet, NgayDuyet, TrangThai
)
SELECT
    'HD13',
    N'Chiến dịch Xuân Tình Nguyện & Ngày hội Hiến máu Nhân đạo 2027',
    N'Tình nguyện',
    N'Sảnh E - Cơ sở chính',
    CAST('2026-12-19' AS DATE),
    CAST('2026-12-20' AS DATE),
    15000000,
    NULL,
    N'Quỹ Đoàn - Hội & Vận động xã hội hóa',
    'HSV01',
    CAST('2026-12-01' AS DATE),
    N'Sắp diễn ra'
WHERE NOT EXISTS (SELECT 1 FROM HOAT_DONG WHERE MaHD = 'HD13');

INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
SELECT 'CTXH', 'HD13', N'Trưởng ban tổ chức'
WHERE NOT EXISTS (SELECT 1 FROM TO_CHUC WHERE MaCLB = 'CTXH' AND MaHD = 'HD13');

-- 3. HD14: GUITAR (Trưởng BTC) & GDT (Đơn vị phối hợp) - Đêm nhạc Acoustic Chào Năm Mới
INSERT INTO HOAT_DONG (
    MaHD, TenHD, LoaiHD, DiaDiem, NgayBatDau, NgayKetThuc,
    NganSachDuKien, NganSachThucTe, NguonKinhPhi, MaCBDuyet, NgayDuyet, TrangThai
)
SELECT
    'HD14',
    N'Đêm nhạc Acoustic Chào Năm Mới – Giai Điệu Mùa Đông',
    N'Văn nghệ',
    N'Sân khấu ngoài trời KTX UTC2',
    CAST('2026-12-26' AS DATE),
    CAST('2026-12-26' AS DATE),
    9500000,
    NULL,
    N'Quỹ CLB & Tài trợ sinh viên',
    'DTN01',
    CAST('2026-12-01' AS DATE),
    N'Sắp diễn ra'
WHERE NOT EXISTS (SELECT 1 FROM HOAT_DONG WHERE MaHD = 'HD14');

INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
SELECT 'GUITAR', 'HD14', N'Trưởng ban tổ chức'
WHERE NOT EXISTS (SELECT 1 FROM TO_CHUC WHERE MaCLB = 'GUITAR' AND MaHD = 'HD14');

INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
SELECT 'GDT', 'HD14', N'Đơn vị phối hợp'
WHERE NOT EXISTS (SELECT 1 FROM TO_CHUC WHERE MaCLB = 'GDT' AND MaHD = 'HD14');

-- 4. HD15: TA - Workshop Hùng biện Tiếng Anh & Chinh phục Phỏng vấn Doanh nghiệp
INSERT INTO HOAT_DONG (
    MaHD, TenHD, LoaiHD, DiaDiem, NgayBatDau, NgayKetThuc,
    NganSachDuKien, NganSachThucTe, NguonKinhPhi, MaCBDuyet, NgayDuyet, TrangThai
)
SELECT
    'HD15',
    N'Workshop Hùng biện Tiếng Anh & Chinh phục Phỏng vấn Doanh nghiệp',
    N'Học thuật',
    N'Phòng Hội thảo B201',
    CAST('2027-01-09' AS DATE),
    CAST('2027-01-09' AS DATE),
    4500000,
    NULL,
    N'Quỹ CLB Tiếng Anh',
    'HSV01',
    CAST('2026-12-01' AS DATE),
    N'Sắp diễn ra'
WHERE NOT EXISTS (SELECT 1 FROM HOAT_DONG WHERE MaHD = 'HD15');

INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
SELECT 'TA', 'HD15', N'Trưởng ban tổ chức'
WHERE NOT EXISTS (SELECT 1 FROM TO_CHUC WHERE MaCLB = 'TA' AND MaHD = 'HD15');

-- 5. HD16: THETHAO - Giải Cầu lông & Bóng chuyền Sinh viên Mở rộng UTC2 2027
INSERT INTO HOAT_DONG (
    MaHD, TenHD, LoaiHD, DiaDiem, NgayBatDau, NgayKetThuc,
    NganSachDuKien, NganSachThucTe, NguonKinhPhi, MaCBDuyet, NgayDuyet, TrangThai
)
SELECT
    'HD16',
    N'Giải Cầu lông & Bóng chuyền Sinh viên Mở rộng UTC2 2027',
    N'Thể thao',
    N'Nhà thi đấu Đa năng UTC2',
    CAST('2027-01-16' AS DATE),
    CAST('2027-01-17' AS DATE),
    18000000,
    NULL,
    N'Ngân sách Hội Sinh viên & Quỹ CLB',
    'DTN01',
    CAST('2026-12-01' AS DATE),
    N'Sắp diễn ra'
WHERE NOT EXISTS (SELECT 1 FROM HOAT_DONG WHERE MaHD = 'HD16');

INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
SELECT 'THETHAO', 'HD16', N'Trưởng ban tổ chức'
WHERE NOT EXISTS (SELECT 1 FROM TO_CHUC WHERE MaCLB = 'THETHAO' AND MaHD = 'HD16');

COMMIT TRANSACTION;
GO
