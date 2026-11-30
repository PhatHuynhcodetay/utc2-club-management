USE QuanLyCLB_UTC2;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =====================================================================================
-- MIGRATION 04: HỖ TRỢ TÁI GIA NHẬP CLB TRONG CÙNG NHIỆM KỲ
-- Thứ tự chạy: sau Migration_03_TinhChinh.sql
-- Chạy lặp lại nhiều lần an toàn (CREATE OR ALTER)
-- =====================================================================================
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

    -- Kiểm tra trùng khóa chính THAM_GIA(MaSV, MaCLB, NgayGiaNhap) nếu tái gia nhập đúng cùng ngày
    IF EXISTS (SELECT 1 FROM THAM_GIA WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NgayGiaNhap = @NgayGiaNhap)
    BEGIN
        RAISERROR(N'Lỗi: Sinh viên %s đã có lịch sử gia nhập CLB %s vào đúng ngày này. Vui lòng chọn ngày gia nhập khác!', 16, 1, @MaSV, @MaCLB);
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

        -- Đảm bảo đóng bất kỳ dòng chức vụ nào khác đang mở của thành viên tại CLB này
        UPDATE LICH_SU_CHUC_VU
        SET NgayKetThuc = @NgayGiaNhap
        WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NgayKetThuc IS NULL AND NhiemKy <> @NhiemKy;

        -- Nếu đã có dòng (MaSV, MaCLB, NhiemKy) thì UPDATE mở lại, ngược lại mới INSERT
        IF EXISTS (SELECT 1 FROM LICH_SU_CHUC_VU WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy)
        BEGIN
            UPDATE LICH_SU_CHUC_VU
            SET ChucVu = N'Thành viên',
                NgayBoNhiem = @NgayGiaNhap,
                NgayKetThuc = NULL
            WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy;
        END
        ELSE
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
