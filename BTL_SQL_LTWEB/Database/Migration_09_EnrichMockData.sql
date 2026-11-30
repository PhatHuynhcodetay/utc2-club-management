SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

BEGIN TRANSACTION;

-- ==============================================================================
-- 1. LÀM GIÀU NỘI DUNG GIỚI THIỆU CHO 9 CLB / ĐỘI / NHÓM (CLB_DOI_NHOM)
-- ==============================================================================
UPDATE CLB_DOI_NHOM
SET MucDich = N'Câu lạc bộ Giai Điệu Trẻ UTC2 là mái nhà chung dành cho sinh viên yêu thích ca hát, nhảy hiện đại và biểu diễn nghệ thuật sân khấu tại Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. Hàng năm, CLB tổ chức các chương trình văn nghệ chào tân sinh viên, hội diễn văn nghệ truyền thống và đêm nhạc gây quỹ sinh viên. Tham gia CLB giúp các bạn rèn luyện bản lĩnh sân khấu, kỹ năng làm việc nhóm và lan tỏa đời sống tinh thần sôi nổi trong toàn trường.'
WHERE MaCLB = 'GDT';

UPDATE CLB_DOI_NHOM
SET MucDich = N'Đội Công tác Xã hội UTC2 tiên phong trong các hoạt động thiện nguyện, hỗ trợ cộng đồng và chiến dịch tình nguyện vì an sinh xã hội tại Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. Đội thường xuyên triển khai các chương trình Xuân Tình Nguyện, Mùa Hè Xanh, hiến máu nhân đạo và thăm hỏi mái ấm tình thương. Môi trường sinh hoạt giàu tính nhân văn giúp sinh viên rèn luyện tinh thần trách nhiệm, sự sẻ chia và kỹ năng tổ chức sự kiện cộng đồng.'
WHERE MaCLB = 'CTXH';

UPDATE CLB_DOI_NHOM
SET MucDich = N'Đội Cộng tác viên Đoàn - Hội UTC2 là lực lượng nòng cốt hỗ trợ công tác truyền thông, điều phối sự kiện và tổ chức các ngày hội lớn của Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. Đội đảm nhận vai trò hậu cần, lễ tân, dẫn chương trình và kết nối tân sinh viên trong các dịp nhập học và ngày hội tuyển thành viên. Sinh hoạt tại Đội giúp sinh viên nâng cao kỹ năng giao tiếp, xử lý tình huống linh hoạt và tác phong làm việc chuyên nghiệp.'
WHERE MaCLB = 'CTV';

UPDATE CLB_DOI_NHOM
SET MucDich = N'Câu lạc bộ Guitar UTC2 quy tụ những sinh viên đam mê nhạc cụ mộc, hòa tấu acoustic và sáng tác âm nhạc trẻ trung tại Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. CLB duy trì các buổi sinh hoạt giao lưu định kỳ, lớp hướng dẫn đệm hát cơ bản cho tân sinh viên và các đêm nhạc Acoustic kết nối cộng đồng yêu nhạc. Đây là không gian lý tưởng để sinh viên giải tỏa áp lực học tập, phát triển năng khiếu âm nhạc và gắn kết tình bạn.'
WHERE MaCLB = 'GUITAR';

UPDATE CLB_DOI_NHOM
SET MucDich = N'Câu lạc bộ Tình nguyện Handmade UTC2 kết hợp giữa sáng tạo thủ công mỹ nghệ và các hoạt động gây quỹ thiện nguyện ý nghĩa dành cho sinh viên Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. Các thành viên cùng nhau thiết kế thiệp, phụ kiện, sản phẩm tái chế thân thiện môi trường để trưng bày và gây quỹ trong các dịp lễ hội sinh viên. Tham gia CLB giúp rèn luyện sự khéo léo, tư duy thẩm mỹ và tinh thần cống hiến vì cộng đồng.'
WHERE MaCLB = 'HANDMADE';

UPDATE CLB_DOI_NHOM
SET MucDich = N'Câu lạc bộ Kỹ năng UTC2 tập trung đào tạo và thực hành các kỹ năng mềm thiết yếu như thuyết trình, làm việc nhóm, quản lý thời gian và tư duy phản biện cho sinh viên Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. Hàng năm, CLB tổ chức nhiều workshop chuyên đề, tọa đàm định hướng nghề nghiệp và các sân chơi rèn luyện kỹ năng sinh tồn, sinh hoạt tập thể. Môi trường năng động tại CLB giúp sinh viên tự tin hơn trong học tập và sẵn sàng hội nhập thị trường lao động.'
WHERE MaCLB = 'KYNANG';

UPDATE CLB_DOI_NHOM
SET MucDich = N'Câu lạc bộ Sáng tạo Kỹ thuật UTC2 là sân chơi học thuật và nghiên cứu ứng dụng dành cho sinh viên yêu thích công nghệ, lập trình, tự động hóa và thiết kế kỹ thuật tại Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. CLB thường xuyên tổ chức các buổi chia sẻ kiến thức chuyên môn, hội thảo công nghệ mới và hỗ trợ sinh viên tham gia các cuộc thi học thuật, nghiên cứu khoa học các cấp. Tham gia CLB giúp sinh viên cọ xát thực tế, phát triển tư duy đổi mới sáng tạo và kết nối đội nhóm dự án.'
WHERE MaCLB = 'STKT';

UPDATE CLB_DOI_NHOM
SET MucDich = N'Câu lạc bộ Tiếng Anh UTC2 tạo dựng môi trường giao tiếp ngoại ngữ cởi mở, giúp sinh viên Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM nâng cao phản xạ nghe nói và sự tự tin khi sử dụng tiếng Anh. CLB tổ chức các buổi sinh hoạt Speaking Club theo chủ đề hàng tuần, cuộc thi hùng biện và giao lưu văn hóa quốc tế dành cho toàn thể sinh viên. Sinh hoạt thường xuyên tại CLB là bước đệm vững chắc hỗ trợ sinh viên chinh phục chuẩn đầu ra ngoại ngữ và cơ hội nghề nghiệp.'
WHERE MaCLB = 'TA';

UPDATE CLB_DOI_NHOM
SET MucDich = N'Câu lạc bộ Thể thao UTC2 là nơi kết nối niềm đam mê rèn luyện thể chất với các bộ môn bóng đá, bóng chuyền, cầu lông và điền kinh tại Phân hiệu Trường Đại học Giao thông Vận tải tại TP.HCM. Hàng năm, CLB phối hợp tổ chức giải thể thao truyền thống, hội thao sinh viên và tuyển chọn lực lượng tham gia các giải đấu giao hữu liên trường. Hoạt động tại CLB giúp sinh viên nâng cao sức khỏe, rèn luyện tinh thần đồng đội và ý chí thi đấu cao thượng.'
WHERE MaCLB = 'THETHAO';

-- ==============================================================================
-- 2. PHÂN BỔ TOÀN BỘ SINH VIÊN CHƯA THAM GIA CLB VÀO THAM_GIA (IDEMPOTENT)
-- ==============================================================================
IF OBJECT_ID('tempdb..#ClubIndex') IS NOT NULL DROP TABLE #ClubIndex;
CREATE TABLE #ClubIndex (
    Idx INT PRIMARY KEY,
    MaCLB VARCHAR(15) NOT NULL,
    NgayThanhLap DATE NOT NULL
);

INSERT INTO #ClubIndex (Idx, MaCLB, NgayThanhLap)
SELECT
    ROW_NUMBER() OVER (ORDER BY MaCLB) - 1,
    MaCLB,
    NgayThanhLap
FROM CLB_DOI_NHOM;

IF OBJECT_ID('tempdb..#UnassignedStudents') IS NOT NULL DROP TABLE #UnassignedStudents;
SELECT
    sv.MaSV,
    ABS(CHECKSUM(sv.MaSV)) AS Hash1,
    ABS(CHECKSUM(sv.MaSV + '_CLB2')) AS Hash2,
    ABS(CHECKSUM(sv.MaSV + '_ST')) AS HashStatus,
    ABS(CHECKSUM(sv.MaSV + '_XL')) AS HashXepLoai
INTO #UnassignedStudents
FROM SINH_VIEN sv
WHERE NOT EXISTS (
    SELECT 1 FROM THAM_GIA tg WHERE tg.MaSV = sv.MaSV
);

IF OBJECT_ID('tempdb..#NewParticipations') IS NOT NULL DROP TABLE #NewParticipations;
CREATE TABLE #NewParticipations (
    MaSV VARCHAR(15) NOT NULL,
    MaCLB VARCHAR(15) NOT NULL,
    NgayGiaNhap DATE NOT NULL,
    NgayRoiDi DATE NULL,
    TrangThaiHoatDong NVARCHAR(30) NOT NULL,
    XepLoai NVARCHAR(30) NOT NULL,
    HinhThucRoi NVARCHAR(50) NULL,
    LyDoRoi NVARCHAR(500) NULL,
    NguoiQuyetDinhRoi NVARCHAR(100) NULL,
    ChucVu NVARCHAR(50) NOT NULL
);

;WITH RawPairs AS (
    -- CLB thứ nhất cho 100% sinh viên chưa tham gia
    SELECT
        u.MaSV,
        c1.MaCLB,
        c1.NgayThanhLap,
        u.HashStatus,
        u.HashXepLoai,
        ABS(CHECKSUM(u.MaSV + c1.MaCLB + '_CV')) AS HashChucVu,
        1 AS ThuTuCLB
    FROM #UnassignedStudents u
    JOIN #ClubIndex c1 ON c1.Idx = (u.Hash1 % 9)

    UNION ALL

    -- CLB thứ hai cho khoảng 15% sinh viên
    SELECT
        u.MaSV,
        c2.MaCLB,
        c2.NgayThanhLap,
        ABS(CHECKSUM(u.MaSV + '_ST2')) AS HashStatus,
        ABS(CHECKSUM(u.MaSV + '_XL2')) AS HashXepLoai,
        ABS(CHECKSUM(u.MaSV + c2.MaCLB + '_CV2')) AS HashChucVu,
        2 AS ThuTuCLB
    FROM #UnassignedStudents u
    JOIN #ClubIndex c2 ON c2.Idx = ((u.Hash1 % 9 + 1 + (u.Hash2 % 8)) % 9)
    WHERE (u.Hash2 % 100) < 15
),
ComputedDates AS (
    SELECT
        rp.MaSV,
        rp.MaCLB,
        rp.HashStatus,
        rp.HashXepLoai,
        rp.HashChucVu,
        CASE
            WHEN ComputedJoin < rp.NgayThanhLap THEN rp.NgayThanhLap
            WHEN ComputedJoin > CAST('2026-11-15' AS DATE) THEN CAST('2026-11-15' AS DATE)
            ELSE ComputedJoin
        END AS NgayGiaNhap
    FROM RawPairs rp
    CROSS APPLY (
        SELECT DATEADD(
            DAY,
            (ABS(CHECKSUM(rp.MaSV + rp.MaCLB)) % 21) + (CASE WHEN rp.ThuTuCLB = 2 THEN 14 ELSE 0 END),
            CASE
                WHEN rp.MaSV LIKE '6351%' THEN CAST('2022-09-15' AS DATE)
                WHEN rp.MaSV LIKE '6451%' THEN CAST('2023-09-15' AS DATE)
                WHEN rp.MaSV LIKE '6551%' THEN CAST('2024-09-15' AS DATE)
                WHEN rp.MaSV LIKE '6651%' THEN CAST('2025-09-15' AS DATE)
                ELSE CAST('2024-09-15' AS DATE)
            END
        ) AS ComputedJoin
    ) d
)
INSERT INTO #NewParticipations (
    MaSV, MaCLB, NgayGiaNhap, NgayRoiDi, TrangThaiHoatDong, XepLoai,
    HinhThucRoi, LyDoRoi, NguoiQuyetDinhRoi, ChucVu
)
SELECT
    cd.MaSV,
    cd.MaCLB,
    cd.NgayGiaNhap,
    CASE
        WHEN (cd.HashStatus % 100) BETWEEN 90 AND 95 THEN
            CASE
                WHEN DATEADD(DAY, 120 + (cd.HashStatus % 90), cd.NgayGiaNhap) > CAST('2026-11-20' AS DATE)
                    THEN DATEADD(DAY, 7, cd.NgayGiaNhap)
                ELSE DATEADD(DAY, 120 + (cd.HashStatus % 90), cd.NgayGiaNhap)
            END
        ELSE NULL
    END AS NgayRoiDi,
    CASE
        WHEN (cd.HashStatus % 100) BETWEEN 90 AND 95 THEN N'Đã nghỉ'
        WHEN (cd.HashStatus % 100) >= 96 THEN N'Tạm nghỉ'
        ELSE N'Đang tham gia'
    END AS TrangThaiHoatDong,
    CASE
        WHEN (cd.HashXepLoai % 100) < 45 THEN N'Tích cực'
        WHEN (cd.HashXepLoai % 100) < 93 THEN N'Khá'
        ELSE N'Kém'
    END AS XepLoai,
    CASE
        WHEN (cd.HashStatus % 100) BETWEEN 90 AND 95 THEN N'Tự nguyện xin rút'
        ELSE NULL
    END AS HinhThucRoi,
    CASE
        WHEN (cd.HashStatus % 100) BETWEEN 90 AND 95 THEN N'Tập trung lịch học chuyên ngành và thực tập'
        ELSE NULL
    END AS LyDoRoi,
    CASE
        WHEN (cd.HashStatus % 100) BETWEEN 90 AND 95 THEN N'Ban Chủ nhiệm CLB'
        ELSE NULL
    END AS NguoiQuyetDinhRoi,
    CASE
        WHEN (cd.HashStatus % 100) < 90 AND (cd.HashChucVu % 100) < 2 THEN N'Trưởng ban'
        WHEN (cd.HashStatus % 100) < 90 AND (cd.HashChucVu % 100) < 4 THEN N'Phó ban'
        WHEN (cd.HashStatus % 100) < 90 AND (cd.HashChucVu % 100) < 7 THEN N'Ủy viên'
        ELSE N'Thành viên'
    END AS ChucVu
FROM ComputedDates cd;

INSERT INTO THAM_GIA (
    MaSV, MaCLB, NgayGiaNhap, NgayRoiDi, TrangThaiHoatDong,
    XepLoai, HinhThucRoi, LyDoRoi, NguoiQuyetDinhRoi
)
SELECT
    np.MaSV, np.MaCLB, np.NgayGiaNhap, np.NgayRoiDi, np.TrangThaiHoatDong,
    np.XepLoai, np.HinhThucRoi, np.LyDoRoi, np.NguoiQuyetDinhRoi
FROM #NewParticipations np
WHERE NOT EXISTS (
    SELECT 1 FROM THAM_GIA tg
    WHERE tg.MaSV = np.MaSV AND tg.MaCLB = np.MaCLB AND tg.NgayGiaNhap = np.NgayGiaNhap
)
  AND NOT (
    np.TrangThaiHoatDong = N'Đang tham gia'
    AND EXISTS (
        SELECT 1 FROM THAM_GIA tg2
        WHERE tg2.MaSV = np.MaSV AND tg2.MaCLB = np.MaCLB AND tg2.TrangThaiHoatDong = N'Đang tham gia'
    )
);

-- ==============================================================================
-- 3. BỔ SUNG LICH_SU_CHUC_VU (TUYỆT ĐỐI KHÔNG THÊM CHỦ NHIỆM)
-- ==============================================================================
INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem, NgayKetThuc)
SELECT
    np.MaSV,
    np.MaCLB,
    '2025-2026',
    np.ChucVu,
    np.NgayGiaNhap,
    CASE
        WHEN np.TrangThaiHoatDong = N'Đang tham gia' THEN NULL
        ELSE ISNULL(np.NgayRoiDi, CAST('2026-11-01' AS DATE))
    END
FROM #NewParticipations np
WHERE np.ChucVu <> N'Chủ nhiệm'
  AND NOT EXISTS (
      SELECT 1 FROM LICH_SU_CHUC_VU ls
      WHERE ls.MaSV = np.MaSV AND ls.MaCLB = np.MaCLB AND ls.NhiemKy = '2025-2026'
  );

-- ==============================================================================
-- 4. BỔ SUNG DỮ LIỆU ĐIỂM DANH (DIEM_DANH) CHO 10 SỰ KIỆN ĐÃ HOÀN THÀNH
-- ==============================================================================
;WITH EventExisting AS (
    SELECT
        hd.MaHD,
        hd.NgayBatDau,
        COUNT(dd.MaSV) AS ExistingCount
    FROM HOAT_DONG hd
    LEFT JOIN DIEM_DANH dd ON hd.MaHD = dd.MaHD
    WHERE hd.TrangThai = N'Đã hoàn thành'
    GROUP BY hd.MaHD, hd.NgayBatDau
),
CandidatePool AS (
    SELECT
        ee.MaHD,
        ee.NgayBatDau,
        ee.ExistingCount,
        tg.MaSV,
        ROW_NUMBER() OVER (
            PARTITION BY ee.MaHD
            ORDER BY ABS(CHECKSUM(tg.MaSV + ee.MaHD)), tg.MaSV
        ) AS RowNum
    FROM EventExisting ee
    JOIN (
        SELECT DISTINCT tc.MaHD, tg.MaSV
        FROM TO_CHUC tc
        JOIN THAM_GIA tg ON tc.MaCLB = tg.MaCLB
        JOIN HOAT_DONG hd ON tc.MaHD = hd.MaHD
        WHERE tg.NgayGiaNhap <= hd.NgayBatDau
    ) tg ON tg.MaHD = ee.MaHD
    WHERE NOT EXISTS (
        SELECT 1 FROM DIEM_DANH dd
        WHERE dd.MaSV = tg.MaSV
          AND dd.MaHD = ee.MaHD
          AND dd.NgayDiemDanh = ee.NgayBatDau
    )
)
INSERT INTO DIEM_DANH (MaSV, MaHD, NgayDiemDanh, VaiTroSuKien, TrangThaiDiemDanh)
SELECT
    cp.MaSV,
    cp.MaHD,
    cp.NgayBatDau,
    CASE
        WHEN (ABS(CHECKSUM(cp.MaSV + cp.MaHD + '_VT')) % 100) < 15 THEN N'Ban tổ chức'
        ELSE N'Thành viên tham gia'
    END AS VaiTroSuKien,
    CASE
        WHEN (ABS(CHECKSUM(cp.MaSV + cp.MaHD + '_DD')) % 100) < 82 THEN N'Có mặt'
        WHEN (ABS(CHECKSUM(cp.MaSV + cp.MaHD + '_DD')) % 100) < 93 THEN N'Có phép'
        ELSE N'Vắng mặt'
    END AS TrangThaiDiemDanh
FROM CandidatePool cp
WHERE cp.ExistingCount < 35
  AND cp.RowNum <= (35 - cp.ExistingCount);

COMMIT TRANSACTION;
GO
