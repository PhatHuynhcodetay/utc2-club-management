USE QuanLyCLB_UTC2;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =====================================================================================
-- MIGRATION 07: BỔ NHIỆM CHỦ NHIỆM & ĐỒNG BỘ TÀI KHOẢN CHU_NHIEM CHO 8 CLB CÒN LẠI
-- An toàn (idempotent): chạy lại nhiều lần không lỗi, tuân thủ UX_ChucVu_ChuNhiem & Trigger
-- Mật khẩu mặc định: 123456 (đã băm chuẩn ASP.NET Core Identity PasswordHasher V3)
-- =====================================================================================
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @NgayBoNhiem DATE = CAST(GETDATE() AS DATE);
    DECLARE @NhiemKy VARCHAR(20) = '2026-2027';

    DECLARE @DanhSachBoNhiem TABLE (
        MaCLB VARCHAR(15),
        MaSV VARCHAR(15),
        TenDangNhap VARCHAR(50),
        HoTenCN NVARCHAR(100),
        MatKhauHash VARCHAR(255)
    );

    INSERT INTO @DanhSachBoNhiem (MaCLB, MaSV, TenDangNhap, HoTenCN, MatKhauHash)
    VALUES
        ('CTV',      '6551071032', 'cn_ctv',      N'CN Hoàng Quốc Huy',  'AQAAAAEAAYagAAAAELxZCcgRrSWK2x/OaDHpB1teSPd6TP0gVau+W8kWSFs3+JXgfX79o6ROWAoYBtKuRg=='),
        ('CTXH',     '6551071001', 'cn_ctxh',     N'CN Nguyễn Văn An',    'AQAAAAEAAYagAAAAEMFFXEj6/tpkIoHIl0q2BpOgrkdPmAJiNNrp8XwozYW4ZmDC6Kfo1EMhmMKcYSZdtg=='),
        ('GUITAR',   '6551071017', 'cn_guitar',   N'CN Bùi Mỹ Duyên',     'AQAAAAEAAYagAAAAEKPYZhaa45+LOa4UEGAWyzhOV/yUNySVt+BGQ1wo3ack3oFXecf713AskptzcaUAbA=='),
        ('HANDMADE', '6551071030', 'cn_handmade', N'CN Lê Thái Hòa',      'AQAAAAEAAYagAAAAELY8rGNx18ZrxSCnM3v/FZQ6QQvsnLK+UPLkqy2XyqDVzy0fgWMttH+WhTD/QUf9Sg=='),
        ('KYNANG',   '6551071099', 'cn_kynang',   N'CN Đỗ Thái Yên',      'AQAAAAEAAYagAAAAEJGlIV/tx8XpvoUlaTSrUTtaE75PGLMKh8V9nNJKZEYZEBptbfSup2hGHiWjpqcSiA=='),
        ('STKT',     '6551071062', 'cn_stkt',     N'CN Huỳnh Tấn Phát',   'AQAAAAEAAYagAAAAEJEd0OT8bOB4iGJZ9ukOhc6/APJard7Buvcq4botklUL11PwIK8TTrbzgHKppivOOw=='),
        ('TA',       '6551071100', 'cn_ta',       N'CN Nguyễn Như Ý',     'AQAAAAEAAYagAAAAEGFoGsPd/Ig9957ZYzFJtMXnBurJGIyzJ8dU9OIZ573d+jVhGeDVU5+YV4I12/u2iA=='),
        ('THETHAO',  '6551071029', 'cn_thethao',  N'CN Trần Mai Hoa',     'AQAAAAEAAYagAAAAEK36/njX4L+XykoChKEKbeEQfsNowPsgVhEu8nvLJnE/Ods8VT7klY6y29ea08rgKg==');

    DECLARE @MaCLB VARCHAR(15), @MaSV VARCHAR(15), @TenDangNhap VARCHAR(50), @HoTenCN NVARCHAR(100), @MatKhauHash VARCHAR(255);

    DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
        SELECT MaCLB, MaSV, TenDangNhap, HoTenCN, MatKhauHash FROM @DanhSachBoNhiem;

    OPEN cur;
    FETCH NEXT FROM cur INTO @MaCLB, @MaSV, @TenDangNhap, @HoTenCN, @MatKhauHash;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Kiểm tra sinh viên đang tham gia CLB và xếp loại hợp lệ trước khi bổ nhiệm
        IF EXISTS (
            SELECT 1 FROM THAM_GIA
            WHERE MaSV = @MaSV AND MaCLB = @MaCLB
              AND TrangThaiHoatDong = N'Đang tham gia'
              AND ISNULL(XepLoai, N'') <> N'Kém'
        )
        BEGIN
            -- 1. Chỉ bổ nhiệm nếu CLB chưa có Chủ nhiệm đương nhiệm
            IF NOT EXISTS (
                SELECT 1 FROM LICH_SU_CHUC_VU
                WHERE MaCLB = @MaCLB AND ChucVu = N'Chủ nhiệm' AND NgayKetThuc IS NULL
            )
            BEGIN
                -- Đóng chức vụ cũ của sinh viên này tại CLB (nếu khác nhiệm kỳ 2026-2027)
                UPDATE LICH_SU_CHUC_VU
                SET NgayKetThuc = @NgayBoNhiem
                WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NgayKetThuc IS NULL AND NhiemKy <> @NhiemKy;

                IF EXISTS (SELECT 1 FROM LICH_SU_CHUC_VU WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy)
                BEGIN
                    UPDATE LICH_SU_CHUC_VU
                    SET ChucVu = N'Chủ nhiệm',
                        NgayBoNhiem = @NgayBoNhiem,
                        NgayKetThuc = NULL
                    WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy;
                END
                ELSE
                BEGIN
                    INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem, NgayKetThuc)
                    VALUES (@MaSV, @MaCLB, @NhiemKy, N'Chủ nhiệm', @NgayBoNhiem, NULL);
                END;
            END;

            -- 2. Tạo tài khoản CHU_NHIEM nếu CLB chưa có tài khoản quản trị và chưa trùng TenDangNhap
            IF NOT EXISTS (SELECT 1 FROM TAI_KHOAN WHERE TenDangNhap = @TenDangNhap)
               AND NOT EXISTS (SELECT 1 FROM TAI_KHOAN WHERE MaCLB = @MaCLB AND VaiTro = 'CHU_NHIEM')
            BEGIN
                INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB, BatBuocDoiMatKhau)
                VALUES (@TenDangNhap, @MatKhauHash, @HoTenCN, 'CHU_NHIEM', @MaCLB, @MaSV, NULL, 0);
            END;
        END;

        FETCH NEXT FROM cur INTO @MaCLB, @MaSV, @TenDangNhap, @HoTenCN, @MatKhauHash;
    END;

    CLOSE cur;
    DEALLOCATE cur;

    COMMIT TRANSACTION;
    PRINT N'Bổ nhiệm và đồng bộ tài khoản Chủ nhiệm cho 8 CLB hoàn tất!';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@ErrMsg, 16, 1);
END CATCH;
GO
