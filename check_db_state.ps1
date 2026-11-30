$connStr = "Server=localhost;Database=QuanLyCLB_UTC2;Trusted_Connection=True;TrustServerCertificate=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$conn.Open()

Write-Output "=== 1. HOAT_DONG CURRENT STATUS ==="
$cmd = $conn.CreateCommand()
$cmd.CommandText = "SELECT MaHD, TenHD, NgayBatDau, NgayKetThuc, TrangThai, NganSachDuKien, NganSachThucTe FROM HOAT_DONG ORDER BY MaHD"
$r = $cmd.ExecuteReader()
while ($r.Read()) {
    Write-Output ("{0} | {1} | {2:yyyy-MM-dd} | {3:yyyy-MM-dd} | {4} | DuKien: {5} | ThucTe: {6}" -f $r["MaHD"], $r["TenHD"].ToString().PadRight(30).Substring(0,30), $r["NgayBatDau"], $r["NgayKetThuc"], $r["TrangThai"].ToString().PadRight(15), $r["NganSachDuKien"], $r["NganSachThucTe"])
}
$r.Close()

Write-Output "`n=== 2. HOAT_DONG GROUP BY TRANGTHAI ==="
$cmd.CommandText = "SELECT TrangThai, COUNT(*) as SoLuong FROM HOAT_DONG GROUP BY TrangThai"
$r = $cmd.ExecuteReader()
while ($r.Read()) {
    Write-Output ("{0}: {1}" -f $r["TrangThai"], $r["SoLuong"])
}
$r.Close()

Write-Output "`n=== 3. CHECK DUPLICATE THAM_GIA (MaSV, MaCLB) WHERE TrangThaiHoatDong = N'Đang tham gia' ==="
$cmd.CommandText = @"
SELECT MaSV, MaCLB, COUNT(*) as SoLuong
FROM THAM_GIA
WHERE TrangThaiHoatDong = N'Đang tham gia'
GROUP BY MaSV, MaCLB
HAVING COUNT(*) > 1
"@
$r = $cmd.ExecuteReader()
$dupCount = 0
while ($r.Read()) {
    $dupCount++
    Write-Output ("DUPLICATE: MaSV={0}, MaCLB={1}, Count={2}" -f $r["MaSV"], $r["MaCLB"], $r["SoLuong"])
}
$r.Close()
if ($dupCount -eq 0) {
    Write-Output "No duplicates found for (MaSV, MaCLB) with 'Đang tham gia'."
}

Write-Output "`n=== 4. LICH_SU_CHUC_VU - ALL CLUBS AND POSITIONS ==="
$cmd.CommandText = @"
SELECT l.MaCLB, c.TenCLB, l.MaSV, s.HoTenSV, l.ChucVu, l.NhiemKy, l.NgayBoNhiem, l.NgayKetThuc
FROM LICH_SU_CHUC_VU l
JOIN CLB_DOI_NHOM c ON l.MaCLB = c.MaCLB
JOIN SINH_VIEN s ON l.MaSV = s.MaSV
ORDER BY l.MaCLB, l.ChucVu, l.NgayBoNhiem
"@
$r = $cmd.ExecuteReader()
while ($r.Read()) {
    Write-Output ("{0} ({1}) | SV: {2} - {3} | ChucVu: {4} | NhiemKy: {5} | BoNhiem: {6:yyyy-MM-dd} | KetThuc: {7}" -f $r["MaCLB"], $r["TenCLB"], $r["MaSV"], $r["HoTenSV"], $r["ChucVu"], $r["NhiemKy"], $r["NgayBoNhiem"], $r["NgayKetThuc"])
}
$r.Close()

Write-Output "`n=== 5. CHECK ACCOUNT bcn_gdt (Bùi Trung Hậu) AND DISCIPLINE ==="
$cmd.CommandText = @"
SELECT t.TenDangNhap, t.HoTen, t.VaiTro, t.MaCLB, t.MaSV,
       tg.TrangThaiHoatDong as TrangThaiTG, tg.XepLoai,
       lscv.ChucVu, lscv.NhiemKy, lscv.NgayKetThuc
FROM TAI_KHOAN t
LEFT JOIN THAM_GIA tg ON t.MaSV = tg.MaSV AND t.MaCLB = tg.MaCLB
LEFT JOIN LICH_SU_CHUC_VU lscv ON t.MaSV = lscv.MaSV AND t.MaCLB = lscv.MaCLB
WHERE t.TenDangNhap = 'bcn_gdt'
"@
$r = $cmd.ExecuteReader()
while ($r.Read()) {
    Write-Output ("TaiKhoan: {0} | HoTen: {1} | VaiTro: {2} | MaCLB: {3} | MaSV: {4} | TrangThaiTG: {5} | ChucVu: {6} | NhiemKy: {7} | KetThuc: {8}" -f $r["TenDangNhap"], $r["HoTen"], $r["VaiTro"], $r["MaCLB"], $r["MaSV"], $r["TrangThaiTG"], $r["ChucVu"], $r["NhiemKy"], $r["NgayKetThuc"])
}
$r.Close()

Write-Output "`n=== 6. CHECK KHEN_THUONG_KY_LUAT FOR BÙI TRUNG HẬU / 120/QĐ-ĐTN ==="
$cmd.CommandText = @"
SELECT * FROM KHEN_THUONG_KY_LUAT WHERE SoQuyetDinh LIKE '%120%' OR MaSV = (SELECT MaSV FROM TAI_KHOAN WHERE TenDangNhap = 'bcn_gdt')
"@
$r = $cmd.ExecuteReader()
while ($r.Read()) {
    Write-Output ("SoQD: {0} | NgayCap: {1:yyyy-MM-dd} | LoaiQD: {2} | HinhThuc: {3} | MaSV: {4} | MaCLB: {5} | LyDo: {6}" -f $r["SoQuyetDinh"], $r["NgayCap"], $r["LoaiQuyetDinh"], $r["HinhThuc"], $r["MaSV"], $r["MaCLB"], $r["LyDo"])
}
$r.Close()

$conn.Close()
