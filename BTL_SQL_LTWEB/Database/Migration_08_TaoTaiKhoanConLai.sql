USE QuanLyCLB_UTC2;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =====================================================================================
-- MIGRATION 08: TẠO TÀI KHOẢN CHO CÁC THÀNH VIÊN & CÁN BỘ CÒN LẠI
-- Chạy lặp lại an toàn (chỉ INSERT khi chưa tồn tại), không ghi đè 11 tài khoản demo.
-- Mật khẩu tạm (plaintext = MaSV / MaCB) sẽ được AccountSeeder tự động băm khi khởi động.
-- =====================================================================================
BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Tạo tài khoản SINH_VIEN cho sinh viên đang tham gia ít nhất 1 CLB và chưa có tài khoản theo MaSV
    INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB, BatBuocDoiMatKhau)
    SELECT 
        sv.MaSV,
        sv.MaSV,
        sv.HoTenSV,
        'SINH_VIEN',
        NULL,
        sv.MaSV,
        NULL,
        1
    FROM SINH_VIEN sv
    WHERE EXISTS (
        SELECT 1 
        FROM THAM_GIA tg 
        WHERE tg.MaSV = sv.MaSV AND tg.TrangThaiHoatDong = N'Đang tham gia'
    )
      AND NOT EXISTS (
        SELECT 1 
        FROM TAI_KHOAN tk 
        WHERE tk.MaSV = sv.MaSV
    )
      AND NOT EXISTS (
        SELECT 1 
        FROM TAI_KHOAN tk 
        WHERE tk.TenDangNhap = sv.MaSV
    );

    -- 2. Tạo tài khoản ADMIN cho cán bộ trong CAN_BO chưa có tài khoản theo MaCB
    INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB, BatBuocDoiMatKhau)
    SELECT 
        'cb_' + LOWER(cb.MaCB),
        cb.MaCB,
        cb.HoTen,
        'ADMIN',
        NULL,
        NULL,
        cb.MaCB,
        1
    FROM CAN_BO cb
    WHERE NOT EXISTS (
        SELECT 1 
        FROM TAI_KHOAN tk 
        WHERE tk.MaCB = cb.MaCB
    )
      AND NOT EXISTS (
        SELECT 1 
        FROM TAI_KHOAN tk 
        WHERE tk.TenDangNhap = 'cb_' + LOWER(cb.MaCB)
    );

    COMMIT TRANSACTION;
    PRINT N'Đã tạo tài khoản bổ sung cho thành viên đang sinh hoạt và cán bộ chưa có tài khoản.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@ErrMsg, 16, 1);
END CATCH;
GO
