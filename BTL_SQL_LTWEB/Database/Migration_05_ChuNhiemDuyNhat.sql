USE QuanLyCLB_UTC2;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =====================================================================================
-- MIGRATION 05: RÀNG BUỘC MỖI CLB TỐI ĐA 1 CHỦ NHIỆM ĐƯƠNG NHIỆM
-- Chạy lặp lại nhiều lần an toàn (IF EXISTS / IF NOT EXISTS)
-- =====================================================================================

-- 1. Kiểm tra dữ liệu hiện có trước khi tạo index
IF EXISTS (
    SELECT MaCLB
    FROM LICH_SU_CHUC_VU
    WHERE ChucVu = N'Chủ nhiệm' AND NgayKetThuc IS NULL
    GROUP BY MaCLB
    HAVING COUNT(*) > 1
)
BEGIN
    SELECT MaCLB, COUNT(*) AS SoChuNhiemDangMo
    FROM LICH_SU_CHUC_VU
    WHERE ChucVu = N'Chủ nhiệm' AND NgayKetThuc IS NULL
    GROUP BY MaCLB
    HAVING COUNT(*) > 1;

    RAISERROR(N'LỖI: Có CLB đang có nhiều hơn 1 Chủ nhiệm đương nhiệm! Vui lòng xử lý dữ liệu trước khi tạo unique index.', 16, 1);
    RETURN;
END;
GO

-- 2. Tạo unique index có điều kiện UX_ChucVu_ChuNhiem
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_ChucVu_ChuNhiem'
      AND object_id = OBJECT_ID('LICH_SU_CHUC_VU')
)
BEGIN
    CREATE UNIQUE INDEX UX_ChucVu_ChuNhiem
    ON LICH_SU_CHUC_VU(MaCLB)
    WHERE ChucVu = N'Chủ nhiệm' AND NgayKetThuc IS NULL;
END;
GO
