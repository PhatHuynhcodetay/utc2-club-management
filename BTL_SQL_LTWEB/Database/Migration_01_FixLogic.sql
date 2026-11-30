-- =====================================================================================
-- Migration_01_FixLogic.sql
-- Mục đích: Sửa các lỗi logic nghiệp vụ theo yêu cầu PHẦN A
-- Tương thích: Chạy lại nhiều lần an toàn (CREATE OR ALTER, IF NOT EXISTS)
-- =====================================================================================

USE QuanLyCLB_UTC2;
GO

-- -------------------------------------------------------------------------------------
-- A1. sp_DuyetHoatDong:
-- - Chỉ cho duyệt/từ chối khi hoạt động đang "Chờ duyệt"
-- - Khi @TrangThaiDuyet = N'Đã duyệt' -> TrangThai = N'Sắp diễn ra'
-- - Khi @TrangThaiDuyet = N'Từ chối' -> TrangThai = N'Từ chối'
-- -------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_DuyetHoatDong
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

    -- Kiểm tra trạng thái hiện tại: chỉ cho duyệt/từ chối khi đang "Chờ duyệt"
    IF (SELECT TrangThai FROM HOAT_DONG WHERE MaHD = @MaHD) <> N'Chờ duyệt'
    BEGIN
        RAISERROR(N'LỖI: Chỉ duyệt được hoạt động đang ở trạng thái "Chờ duyệt"!', 16, 1);
        RETURN;
    END;

    DECLARE @TrangThaiMoi NVARCHAR(50) = CASE 
        WHEN @TrangThaiDuyet = N'Đã duyệt' THEN N'Sắp diễn ra'
        ELSE N'Từ chối'
    END;

    UPDATE HOAT_DONG
    SET TrangThai = @TrangThaiMoi,
        MaCBDuyet = @MaCB,
        NgayDuyet = CAST(GETDATE() AS DATE)
    WHERE MaHD = @MaHD;

    PRINT N'Cập nhật duyệt hoạt động ' + @MaHD + N' thành công! Trạng thái: ' + @TrangThaiMoi;
END;
GO

-- -------------------------------------------------------------------------------------
-- A2. sp_CapNhatTrangThaiHoatDong:
-- - Tự động cập nhật trạng thái theo ngày hiện tại (GETDATE):
--   + Sắp diễn ra / Đã duyệt:
--       * Nếu hôm nay < NgayBatDau: giữ "Sắp diễn ra"
--       * Nếu hôm nay >= NgayBatDau và (hôm nay <= NgayKetThuc HOẶC NganSachThucTe IS NULL): "Đang diễn ra"
--       * Nếu hôm nay > NgayKetThuc và NganSachThucTe IS NOT NULL: "Đã hoàn thành"
--   + Đang diễn ra:
--       * Nếu hôm nay > NgayKetThuc và NganSachThucTe IS NOT NULL: "Đã hoàn thành"
--       * Nếu hôm nay > NgayKetThuc và NganSachThucTe IS NULL: giữ "Đang diễn ra" (chờ quyết toán)
--   + Không đụng tới Chờ duyệt / Từ chối / Đã hủy
-- -------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_CapNhatTrangThaiHoatDong
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    -- 1. Cập nhật các hoạt động đang ở trạng thái 'Sắp diễn ra' hoặc 'Đã duyệt'
    UPDATE HOAT_DONG
    SET TrangThai = CASE 
        WHEN @Today > NgayKetThuc AND NganSachThucTe IS NOT NULL THEN N'Đã hoàn thành'
        WHEN @Today >= NgayBatDau THEN N'Đang diễn ra'
        ELSE N'Sắp diễn ra'
    END
    WHERE TrangThai IN (N'Sắp diễn ra', N'Đã duyệt');

    -- 2. Cập nhật các hoạt động đang ở trạng thái 'Đang diễn ra' sang 'Đã hoàn thành' (khi đã kết thúc và có ngân sách thực tế)
    UPDATE HOAT_DONG
    SET TrangThai = N'Đã hoàn thành'
    WHERE TrangThai = N'Đang diễn ra'
      AND @Today > NgayKetThuc
      AND NganSachThucTe IS NOT NULL;
END;
GO

-- -------------------------------------------------------------------------------------
-- A2 (tiếp). Cập nhật View v_TheoDoiHoatDongSuKien:
-- Thêm cột CanQuyetToan (BIT): Sự kiện đã qua ngày kết thúc mà chưa có NganSachThucTe (giữ Đang diễn ra)
-- -------------------------------------------------------------------------------------
CREATE OR ALTER VIEW v_TheoDoiHoatDongSuKien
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
    ISNULL(dd.SoLuotCoMat, 0) AS SoLuotCoMat,
    CASE 
        WHEN hd.TrangThai = N'Đang diễn ra' AND CAST(GETDATE() AS DATE) > hd.NgayKetThuc AND hd.NganSachThucTe IS NULL 
        THEN CAST(1 AS BIT) 
        ELSE CAST(0 AS BIT) 
    END AS CanQuyetToan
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

-- -------------------------------------------------------------------------------------
-- A3. Cập nhật View v_ThongKeTongQuanCLB và Function fn_TongKinhPhiThucTeCLB:
-- Chỉ tính hoạt động TrangThai = N'Đã hoàn thành' (COUNT(DISTINCT tc.MaHD))
-- -------------------------------------------------------------------------------------
CREATE OR ALTER VIEW v_ThongKeTongQuanCLB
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
    SELECT tc.MaCLB, COUNT(DISTINCT tc.MaHD) AS SoHoatDongToChuc, SUM(ISNULL(h.NganSachThucTe, 0)) AS TongKinhPhiThucTe
    FROM TO_CHUC tc
    JOIN HOAT_DONG h ON tc.MaHD = h.MaHD
    WHERE h.TrangThai = N'Đã hoàn thành'
    GROUP BY tc.MaCLB
) hd ON c.MaCLB = hd.MaCLB;
GO

CREATE OR ALTER FUNCTION fn_TongKinhPhiThucTeCLB (@MaCLB VARCHAR(15))
RETURNS DECIMAL(15, 0)
AS
BEGIN
    DECLARE @TongTien DECIMAL(15, 0);
    SELECT @TongTien = SUM(ISNULL(hd.NganSachThucTe, 0))
    FROM TO_CHUC tc
    JOIN HOAT_DONG hd ON tc.MaHD = hd.MaHD
    WHERE tc.MaCLB = @MaCLB
      AND hd.TrangThai = N'Đã hoàn thành';
    RETURN ISNULL(@TongTien, 0);
END;
GO

-- -------------------------------------------------------------------------------------
-- A4. Unique index có điều kiện trên THAM_GIA(MaSV, MaCLB) WHERE TrangThaiHoatDong = N'Đang tham gia'
-- -------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_ThamGia_Dang' AND object_id = OBJECT_ID('THAM_GIA'))
BEGIN
    CREATE UNIQUE INDEX UX_ThamGia_Dang 
    ON THAM_GIA(MaSV, MaCLB) 
    WHERE TrangThaiHoatDong = N'Đang tham gia';
END;
GO

-- -------------------------------------------------------------------------------------
-- A5. sp_ThemThanhVienCLB: Tính NhiemKy theo năm học
-- Nếu tháng >= 8 thì "Y-(Y+1)", ngược lại "(Y-1)-Y"
-- -------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_ThemThanhVienCLB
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

        -- Tự động thêm chức vụ Thành viên vào LICH_SU_CHUC_VU với NhiemKy tính theo năm học (tháng >= 8 thì Y-Y+1, ngược lại Y-1-Y)
        DECLARE @Nam INT = YEAR(@NgayGiaNhap);
        DECLARE @Thang INT = MONTH(@NgayGiaNhap);
        DECLARE @NhiemKy VARCHAR(20) = CASE 
            WHEN @Thang >= 8 THEN CAST(@Nam AS VARCHAR(4)) + '-' + CAST(@Nam + 1 AS VARCHAR(4))
            ELSE CAST(@Nam - 1 AS VARCHAR(4)) + '-' + CAST(@Nam AS VARCHAR(4))
        END;
        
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

-- -------------------------------------------------------------------------------------
-- Chuẩn hóa dữ liệu hiện có bằng cách chạy sp_CapNhatTrangThaiHoatDong một lần
-- -------------------------------------------------------------------------------------
EXEC sp_CapNhatTrangThaiHoatDong;
GO
