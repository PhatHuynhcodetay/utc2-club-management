USE QuanLyCLB_UTC2;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =====================================================================================
-- MIGRATION 06: THÊM CỘT BatBuocDoiMatKhau VÀO BẢNG TAI_KHOAN
-- Chạy lặp lại nhiều lần an toàn (kiểm tra COL_LENGTH)
-- =====================================================================================
IF COL_LENGTH('TAI_KHOAN', 'BatBuocDoiMatKhau') IS NULL
BEGIN
    ALTER TABLE TAI_KHOAN
    ADD BatBuocDoiMatKhau BIT NOT NULL
        CONSTRAINT DF_TAI_KHOAN_BatBuocDoiMatKhau DEFAULT 0;
END;
GO
