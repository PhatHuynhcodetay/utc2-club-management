USE QuanLyCLB_UTC2;
GO

-- =====================================================================================
-- MIGRATION 03: TINH CHỈNH STORED PROCEDURES
-- Chạy lặp lại nhiều lần không lỗi (CREATE OR ALTER)
-- =====================================================================================

-- -------------------------------------------------------------------------------------
-- 1. sp_CapNhatTrangThaiHoatDong:
-- Một câu UPDATE dùng CTE tính trạng thái mới cho các dòng 'Sắp diễn ra', 'Đã duyệt',
-- 'Đang diễn ra' và chỉ cập nhật dòng có TrangThai <> trạng thái mới.
-- -------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_CapNhatTrangThaiHoatDong
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);

    WITH CTE_TrangThaiMoi AS (
        SELECT 
            MaHD,
            TrangThai,
            CASE 
                WHEN @Today > NgayKetThuc AND NganSachThucTe IS NOT NULL THEN N'Đã hoàn thành'
                WHEN @Today >= NgayBatDau THEN N'Đang diễn ra'
                ELSE N'Sắp diễn ra'
            END AS TrangThaiMoi
        FROM HOAT_DONG
        WHERE TrangThai IN (N'Sắp diễn ra', N'Đã duyệt', N'Đang diễn ra')
    )
    UPDATE CTE_TrangThaiMoi
    SET TrangThai = TrangThaiMoi
    WHERE TrangThai <> TrangThaiMoi;
END;
GO

-- -------------------------------------------------------------------------------------
-- 2. sp_ThemThanhVienCLB:
-- Nếu thành viên không có dòng LICH_SU_CHUC_VU đang mở (NgayKetThuc IS NULL) tại CLB đó
-- thì thêm dòng "Thành viên" mới (kiểm tra theo dòng đang mở, không theo NhiemKy).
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

        -- Tính NhiemKy theo năm học (tháng >= 8 thì Y-Y+1, ngược lại Y-1-Y)
        DECLARE @Nam INT = YEAR(@NgayGiaNhap);
        DECLARE @Thang INT = MONTH(@NgayGiaNhap);
        DECLARE @NhiemKy VARCHAR(20) = CASE 
            WHEN @Thang >= 8 THEN CAST(@Nam AS VARCHAR(4)) + '-' + CAST(@Nam + 1 AS VARCHAR(4))
            ELSE CAST(@Nam - 1 AS VARCHAR(4)) + '-' + CAST(@Nam AS VARCHAR(4))
        END;

        -- Kiểm tra theo dòng đang mở (NgayKetThuc IS NULL)
        IF NOT EXISTS (SELECT 1 FROM LICH_SU_CHUC_VU WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NgayKetThuc IS NULL)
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

EXEC sp_CapNhatTrangThaiHoatDong;
GO
