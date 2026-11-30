-- =====================================================================================
-- Migration_02_BoNhiemChuNhiemGDT.sql
-- Mục đích: Bổ nhiệm sinh viên Lê Thị Ngọc Ánh (6551071003) làm Chủ nhiệm CLB GDT,
--           đồng bộ tài khoản bcn_gdt theo quyết định hạng mục A6.
-- Đảm bảo: Chạy lặp lại an toàn (Idempotent), bọc trong một transaction.
-- =====================================================================================

USE QuanLyCLB_UTC2;
GO

BEGIN TRANSACTION;
BEGIN TRY
    DECLARE @MaSV VARCHAR(15) = '6551071003';
    DECLARE @MaCLB VARCHAR(15) = 'GDT';
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    DECLARE @NhiemKy VARCHAR(20) = '2026-2027';

    -- 1. Đóng dòng chức vụ "Thành viên" đang mở của 6551071003 tại GDT (NgayKetThuc = hôm nay)
    UPDATE LICH_SU_CHUC_VU
    SET NgayKetThuc = @Today
    WHERE MaSV = @MaSV 
      AND MaCLB = @MaCLB 
      AND ChucVu = N'Thành viên' 
      AND NgayKetThuc IS NULL;

    -- 2. Thêm hoặc cập nhật dòng chức vụ "Chủ nhiệm" với NhiemKy = '2026-2027', NgayBoNhiem = hôm nay, NgayKetThuc NULL
    IF EXISTS (
        SELECT 1 
        FROM LICH_SU_CHUC_VU 
        WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy
    )
    BEGIN
        UPDATE LICH_SU_CHUC_VU
        SET ChucVu = N'Chủ nhiệm',
            NgayBoNhiem = @Today,
            NgayKetThuc = NULL
        WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy;
    END
    ELSE
    BEGIN
        INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem, NgayKetThuc)
        VALUES (@MaSV, @MaCLB, @NhiemKy, N'Chủ nhiệm', @Today, NULL);
    END;

    -- 3. Cập nhật TAI_KHOAN bcn_gdt: đổi HoTen thành N'CN Lê Thị Ngọc Ánh', đặt MaSV = '6551071003'
    -- Giữ nguyên TenDangNhap, MatKhau, VaiTro, MaCLB
    UPDATE TAI_KHOAN
    SET HoTen = N'CN Lê Thị Ngọc Ánh',
        MaSV = @MaSV
    WHERE TenDangNhap = 'bcn_gdt';

    COMMIT TRANSACTION;
    PRINT N'Bổ nhiệm Chủ nhiệm CLB GDT và đồng bộ tài khoản bcn_gdt thành công!';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@ErrMsg, 16, 1);
END CATCH;
GO
