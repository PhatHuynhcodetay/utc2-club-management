using System.Data;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.Entities;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    /// <summary>
    /// Controller phụ trách phân hệ Quản lý Sinh viên (SINH_VIEN)
    /// </summary>
    public class StudentController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<StudentController> _logger;
        private const int DefaultPageSize = 10;

        public StudentController(IDbHelper dbHelper, ILogger<StudentController> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: Student
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Index(string? searchTerm, string? lopFilter, int page = 1)
        {
            if (page < 1) page = 1;

            var viewModel = new SinhVienListViewModel
            {
                SearchTerm = searchTerm?.Trim(),
                LopFilter = lopFilter?.Trim(),
                PageIndex = page,
                PageSize = DefaultPageSize
            };

            try
            {
                // 1. Lấy danh sách lớp sinh hoạt để nạp vào bộ lọc dropdown
                string queryLop = "SELECT DISTINCT MaLop FROM SINH_VIEN WHERE MaLop IS NOT NULL AND MaLop <> '' ORDER BY MaLop";
                var dtLop = await _dbHelper.ExecuteQueryAsync(queryLop);
                foreach (DataRow row in dtLop.Rows)
                {
                    if (row["MaLop"] != DBNull.Value)
                    {
                        viewModel.DanhSachLop.Add(row["MaLop"].ToString()!);
                    }
                }

                // 2. Đếm tổng số bản ghi phù hợp điều kiện tìm kiếm/lọc
                string countQuery = @"
                    SELECT COUNT(1) 
                    FROM SINH_VIEN 
                    WHERE (@SearchTerm IS NULL OR HoTenSV LIKE '%' + @SearchTerm + '%' OR MaSV LIKE '%' + @SearchTerm + '%' OR MaLop LIKE '%' + @SearchTerm + '%')
                      AND (@LopFilter IS NULL OR MaLop = @LopFilter)";

                var countParams = new[]
                {
                    new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(viewModel.SearchTerm) ? DBNull.Value : viewModel.SearchTerm),
                    new SqlParameter("@LopFilter", string.IsNullOrWhiteSpace(viewModel.LopFilter) ? DBNull.Value : viewModel.LopFilter)
                };

                viewModel.TotalRecords = await _dbHelper.ExecuteScalarAsync<int>(countQuery, countParams);

                // Kiểm tra điều chỉnh PageIndex nếu vượt quá tổng số trang
                if (viewModel.TotalRecords > 0 && viewModel.PageIndex > viewModel.TotalPages)
                {
                    viewModel.PageIndex = viewModel.TotalPages;
                }

                int offset = (viewModel.PageIndex - 1) * viewModel.PageSize;

                // 3. Truy vấn lấy dữ liệu phân trang với OFFSET - FETCH NEXT
                string dataQuery = @"
                    SELECT MaSV, HoTenSV, Phai, NgaySinh, MaLop, QueQuan, SDT, Email 
                    FROM SINH_VIEN 
                    WHERE (@SearchTerm IS NULL OR HoTenSV LIKE '%' + @SearchTerm + '%' OR MaSV LIKE '%' + @SearchTerm + '%' OR MaLop LIKE '%' + @SearchTerm + '%')
                      AND (@LopFilter IS NULL OR MaLop = @LopFilter)
                    ORDER BY MaSV
                    OFFSET @Offset ROWS 
                    FETCH NEXT @PageSize ROWS ONLY";

                var dataParams = new[]
                {
                    new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(viewModel.SearchTerm) ? DBNull.Value : viewModel.SearchTerm),
                    new SqlParameter("@LopFilter", string.IsNullOrWhiteSpace(viewModel.LopFilter) ? DBNull.Value : viewModel.LopFilter),
                    new SqlParameter("@Offset", offset),
                    new SqlParameter("@PageSize", viewModel.PageSize)
                };

                var dtData = await _dbHelper.ExecuteQueryAsync(dataQuery, dataParams);
                foreach (DataRow row in dtData.Rows)
                {
                    viewModel.SinhViens.Add(new SinhVien
                    {
                        MaSV = row["MaSV"].ToString()!,
                        HoTenSV = row["HoTenSV"].ToString()!,
                        Phai = row["Phai"].ToString()!,
                        NgaySinh = row["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(row["NgaySinh"]) : null,
                        MaLop = row["MaLop"] != DBNull.Value ? row["MaLop"].ToString() : null,
                        QueQuan = row["QueQuan"] != DBNull.Value ? row["QueQuan"].ToString() : null,
                        SDT = row["SDT"] != DBNull.Value ? row["SDT"].ToString() : null,
                        Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null
                    });
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải danh sách sinh viên");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách sinh viên");
                TempData["ErrorMessage"] = "Không thể tải danh sách sinh viên. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // GET: Student/PublicSearch (Chỉ dành cho ADMIN & CHU_NHIEM)
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> PublicSearch(string? searchTerm, string? lopFilter, string? clbFilter, int page = 1)
        {
            if (page < 1) page = 1;

            var viewModel = new PublicStudentLookupViewModel
            {
                SearchTerm = searchTerm?.Trim(),
                LopFilter = lopFilter?.Trim(),
                ClbFilter = clbFilter?.Trim(),
                PageIndex = page,
                PageSize = DefaultPageSize,
                HasSearched = !string.IsNullOrWhiteSpace(searchTerm)
                    || !string.IsNullOrWhiteSpace(lopFilter)
                    || !string.IsNullOrWhiteSpace(clbFilter)
            };

            try
            {
                // Nếu là Khách tham quan (chưa đăng nhập), View sẽ hiển thị màn hình thông báo yêu cầu đăng nhập
                // Không cần truy vấn dữ liệu lớp/CLB hay danh sách sinh viên
                if (!User.Identity?.IsAuthenticated ?? true)
                {
                    return View(viewModel);
                }

                // 1. Nạp danh sách lớp và danh sách CLB vào dropdown bộ lọc
                string queryLop = "SELECT DISTINCT MaLop FROM SINH_VIEN WHERE MaLop IS NOT NULL AND MaLop <> '' ORDER BY MaLop";
                var dtLop = await _dbHelper.ExecuteQueryAsync(queryLop);
                foreach (DataRow row in dtLop.Rows)
                {
                    if (row["MaLop"] != DBNull.Value)
                    {
                        viewModel.DanhSachLop.Add(row["MaLop"].ToString()!);
                    }
                }

                string queryClb = "SELECT MaCLB, TenCLB, PhanLoai FROM CLB_DOI_NHOM ORDER BY PhanLoai, TenCLB";
                var dtClb = await _dbHelper.ExecuteQueryAsync(queryClb);
                foreach (DataRow row in dtClb.Rows)
                {
                    string maClb = row["MaCLB"].ToString()!;
                    string tenClb = row["TenCLB"].ToString()!;
                    string phanLoai = row["PhanLoai"].ToString()!;
                    viewModel.DanhSachClb.Add(new SelectListItem
                    {
                        Value = maClb,
                        Text = $"[{phanLoai}] {tenClb}",
                        Selected = string.Equals(maClb, viewModel.ClbFilter, StringComparison.OrdinalIgnoreCase)
                    });
                }

                // Chỉ truy vấn thông tin khi người dùng thực hiện tìm kiếm hoặc chọn lớp / CLB
                if (!viewModel.HasSearched)
                {
                    return View(viewModel);
                }

                // 2. Đếm tổng số sinh viên khớp điều kiện
                string countQuery = @"
                    SELECT COUNT(1)
                    FROM SINH_VIEN sv
                    WHERE (@SearchTerm IS NULL OR sv.MaSV LIKE '%' + @SearchTerm + '%' OR sv.HoTenSV LIKE '%' + @SearchTerm + '%')
                      AND (@LopFilter IS NULL OR sv.MaLop = @LopFilter)
                      AND (@ClbFilter IS NULL OR EXISTS (
                          SELECT 1 FROM THAM_GIA tg_f
                          WHERE tg_f.MaSV = sv.MaSV
                            AND tg_f.MaCLB = @ClbFilter
                            AND tg_f.TrangThaiHoatDong = N'Đang tham gia'
                      ))";

                var countParams = new[]
                {
                    new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(viewModel.SearchTerm) ? DBNull.Value : viewModel.SearchTerm),
                    new SqlParameter("@LopFilter", string.IsNullOrWhiteSpace(viewModel.LopFilter) ? DBNull.Value : viewModel.LopFilter),
                    new SqlParameter("@ClbFilter", string.IsNullOrWhiteSpace(viewModel.ClbFilter) ? DBNull.Value : viewModel.ClbFilter)
                };

                viewModel.TotalRecords = await _dbHelper.ExecuteScalarAsync<int>(countQuery, countParams);

                if (viewModel.TotalRecords > 0 && viewModel.PageIndex > viewModel.TotalPages)
                {
                    viewModel.PageIndex = viewModel.TotalPages;
                }

                int offset = (viewModel.PageIndex - 1) * viewModel.PageSize;

                // 3. CHỈ SELECT 3 cột công khai: MaSV, HoTenSV, MaLop (tuyệt đối không lấy Ngày sinh, Quê quán, SĐT, Email...)
                string dataQuery = @"
                    SELECT sv.MaSV, sv.HoTenSV, sv.MaLop
                    FROM SINH_VIEN sv
                    WHERE (@SearchTerm IS NULL OR sv.MaSV LIKE '%' + @SearchTerm + '%' OR sv.HoTenSV LIKE '%' + @SearchTerm + '%')
                      AND (@LopFilter IS NULL OR sv.MaLop = @LopFilter)
                      AND (@ClbFilter IS NULL OR EXISTS (
                          SELECT 1 FROM THAM_GIA tg_f
                          WHERE tg_f.MaSV = sv.MaSV
                            AND tg_f.MaCLB = @ClbFilter
                            AND tg_f.TrangThaiHoatDong = N'Đang tham gia'
                      ))
                    ORDER BY sv.MaSV
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY";

                var dataParams = new[]
                {
                    new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(viewModel.SearchTerm) ? DBNull.Value : viewModel.SearchTerm),
                    new SqlParameter("@LopFilter", string.IsNullOrWhiteSpace(viewModel.LopFilter) ? DBNull.Value : viewModel.LopFilter),
                    new SqlParameter("@ClbFilter", string.IsNullOrWhiteSpace(viewModel.ClbFilter) ? DBNull.Value : viewModel.ClbFilter),
                    new SqlParameter("@Offset", offset),
                    new SqlParameter("@PageSize", viewModel.PageSize)
                };

                var dtData = await _dbHelper.ExecuteQueryAsync(dataQuery, dataParams);
                var lookupMap = new Dictionary<string, PublicStudentLookupItem>(StringComparer.OrdinalIgnoreCase);

                foreach (DataRow row in dtData.Rows)
                {
                    var item = new PublicStudentLookupItem
                    {
                        MaSV = row["MaSV"].ToString()!,
                        HoTenSV = row["HoTenSV"].ToString()!,
                        MaLop = row["MaLop"] != DBNull.Value ? row["MaLop"].ToString() : null
                    };
                    viewModel.Results.Add(item);
                    lookupMap[item.MaSV] = item;
                }

                // 4. Lấy danh sách CLB ĐANG THAM GIA cho các sinh viên ở trang hiện tại
                if (viewModel.Results.Count > 0)
                {
                    var clubParams = new List<SqlParameter>();
                    var paramNames = new List<string>();
                    for (int i = 0; i < viewModel.Results.Count; i++)
                    {
                        string pName = $"@sv{i}";
                        paramNames.Add(pName);
                        clubParams.Add(new SqlParameter(pName, viewModel.Results[i].MaSV));
                    }

                    string clubsQuery = $@"
                        SELECT tg.MaSV, clb.TenCLB
                        FROM THAM_GIA tg
                        JOIN CLB_DOI_NHOM clb ON tg.MaCLB = clb.MaCLB
                        WHERE tg.TrangThaiHoatDong = N'Đang tham gia'
                          AND tg.MaSV IN ({string.Join(", ", paramNames)})
                        ORDER BY clb.TenCLB";

                    var dtClubs = await _dbHelper.ExecuteQueryAsync(clubsQuery, clubParams.ToArray());
                    foreach (DataRow cRow in dtClubs.Rows)
                    {
                        string maSv = cRow["MaSV"].ToString()!;
                        string tenClb = cRow["TenCLB"].ToString()!;
                        if (lookupMap.TryGetValue(maSv, out var studentItem))
                        {
                            studentItem.ActiveClubs.Add(tenClb);
                        }
                    }
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tra cứu thông tin sinh viên công khai");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi tra cứu thông tin sinh viên công khai");
                TempData["ErrorMessage"] = "Không thể tra cứu thông tin sinh viên. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // GET: Student/Details/5
        [Authorize]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Mã sinh viên không hợp lệ!";
                return RedirectToAction("Index", "Home");
            }

            if (User.IsInRole("SINH_VIEN"))
            {
                string? userMaSv = User.FindFirst("MaSV")?.Value;
                if (string.IsNullOrWhiteSpace(userMaSv) || !string.Equals(id.Trim(), userMaSv.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }
            }
            else if (User.IsInRole("CHU_NHIEM"))
            {
                string? userMaClb = User.FindFirst("MaCLB")?.Value;
                if (string.IsNullOrWhiteSpace(userMaClb))
                {
                    return Forbid();
                }
                string checkMembershipQuery = "SELECT COUNT(1) FROM THAM_GIA WHERE MaSV = @MaSV AND MaCLB = @MaCLB";
                int memberCount = await _dbHelper.ExecuteScalarAsync<int>(checkMembershipQuery, new[]
                {
                    new SqlParameter("@MaSV", id.Trim()),
                    new SqlParameter("@MaCLB", userMaClb.Trim())
                });
                if (memberCount <= 0)
                {
                    return Forbid();
                }
            }
            else if (User.IsInRole("ADMIN"))
            {
                // ADMIN được phép xem toàn bộ hồ sơ sinh viên
            }
            else
            {
                return Forbid();
            }

            try
            {
                string cleanId = id.Trim();

                // 1. Đọc thông tin cá nhân và số liệu tổng hợp từ View v_HoSoThanhTichSinhVien kết hợp SINH_VIEN
                string infoQuery = @"
                    SELECT TOP 1 
                        sv.MaSV, 
                        sv.HoTenSV, 
                        sv.Phai, 
                        sv.MaLop, 
                        sv.SDT, 
                        sv.Email, 
                        sv.NgaySinh, 
                        sv.QueQuan,
                        ISNULL(v.SoCLBDangThamGia, 0) AS SoCLBDangThamGia,
                        ISNULL(v.SoSuKienCoMat, 0) AS SoSuKienCoMat,
                        ISNULL(v.SoLanKhenThuong, 0) AS SoLanKhenThuong,
                        ISNULL(v.SoLanKyLuat, 0) AS SoLanKyLuat
                    FROM SINH_VIEN sv
                    LEFT JOIN v_HoSoThanhTichSinhVien v ON sv.MaSV = v.MaSV
                    WHERE sv.MaSV = @MaSV";

                var svParam = new[] { new SqlParameter("@MaSV", cleanId) };
                var dtInfo = await _dbHelper.ExecuteQueryAsync(infoQuery, svParam);

                if (dtInfo.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy hồ sơ của sinh viên có mã '{cleanId}'!";
                    return RedirectToAction(nameof(Index));
                }

                var row = dtInfo.Rows[0];
                var viewModel = new StudentPortfolioViewModel
                {
                    MaSV = row["MaSV"].ToString()!,
                    HoTen = row["HoTenSV"].ToString()!,
                    Phai = row["Phai"] != DBNull.Value ? row["Phai"].ToString() : null,
                    Lop = row["MaLop"] != DBNull.Value ? row["MaLop"].ToString() : null,
                    SDT = row["SDT"] != DBNull.Value ? row["SDT"].ToString() : null,
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null,
                    NgaySinh = row["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(row["NgaySinh"]) : null,
                    QueQuan = row["QueQuan"] != DBNull.Value ? row["QueQuan"].ToString() : null,
                    SoClbThamGia = Convert.ToInt32(row["SoCLBDangThamGia"]),
                    SoSuKienCoMat = Convert.ToInt32(row["SoSuKienCoMat"]),
                    SoKhenThuong = Convert.ToInt32(row["SoLanKhenThuong"]),
                    SoKyLuat = Convert.ToInt32(row["SoLanKyLuat"])
                };

                // 2. Đọc mức độ đánh giá tích cực qua hàm Scalar Function fn_DanhGiaTichCucSinhVien
                string evalQuery = "SELECT dbo.fn_DanhGiaTichCucSinhVien(@MaSV)";
                var evalResult = await _dbHelper.ExecuteScalarAsync<string>(evalQuery, new[] { new SqlParameter("@MaSV", cleanId) });
                if (!string.IsNullOrWhiteSpace(evalResult))
                {
                    viewModel.HuyHieuDanhGia = evalResult.Trim();
                }

                // 3. Đọc toàn bộ dòng thời gian hoạt động qua Table-Valued Function fn_LichSuSinhVienToanDien
                // Đồng bộ cập nhật Function sang NVARCHAR nếu trước đó bị lỗi ép kiểu VARCHAR gây ra 'Hi?n t?i'
                try
                {
                    string alterFuncSql = @"
                        CREATE OR ALTER FUNCTION fn_LichSuSinhVienToanDien (@MaSV VARCHAR(15))
                        RETURNS @KetQua TABLE (
                            MaSV VARCHAR(15),
                            HoTenSV NVARCHAR(100),
                            LoaiThongTin NVARCHAR(50),
                            TenDoiTuong NVARCHAR(200),
                            VaiTroHoacChucVu NVARCHAR(100),
                            ThoiGian NVARCHAR(100),
                            TrangThaiHoacHinhThuc NVARCHAR(100)
                        )
                        AS
                        BEGIN
                            DECLARE @HoTenSV NVARCHAR(100);
                            SELECT @HoTenSV = HoTenSV FROM SINH_VIEN WHERE MaSV = @MaSV;

                            DECLARE @Tam TABLE (
                                MaSV VARCHAR(15),
                                HoTenSV NVARCHAR(100),
                                LoaiThongTin NVARCHAR(50),
                                TenDoiTuong NVARCHAR(200),
                                VaiTroHoacChucVu NVARCHAR(100),
                                ThoiGian NVARCHAR(100),
                                TrangThaiHoacHinhThuc NVARCHAR(100),
                                NgayMoc DATE,
                                ThuTuLoai INT
                            );

                            -- 1. Thông tin CLB tham gia (dùng NVARCHAR để giữ nguyên tiếng Việt có dấu)
                            INSERT INTO @Tam
                            SELECT 
                                @MaSV, @HoTenSV, N'Câu lạc bộ', clb.TenCLB, 
                                ISNULL(lscv.ChucVu, N'Thành viên'),
                                CONVERT(NVARCHAR(10), tg.NgayGiaNhap, 103) + N' -> ' + ISNULL(CONVERT(NVARCHAR(10), tg.NgayRoiDi, 103), N'Hiện tại'),
                                tg.TrangThaiHoatDong,
                                tg.NgayGiaNhap,
                                1
                            FROM THAM_GIA tg
                            JOIN CLB_DOI_NHOM clb ON tg.MaCLB = clb.MaCLB
                            LEFT JOIN LICH_SU_CHUC_VU lscv ON tg.MaSV = lscv.MaSV AND tg.MaCLB = lscv.MaCLB AND lscv.NgayKetThuc IS NULL
                            WHERE tg.MaSV = @MaSV;

                            -- 2. Thông tin sự kiện đã điểm danh
                            INSERT INTO @Tam
                            SELECT 
                                @MaSV, @HoTenSV, N'Hoạt động sự kiện', hd.TenHD,
                                dd.VaiTroSuKien,
                                CONVERT(NVARCHAR(10), dd.NgayDiemDanh, 103),
                                dd.TrangThaiDiemDanh,
                                dd.NgayDiemDanh,
                                2
                            FROM DIEM_DANH dd
                            JOIN HOAT_DONG hd ON dd.MaHD = hd.MaHD
                            WHERE dd.MaSV = @MaSV;

                            -- 3. Thông tin khen thưởng / kỷ luật
                            INSERT INTO @Tam
                            SELECT 
                                @MaSV, @HoTenSV, ktkl.LoaiQuyetDinh, ktkl.SoQuyetDinh,
                                ktkl.CapBanHanh,
                                CONVERT(NVARCHAR(10), ktkl.NgayCap, 103),
                                ktkl.HinhThuc,
                                ktkl.NgayCap,
                                3
                            FROM KHEN_THUONG_KY_LUAT ktkl
                            WHERE ktkl.MaSV = @MaSV;

                            INSERT INTO @KetQua
                            SELECT MaSV, HoTenSV, LoaiThongTin, TenDoiTuong, VaiTroHoacChucVu, ThoiGian, TrangThaiHoacHinhThuc
                            FROM @Tam
                            ORDER BY NgayMoc ASC, ThuTuLoai ASC, TenDoiTuong ASC;

                            RETURN;
                        END;";
                    await _dbHelper.ExecuteNonQueryAsync(alterFuncSql);
                }
                catch
                {
                    // Bỏ qua nếu tài khoản kết nối không có quyền ALTER FUNCTION
                }

                string timelineQuery = @"
                    SELECT *
                    FROM dbo.fn_LichSuSinhVienToanDien(@MaSV)
                    ORDER BY
                        TRY_CONVERT(DATE, LEFT(ThoiGian, 10), 103) ASC,
                        CASE LoaiThongTin
                            WHEN N'Câu lạc bộ' THEN 1
                            WHEN N'Hoạt động sự kiện' THEN 2
                            ELSE 3
                        END ASC";
                var dtTimeline = await _dbHelper.ExecuteQueryAsync(timelineQuery, new[] { new SqlParameter("@MaSV", cleanId) });

                foreach (DataRow tRow in dtTimeline.Rows)
                {
                    string thoiGian = tRow["ThoiGian"] != DBNull.Value ? tRow["ThoiGian"].ToString()! : "";
                    // Chuẩn hóa hiển thị tiếng Việt nếu dữ liệu cũ từ CSDL bị dính 'Hi?n t?i'
                    if (thoiGian.Contains("Hi?n") || thoiGian.Contains("t?i"))
                    {
                        thoiGian = thoiGian.Replace("Hi?n t?i", "Hiện tại")
                                           .Replace("Hi?n", "Hiện")
                                           .Replace("t?i", "tại");
                    }

                    viewModel.LichSuHoatDong.Add(new StudentTimelineItemViewModel
                    {
                        MaSV = tRow["MaSV"] != DBNull.Value ? tRow["MaSV"].ToString()! : cleanId,
                        HoTenSV = tRow["HoTenSV"] != DBNull.Value ? tRow["HoTenSV"].ToString()! : viewModel.HoTen,
                        LoaiThongTin = tRow["LoaiThongTin"] != DBNull.Value ? tRow["LoaiThongTin"].ToString()! : "",
                        TenDoiTuong = tRow["TenDoiTuong"] != DBNull.Value ? tRow["TenDoiTuong"].ToString()! : "",
                        VaiTroHoacChucVu = tRow["VaiTroHoacChucVu"] != DBNull.Value ? tRow["VaiTroHoacChucVu"].ToString()! : "",
                        ThoiGian = thoiGian,
                        TrangThaiHoacHinhThuc = tRow["TrangThaiHoacHinhThuc"] != DBNull.Value ? tRow["TrangThaiHoacHinhThuc"].ToString()! : ""
                    });
                }

                // Sắp xếp lại tăng dần theo ngày mốc (dd/MM/yyyy) để đảm bảo hiển thị chuẩn mọi trường hợp
                viewModel.LichSuHoatDong = viewModel.LichSuHoatDong
                    .OrderBy(x => ParseTimelineStartDate(x.ThoiGian))
                    .ThenBy(x => x.LoaiThongTin == "Câu lạc bộ" ? 1 : x.LoaiThongTin == "Hoạt động sự kiện" ? 2 : 3)
                    .ThenBy(x => x.TenDoiTuong)
                    .ToList();

                return View(viewModel);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải hồ sơ sinh viên {MaSV}", id);
                TempData["ErrorMessage"] = ex.Message;
                return User.IsInRole("ADMIN") ? RedirectToAction(nameof(Index)) : RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải hồ sơ sinh viên {MaSV}", id);
                TempData["ErrorMessage"] = "Không thể tải hồ sơ chi tiết sinh viên. Vui lòng liên hệ quản trị viên.";
                return User.IsInRole("ADMIN") ? RedirectToAction(nameof(Index)) : RedirectToAction("Index", "Home");
            }
        }

        // GET: Student/Create
        [Authorize(Roles = "ADMIN")]
        public IActionResult Create()
        {
            return View(new SinhVien { Phai = "Nam" });
        }

        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create(SinhVien model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Kiểm tra trùng lặp khóa chính MaSV
                string checkQuery = "SELECT COUNT(1) FROM SINH_VIEN WHERE MaSV = @MaSV";
                var checkParam = new[] { new SqlParameter("@MaSV", model.MaSV.Trim()) };
                int exists = await _dbHelper.ExecuteScalarAsync<int>(checkQuery, checkParam);

                if (exists > 0)
                {
                    ModelState.AddModelError("MaSV", $"Mã sinh viên '{model.MaSV}' đã tồn tại trong hệ thống!");
                    return View(model);
                }

                // Thực hiện thêm mới sinh viên
                string insertQuery = @"
                    INSERT INTO SINH_VIEN (MaSV, HoTenSV, Phai, NgaySinh, MaLop, QueQuan, SDT, Email) 
                    VALUES (@MaSV, @HoTenSV, @Phai, @NgaySinh, @MaLop, @QueQuan, @SDT, @Email)";

                var insertParams = new[]
                {
                    new SqlParameter("@MaSV", model.MaSV.Trim()),
                    new SqlParameter("@HoTenSV", model.HoTenSV.Trim()),
                    new SqlParameter("@Phai", model.Phai),
                    new SqlParameter("@NgaySinh", (object?)model.NgaySinh ?? DBNull.Value),
                    new SqlParameter("@MaLop", (object?)model.MaLop?.Trim() ?? DBNull.Value),
                    new SqlParameter("@QueQuan", (object?)model.QueQuan?.Trim() ?? DBNull.Value),
                    new SqlParameter("@SDT", (object?)model.SDT?.Trim() ?? DBNull.Value),
                    new SqlParameter("@Email", (object?)model.Email?.Trim() ?? DBNull.Value)
                };

                await _dbHelper.ExecuteNonQueryAsync(insertQuery, insertParams);

                TempData["SuccessMessage"] = $"Thêm mới sinh viên {model.HoTenSV} ({model.MaSV}) thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi thêm sinh viên");
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi lưu sinh viên. Vui lòng liên hệ quản trị viên.");
                return View(model);
            }
        }

        // GET: Student/Edit/6551071062
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Mã sinh viên không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                string query = "SELECT MaSV, HoTenSV, Phai, NgaySinh, MaLop, QueQuan, SDT, Email FROM SINH_VIEN WHERE MaSV = @MaSV";
                var dt = await _dbHelper.ExecuteQueryAsync(query, new[] { new SqlParameter("@MaSV", id.Trim()) });

                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy sinh viên với mã '{id}'!";
                    return RedirectToAction(nameof(Index));
                }

                var row = dt.Rows[0];
                var model = new SinhVien
                {
                    MaSV = row["MaSV"].ToString()!,
                    HoTenSV = row["HoTenSV"].ToString()!,
                    Phai = row["Phai"].ToString()!,
                    NgaySinh = row["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(row["NgaySinh"]) : null,
                    MaLop = row["MaLop"] != DBNull.Value ? row["MaLop"].ToString() : null,
                    QueQuan = row["QueQuan"] != DBNull.Value ? row["QueQuan"].ToString() : null,
                    SDT = row["SDT"] != DBNull.Value ? row["SDT"].ToString() : null,
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null
                };

                return View(model);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi lấy thông tin sinh viên mã {MaSV}", id);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thông tin sinh viên mã {MaSV}", id);
                TempData["ErrorMessage"] = "Lỗi hệ thống khi tải thông tin sinh viên. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Student/Edit/6551071062
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Edit(string id, SinhVien model)
        {
            if (id != model.MaSV)
            {
                TempData["ErrorMessage"] = "Mã sinh viên không khớp!";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                string updateQuery = @"
                    UPDATE SINH_VIEN 
                    SET HoTenSV = @HoTenSV, 
                        Phai = @Phai, 
                        NgaySinh = @NgaySinh, 
                        MaLop = @MaLop, 
                        QueQuan = @QueQuan, 
                        SDT = @SDT, 
                        Email = @Email 
                    WHERE MaSV = @MaSV";

                var updateParams = new[]
                {
                    new SqlParameter("@MaSV", model.MaSV.Trim()),
                    new SqlParameter("@HoTenSV", model.HoTenSV.Trim()),
                    new SqlParameter("@Phai", model.Phai),
                    new SqlParameter("@NgaySinh", (object?)model.NgaySinh ?? DBNull.Value),
                    new SqlParameter("@MaLop", (object?)model.MaLop?.Trim() ?? DBNull.Value),
                    new SqlParameter("@QueQuan", (object?)model.QueQuan?.Trim() ?? DBNull.Value),
                    new SqlParameter("@SDT", (object?)model.SDT?.Trim() ?? DBNull.Value),
                    new SqlParameter("@Email", (object?)model.Email?.Trim() ?? DBNull.Value)
                };

                await _dbHelper.ExecuteNonQueryAsync(updateQuery, updateParams);

                TempData["SuccessMessage"] = $"Cập nhật thông tin sinh viên {model.HoTenSV} thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi cập nhật sinh viên");
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi cập nhật: Vui lòng liên hệ quản trị viên.");
                return View(model);
            }
        }

        // POST: Student/Delete/6551071062
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Mã sinh viên không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Kiểm tra các ràng buộc khóa ngoại (THAM_GIA, DIEM_DANH, LICH_SU_CHUC_VU, KHEN_THUONG_KY_LUAT)
                string checkQuery = @"
                    SELECT 
                        (SELECT COUNT(1) FROM THAM_GIA WHERE MaSV = @MaSV) +
                        (SELECT COUNT(1) FROM DIEM_DANH WHERE MaSV = @MaSV) +
                        (SELECT COUNT(1) FROM LICH_SU_CHUC_VU WHERE MaSV = @MaSV) +
                        (SELECT COUNT(1) FROM KHEN_THUONG_KY_LUAT WHERE MaSV = @MaSV)";

                int refCount = await _dbHelper.ExecuteScalarAsync<int>(checkQuery, new[] { new SqlParameter("@MaSV", id.Trim()) });
                if (refCount > 0)
                {
                    TempData["ErrorMessage"] = $"Không thể xóa sinh viên '{id}' vì đã có dữ liệu tham gia CLB, điểm danh hoặc khen thưởng/kỷ luật liên quan!";
                    return RedirectToAction(nameof(Index));
                }

                // Thực hiện xóa sinh viên
                string deleteQuery = "DELETE FROM SINH_VIEN WHERE MaSV = @MaSV";
                await _dbHelper.ExecuteNonQueryAsync(deleteQuery, new[] { new SqlParameter("@MaSV", id.Trim()) });

                TempData["SuccessMessage"] = $"Đã xóa sinh viên mã '{id}' thành công khỏi hệ thống!";
            }
            catch (DatabaseException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xóa sinh viên");
                TempData["ErrorMessage"] = "Không thể xóa sinh viên do xảy ra lỗi hệ thống. Vui lòng liên hệ quản trị viên.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static DateTime ParseTimelineStartDate(string? thoiGian)
        {
            if (!string.IsNullOrWhiteSpace(thoiGian) && thoiGian.Length >= 10)
            {
                string datePart = thoiGian.Substring(0, 10);
                if (DateTime.TryParseExact(datePart, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                {
                    return parsed;
                }
            }
            return DateTime.MaxValue;
        }
    }
}
