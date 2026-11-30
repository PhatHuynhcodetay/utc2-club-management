using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    /// <summary>
    /// Controller phụ trách phân hệ Quản lý Thành viên & Ban chủ nhiệm (THAM_GIA & LICH_SU_CHUC_VU)
    /// Tích hợp View SQL v_DanhSachThanhVienChiTiet để hiển thị danh sách thành viên chi tiết toàn trường,
    /// và Stored Procedure sp_ThemThanhVienCLB để tiếp nhận thành viên mới.
    /// </summary>
    [Authorize(Roles = "ADMIN,CHU_NHIEM")]
    public class ClubMemberController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<ClubMemberController> _logger;

        public ClubMemberController(
            IDbHelper dbHelper,
            IPasswordService passwordService,
            ILogger<ClubMemberController> logger)
        {
            _dbHelper = dbHelper;
            _passwordService = passwordService;
            _logger = logger;
        }

        // GET: ClubMember
        public async Task<IActionResult> Index(string? maClb, string? trangThai, string? xepLoai, string? keyword)
        {
            string? scopedMaClb = GetScopedClubId();
            var viewModel = new ClubMemberFilterViewModel
            {
                MaCLB = !string.IsNullOrEmpty(scopedMaClb) ? scopedMaClb : (string.IsNullOrWhiteSpace(maClb) ? null : maClb.Trim()),
                TrangThai = string.IsNullOrWhiteSpace(trangThai) ? null : trangThai.Trim(),
                XepLoai = string.IsNullOrWhiteSpace(xepLoai) ? null : xepLoai.Trim(),
                Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()
            };

            try
            {
                // 1. Truy vấn danh sách thành viên chi tiết từ View SQL v_DanhSachThanhVienChiTiet
                string query = @"
                    SELECT 
                        MaSV,
                        HoTenSV,
                        Phai,
                        MaLop,
                        SDT,
                        Email,
                        MaCLB,
                        TenCLB,
                        PhanLoai,
                        NgayGiaNhap,
                        NgayRoiDi,
                        TrangThaiHoatDong,
                        XepLoai,
                        HinhThucRoi,
                        LyDoRoi,
                        NguoiQuyetDinhRoi,
                        ChucVuHienTai,
                        NhiemKy
                    FROM v_DanhSachThanhVienChiTiet
                    WHERE (@MaCLB IS NULL OR MaCLB = @MaCLB)
                      AND (@TrangThai IS NULL OR TrangThaiHoatDong = @TrangThai)
                      AND (@XepLoai IS NULL OR XepLoai = @XepLoai)
                      AND (@Keyword IS NULL OR MaSV LIKE '%' + @Keyword + '%' OR HoTenSV LIKE '%' + @Keyword + '%')
                    ORDER BY 
                        TenCLB ASC,
                        CASE ChucVuHienTai
                            WHEN N'Chủ nhiệm' THEN 1
                            WHEN N'Phó chủ nhiệm' THEN 2
                            WHEN N'Trưởng ban' THEN 3
                            ELSE 4
                        END,
                        HoTenSV ASC";

                var parameters = new[]
                {
                    new SqlParameter("@MaCLB", (object?)viewModel.MaCLB ?? DBNull.Value),
                    new SqlParameter("@TrangThai", (object?)viewModel.TrangThai ?? DBNull.Value),
                    new SqlParameter("@XepLoai", (object?)viewModel.XepLoai ?? DBNull.Value),
                    new SqlParameter("@Keyword", (object?)viewModel.Keyword ?? DBNull.Value)
                };

                var dt = await _dbHelper.ExecuteQueryAsync(query, parameters);
                foreach (DataRow row in dt.Rows)
                {
                    viewModel.Members.Add(new ClubMemberDetailViewModel
                    {
                        MaSV = row["MaSV"].ToString() ?? string.Empty,
                        HoTenSV = row["HoTenSV"].ToString() ?? string.Empty,
                        Phai = row["Phai"].ToString() ?? "Nam",
                        MaLop = row["MaLop"].ToString() ?? string.Empty,
                        SDT = row["SDT"] != DBNull.Value ? row["SDT"].ToString() : null,
                        Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null,
                        MaCLB = row["MaCLB"].ToString() ?? string.Empty,
                        TenCLB = row["TenCLB"].ToString() ?? string.Empty,
                        PhanLoai = row["PhanLoai"].ToString() ?? string.Empty,
                        NgayGiaNhap = row["NgayGiaNhap"] != DBNull.Value ? Convert.ToDateTime(row["NgayGiaNhap"]) : DateTime.MinValue,
                        NgayRoiDi = row["NgayRoiDi"] != DBNull.Value ? Convert.ToDateTime(row["NgayRoiDi"]) : null,
                        TrangThaiHoatDong = row["TrangThaiHoatDong"].ToString() ?? "Đang tham gia",
                        XepLoai = row["XepLoai"] != DBNull.Value ? row["XepLoai"].ToString() : null,
                        HinhThucRoi = row["HinhThucRoi"] != DBNull.Value ? row["HinhThucRoi"].ToString() : null,
                        LyDoRoi = row["LyDoRoi"] != DBNull.Value ? row["LyDoRoi"].ToString() : null,
                        NguoiQuyetDinhRoi = row["NguoiQuyetDinhRoi"] != DBNull.Value ? row["NguoiQuyetDinhRoi"].ToString() : null,
                        ChucVuHienTai = row["ChucVuHienTai"].ToString() ?? "Thành viên",
                        NhiemKy = row["NhiemKy"] != DBNull.Value ? row["NhiemKy"].ToString() : null
                    });
                }

                // 2. Tải danh mục CLB và các danh mục lọc cho Dropdown
                viewModel.ClubList = await LoadClubSelectListAsync(viewModel.MaCLB);
                viewModel.TrangThaiList = BuildTrangThaiSelectList(viewModel.TrangThai);
                viewModel.XepLoaiList = BuildXepLoaiSelectList(viewModel.XepLoai);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải danh sách thành viên chi tiết");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách thành viên chi tiết");
                TempData["ErrorMessage"] = "Không thể tải danh sách thành viên. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // GET: ClubMember/Create
        public async Task<IActionResult> Create(string? maClb)
        {
            string? scopedMaClb = GetScopedClubId();
            var viewModel = new AddMemberViewModel
            {
                MaCLB = !string.IsNullOrEmpty(scopedMaClb) ? scopedMaClb : (maClb ?? string.Empty),
                NgayGiaNhap = DateTime.Today
            };

            await PopulateAddMemberOptionsAsync(viewModel);
            return View(viewModel);
        }

        // POST: ClubMember/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddMemberViewModel model)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !string.Equals(model.MaCLB?.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                await PopulateAddMemberOptionsAsync(model);
                return View(model);
            }

            try
            {
                // Thực thi Stored Procedure sp_ThemThanhVienCLB
                var parameters = new[]
                {
                    new SqlParameter("@MaSV", model.MaSV),
                    new SqlParameter("@MaCLB", model.MaCLB),
                    new SqlParameter("@NgayGiaNhap", model.NgayGiaNhap.Date)
                };

                await _dbHelper.ExecuteStoredProcedureNonQueryAsync("sp_ThemThanhVienCLB", parameters);

                TempData["SuccessMessage"] = $"Tiếp nhận sinh viên [{model.MaSV}] vào CLB [{model.MaCLB}] thành công!";
                return RedirectToAction(nameof(Index), new { maClb = model.MaCLB });
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi gọi sp_ThemThanhVienCLB");
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi tiếp nhận thành viên");
                ModelState.AddModelError("", "Đã xảy ra lỗi hệ thống khi tiếp nhận thành viên. Vui lòng liên hệ quản trị viên.");
            }

            await PopulateAddMemberOptionsAsync(model);
            return View(model);
        }

        // POST: ClubMember/Leave
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Leave(LeaveClubMemberViewModel model)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !string.Equals(model.MaCLB?.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m));
                TempData["ErrorMessage"] = string.Join(" ", errors);
                return RedirectToAction(nameof(Index), new { maClb = model.MaCLB });
            }

            try
            {
                string nguoiQuyetDinh = string.IsNullOrWhiteSpace(model.NguoiQuyetDinhRoi)
                    ? "Ban Chủ Nhiệm CLB"
                    : model.NguoiQuyetDinhRoi.Trim();

                // Gọi Stored Procedure sp_CapNhatRoiCLB với đầy đủ 6 SqlParameter
                var parameters = new[]
                {
                    new SqlParameter("@MaSV", SqlDbType.VarChar, 15) { Value = (model.MaSV ?? string.Empty).Trim() },
                    new SqlParameter("@MaCLB", SqlDbType.VarChar, 15) { Value = (model.MaCLB ?? string.Empty).Trim() },
                    new SqlParameter("@NgayRoiDi", SqlDbType.Date) { Value = DateTime.Today },
                    new SqlParameter("@HinhThucRoi", SqlDbType.NVarChar, 50) { Value = model.HinhThucRoi.Trim() },
                    new SqlParameter("@LyDoRoi", SqlDbType.NVarChar, 500) { Value = model.LyDoRoi.Trim() },
                    new SqlParameter("@NguoiQuyetDinhRoi", SqlDbType.NVarChar, 100) { Value = nguoiQuyetDinh }
                };

                await _dbHelper.ExecuteNonQueryAsync("sp_CapNhatRoiCLB", parameters, CommandType.StoredProcedure);
                TempData["SuccessMessage"] = $"Đã cập nhật trạng thái rời CLB [{model.MaCLB}] ({model.HinhThucRoi}) cho sinh viên [{model.MaSV}] thành công!";
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi gọi sp_CapNhatRoiCLB");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi cập nhật rời CLB");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi cập nhật rời CLB. Vui lòng liên hệ quản trị viên.";
            }

            return RedirectToAction(nameof(Index), new { maClb = model.MaCLB });
        }

        // GET: ClubMember/Appoint
        public async Task<IActionResult> Appoint(string maSV, string maCLB)
        {
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(maCLB))
            {
                TempData["ErrorMessage"] = "Thông tin xác định sinh viên và CLB không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !string.Equals(maCLB.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            try
            {
                string query = @"
                    SELECT 
                        sv.MaSV, sv.HoTenSV, 
                        clb.MaCLB, clb.TenCLB, 
                        tg.TrangThaiHoatDong, tg.XepLoai,
                        ISNULL(lscv.ChucVu, N'Thành viên') AS ChucVuHienTai,
                        lscv.NhiemKy
                    FROM THAM_GIA tg
                    JOIN SINH_VIEN sv ON tg.MaSV = sv.MaSV
                    JOIN CLB_DOI_NHOM clb ON tg.MaCLB = clb.MaCLB
                    LEFT JOIN LICH_SU_CHUC_VU lscv ON tg.MaSV = lscv.MaSV AND tg.MaCLB = lscv.MaCLB AND lscv.NgayKetThuc IS NULL
                    WHERE tg.MaSV = @MaSV AND tg.MaCLB = @MaCLB";

                var parameters = new[]
                {
                    new SqlParameter("@MaSV", maSV.Trim()),
                    new SqlParameter("@MaCLB", maCLB.Trim())
                };

                var dt = await _dbHelper.ExecuteQueryAsync(query, parameters);
                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy hồ sơ tham gia của sinh viên trong CLB này.";
                    return RedirectToAction(nameof(Index));
                }

                var row = dt.Rows[0];
                string trangThai = row["TrangThaiHoatDong"].ToString()!;
                if (trangThai != "Đang tham gia")
                {
                    TempData["ErrorMessage"] = $"Sinh viên hiện đang ở trạng thái '{trangThai}' nên không đủ điều kiện bổ nhiệm chức vụ!";
                    return RedirectToAction(nameof(Index), new { maClb = maCLB });
                }

                int currentYear = DateTime.Today.Year;
                var viewModel = new AppointMemberViewModel
                {
                    MaSV = row["MaSV"].ToString()!,
                    HoTenSV = row["HoTenSV"].ToString()!,
                    MaCLB = row["MaCLB"].ToString()!,
                    TenCLB = row["TenCLB"].ToString()!,
                    ChucVuHienTai = row["ChucVuHienTai"].ToString()!,
                    XepLoai = row["XepLoai"] != DBNull.Value ? row["XepLoai"].ToString() : "Chưa đánh giá",
                    TrangThai = trangThai,
                    NhiemKy = row["NhiemKy"] != DBNull.Value ? row["NhiemKy"].ToString()! : $"{currentYear}-{currentYear + 1}",
                    NgayBoNhiem = DateTime.Today
                };

                PopulateAppointRoleList(viewModel);
                return View(viewModel);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải thông tin bổ nhiệm sinh viên");
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải thông tin bổ nhiệm sinh viên");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi tải dữ liệu bổ nhiệm. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: ClubMember/Appoint
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Appoint(AppointMemberViewModel model)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !string.Equals(model.MaCLB?.Trim(), scopedMaClb, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            PopulateAppointRoleList(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Mục 2: Chỉ ADMIN được bổ nhiệm chức vụ "Chủ nhiệm"
            if (string.Equals(model.ChucVuMoi?.Trim(), "Chủ nhiệm", StringComparison.OrdinalIgnoreCase) && !User.IsInRole("ADMIN"))
            {
                ModelState.AddModelError("ChucVuMoi", "Chỉ cán bộ Đoàn - Hội được bổ nhiệm Chủ nhiệm CLB");
                return View(model);
            }

            try
            {
                // Mục 1: Lấy XepLoai thật từ bảng THAM_GIA trên server (không tin model.XepLoai từ client)
                string checkMemberSql = @"
                    SELECT TOP 1 XepLoai, TrangThaiHoatDong
                    FROM THAM_GIA
                    WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang tham gia'";
                var dtMember = await _dbHelper.ExecuteQueryAsync(checkMemberSql, new[]
                {
                    new SqlParameter("@MaSV", (model.MaSV ?? string.Empty).Trim()),
                    new SqlParameter("@MaCLB", (model.MaCLB ?? string.Empty).Trim())
                });

                if (dtMember.Rows.Count == 0)
                {
                    ModelState.AddModelError("", "Không tìm thấy hồ sơ đang tham gia CLB của sinh viên này để bổ nhiệm.");
                    return View(model);
                }

                string? serverXepLoai = dtMember.Rows[0]["XepLoai"] != DBNull.Value
                    ? dtMember.Rows[0]["XepLoai"].ToString()
                    : null;
                model.XepLoai = serverXepLoai ?? "Chưa đánh giá";

                // Kiểm tra điều kiện xếp loại hoạt động từ dữ liệu server
                if (string.Equals(serverXepLoai?.Trim(), "Kém", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("", "Tiêu chuẩn bổ nhiệm không đạt: Sinh viên có xếp loại hoạt động 'Kém' không thể bổ nhiệm vào Ban chủ nhiệm hoặc chức vụ cán sự CLB!");
                    return View(model);
                }

                // Thực thi cập nhật LICH_SU_CHUC_VU và đồng bộ TAI_KHOAN (nếu bổ nhiệm Chủ nhiệm) trong cùng một SqlTransaction
                string maSvClean = (model.MaSV ?? string.Empty).Trim();
                string maClbClean = (model.MaCLB ?? string.Empty).Trim();
                string nhiemKyClean = (model.NhiemKy ?? string.Empty).Trim();
                string chucVuMoiClean = (model.ChucVuMoi ?? string.Empty).Trim();
                DateTime ngayBoNhiemDate = model.NgayBoNhiem.Date;

                await _dbHelper.ExecuteTransactionAsync(async (conn, tran) =>
                {
                    // 1. Cập nhật LICH_SU_CHUC_VU (kích hoạt Trigger TRG_KiemTraDieuKienBoNhiem)
                    string appointSql = @"
                        IF @ChucVuMoi = N'Chủ nhiệm'
                        BEGIN
                            UPDATE LICH_SU_CHUC_VU
                            SET NgayKetThuc = @NgayBoNhiem
                            WHERE MaCLB = @MaCLB
                              AND ChucVu = N'Chủ nhiệm'
                              AND NgayKetThuc IS NULL
                              AND MaSV <> @MaSV;
                        END;

                        IF EXISTS (SELECT 1 FROM LICH_SU_CHUC_VU WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy)
                        BEGIN
                            UPDATE LICH_SU_CHUC_VU
                            SET ChucVu = @ChucVuMoi,
                                NgayBoNhiem = @NgayBoNhiem,
                                NgayKetThuc = NULL
                            WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NhiemKy = @NhiemKy;
                        END
                        ELSE
                        BEGIN
                            UPDATE LICH_SU_CHUC_VU
                            SET NgayKetThuc = @NgayBoNhiem
                            WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NgayKetThuc IS NULL;

                            INSERT INTO LICH_SU_CHUC_VU (MaSV, MaCLB, NhiemKy, ChucVu, NgayBoNhiem, NgayKetThuc)
                            VALUES (@MaSV, @MaCLB, @NhiemKy, @ChucVuMoi, @NgayBoNhiem, NULL);
                        END;";

                    await using (var cmdAppoint = conn.CreateCommand())
                    {
                        cmdAppoint.Transaction = tran;
                        cmdAppoint.CommandText = appointSql;
                        cmdAppoint.Parameters.Add(new SqlParameter("@MaSV", maSvClean));
                        cmdAppoint.Parameters.Add(new SqlParameter("@MaCLB", maClbClean));
                        cmdAppoint.Parameters.Add(new SqlParameter("@NhiemKy", nhiemKyClean));
                        cmdAppoint.Parameters.Add(new SqlParameter("@ChucVuMoi", chucVuMoiClean));
                        cmdAppoint.Parameters.Add(new SqlParameter("@NgayBoNhiem", ngayBoNhiemDate));
                        await cmdAppoint.ExecuteNonQueryAsync();
                    }

                    // 2. Nếu bổ nhiệm "Chủ nhiệm": đồng bộ tài khoản CHU_NHIEM của CLB trong cùng transaction
                    if (string.Equals(chucVuMoiClean, "Chủ nhiệm", StringComparison.OrdinalIgnoreCase))
                    {
                        string hoTenSv = (model.HoTenSV ?? string.Empty).Trim();
                        await using (var cmdName = conn.CreateCommand())
                        {
                            cmdName.Transaction = tran;
                            cmdName.CommandText = "SELECT TOP 1 HoTenSV FROM SINH_VIEN WHERE MaSV = @MaSV";
                            cmdName.Parameters.Add(new SqlParameter("@MaSV", maSvClean));
                            var nameObj = await cmdName.ExecuteScalarAsync();
                            if (nameObj != null && nameObj != DBNull.Value)
                            {
                                hoTenSv = nameObj.ToString()!.Trim();
                            }
                        }

                        string hoTenCn = $"CN {hoTenSv}";

                        string? existingAccount = null;
                        await using (var cmdFind = conn.CreateCommand())
                        {
                            cmdFind.Transaction = tran;
                            cmdFind.CommandText = "SELECT TOP 1 TenDangNhap FROM TAI_KHOAN WHERE MaCLB = @MaCLB AND VaiTro = 'CHU_NHIEM' ORDER BY TenDangNhap ASC";
                            cmdFind.Parameters.Add(new SqlParameter("@MaCLB", maClbClean));
                            var accObj = await cmdFind.ExecuteScalarAsync();
                            if (accObj != null && accObj != DBNull.Value)
                            {
                                existingAccount = accObj.ToString()!.Trim();
                            }
                        }

                        if (!string.IsNullOrEmpty(existingAccount))
                        {
                            string tempHash = _passwordService.HashPassword(existingAccount, maSvClean);
                            await using var cmdUpdAcc = conn.CreateCommand();
                            cmdUpdAcc.Transaction = tran;
                            cmdUpdAcc.CommandText = @"
                                UPDATE TAI_KHOAN
                                SET MaSV = @MaSV,
                                    HoTen = @HoTen,
                                    MatKhau = @MatKhau,
                                    BatBuocDoiMatKhau = 1
                                WHERE TenDangNhap = @TenDangNhap";
                            cmdUpdAcc.Parameters.Add(new SqlParameter("@MaSV", SqlDbType.VarChar, 15) { Value = maSvClean });
                            cmdUpdAcc.Parameters.Add(new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = hoTenCn });
                            cmdUpdAcc.Parameters.Add(new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = tempHash });
                            cmdUpdAcc.Parameters.Add(new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = existingAccount });
                            await cmdUpdAcc.ExecuteNonQueryAsync();
                        }
                        else
                        {
                            string baseUsername = string.Equals(maClbClean, "GDT", StringComparison.OrdinalIgnoreCase)
                                ? "bcn_gdt"
                                : $"cn_{maClbClean.ToLowerInvariant()}";
                            string candidateUsername = baseUsername;
                            int suffix = 2;
                            while (true)
                            {
                                await using var cmdCheck = conn.CreateCommand();
                                cmdCheck.Transaction = tran;
                                cmdCheck.CommandText = "SELECT COUNT(1) FROM TAI_KHOAN WHERE TenDangNhap = @TenDangNhap";
                                cmdCheck.Parameters.Add(new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = candidateUsername });
                                int count = Convert.ToInt32(await cmdCheck.ExecuteScalarAsync());
                                if (count == 0) break;
                                candidateUsername = $"{baseUsername}_{suffix}";
                                suffix++;
                            }

                            string tempHash = _passwordService.HashPassword(candidateUsername, maSvClean);
                            await using var cmdInsAcc = conn.CreateCommand();
                            cmdInsAcc.Transaction = tran;
                            cmdInsAcc.CommandText = @"
                                INSERT INTO TAI_KHOAN (TenDangNhap, MatKhau, HoTen, VaiTro, MaCLB, MaSV, MaCB, BatBuocDoiMatKhau)
                                VALUES (@TenDangNhap, @MatKhau, @HoTen, 'CHU_NHIEM', @MaCLB, @MaSV, NULL, 1)";
                            cmdInsAcc.Parameters.Add(new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = candidateUsername });
                            cmdInsAcc.Parameters.Add(new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = tempHash });
                            cmdInsAcc.Parameters.Add(new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = hoTenCn });
                            cmdInsAcc.Parameters.Add(new SqlParameter("@MaCLB", SqlDbType.VarChar, 15) { Value = maClbClean });
                            cmdInsAcc.Parameters.Add(new SqlParameter("@MaSV", SqlDbType.VarChar, 15) { Value = maSvClean });
                            await cmdInsAcc.ExecuteNonQueryAsync();
                        }
                    }
                });

                TempData["SuccessMessage"] = $"Bổ nhiệm chức vụ [{model.ChucVuMoi}] cho sinh viên {model.HoTenSV} ({model.MaSV}) thành công!";
                return RedirectToAction(nameof(Index), new { maClb = model.MaCLB });
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi bổ nhiệm chức vụ qua Trigger TRG_KiemTraDieuKienBoNhiem");
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi bổ nhiệm chức vụ");
                ModelState.AddModelError("", "Đã xảy ra lỗi hệ thống khi bổ nhiệm chức vụ. Vui lòng liên hệ quản trị viên.");
                return View(model);
            }
        }

        // --- CÁC HÀM TRỢ GIÚP DỮ LIỆU ---

        private void PopulateAppointRoleList(AppointMemberViewModel model)
        {
            if (!User.IsInRole("ADMIN"))
            {
                model.RoleList = model.RoleList
                    .Where(r => !string.Equals(r.Value, "Chủ nhiệm", StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        private async Task PopulateAddMemberOptionsAsync(AddMemberViewModel model)
        {
            model.StudentList = await LoadStudentSelectListAsync(model.MaSV);
            model.ClubList = await LoadActiveClubSelectListAsync(model.MaCLB);
        }

        private async Task<List<SelectListItem>> LoadStudentSelectListAsync(string? selectedMaSV)
        {
            var list = new List<SelectListItem>();
            try
            {
                string query = "SELECT MaSV, HoTenSV, MaLop FROM SINH_VIEN ORDER BY HoTenSV";
                var dt = await _dbHelper.ExecuteQueryAsync(query);
                foreach (DataRow row in dt.Rows)
                {
                    string ma = row["MaSV"].ToString()!;
                    string ten = row["HoTenSV"].ToString()!;
                    string lop = row["MaLop"].ToString()!;
                    list.Add(new SelectListItem
                    {
                        Value = ma,
                        Text = $"[{ma}] {ten} ({lop})",
                        Selected = (ma == selectedMaSV)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách sinh viên");
            }
            return list;
        }

        private string? GetScopedClubId()
        {
            if (User.IsInRole("CHU_NHIEM"))
            {
                string? maClb = User.FindFirst("MaCLB")?.Value;
                return string.IsNullOrWhiteSpace(maClb) ? "__NONE__" : maClb.Trim();
            }
            return null;
        }

        private async Task<List<SelectListItem>> LoadActiveClubSelectListAsync(string? selectedMaCLB)
        {
            var list = new List<SelectListItem>();
            try
            {
                string? scopedMaClb = GetScopedClubId();
                string query = @"
                    SELECT MaCLB, TenCLB, PhanLoai
                    FROM CLB_DOI_NHOM
                    WHERE TrangThaiHoatDong = N'Đang hoạt động'
                      AND (@ScopedMaCLB IS NULL OR MaCLB = @ScopedMaCLB)
                    ORDER BY PhanLoai, TenCLB";
                var dt = await _dbHelper.ExecuteQueryAsync(query, new[]
                {
                    new SqlParameter("@ScopedMaCLB", (object?)scopedMaClb ?? DBNull.Value)
                });
                foreach (DataRow row in dt.Rows)
                {
                    string ma = row["MaCLB"].ToString()!;
                    string ten = row["TenCLB"].ToString()!;
                    string loai = row["PhanLoai"].ToString()!;
                    list.Add(new SelectListItem
                    {
                        Value = ma,
                        Text = $"[{loai}] {ten} ({ma})",
                        Selected = (ma == selectedMaCLB)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách CLB đang hoạt động");
            }
            return list;
        }

        private async Task<List<SelectListItem>> LoadClubSelectListAsync(string? selectedMaCLB)
        {
            var list = new List<SelectListItem>();
            try
            {
                string? scopedMaClb = GetScopedClubId();
                string query = @"
                    SELECT MaCLB, TenCLB, PhanLoai
                    FROM CLB_DOI_NHOM
                    WHERE (@ScopedMaCLB IS NULL OR MaCLB = @ScopedMaCLB)
                    ORDER BY PhanLoai, TenCLB";
                var dt = await _dbHelper.ExecuteQueryAsync(query, new[]
                {
                    new SqlParameter("@ScopedMaCLB", (object?)scopedMaClb ?? DBNull.Value)
                });
                foreach (DataRow row in dt.Rows)
                {
                    string ma = row["MaCLB"].ToString()!;
                    string ten = row["TenCLB"].ToString()!;
                    string loai = row["PhanLoai"].ToString()!;
                    list.Add(new SelectListItem
                    {
                        Value = ma,
                        Text = $"[{loai}] {ten}",
                        Selected = (ma == selectedMaCLB)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách CLB");
            }
            return list;
        }

        private static List<SelectListItem> BuildTrangThaiSelectList(string? selectedTrangThai)
        {
            var options = new[] { "Đang tham gia", "Tạm nghỉ", "Đã nghỉ" };
            return options.Select(t => new SelectListItem
            {
                Value = t,
                Text = t,
                Selected = (t == selectedTrangThai)
            }).ToList();
        }

        private static List<SelectListItem> BuildXepLoaiSelectList(string? selectedXepLoai)
        {
            var options = new[] { "Tích cực", "Khá", "Trung bình", "Kém", "Chưa đánh giá" };
            return options.Select(x => new SelectListItem
            {
                Value = x,
                Text = x,
                Selected = (x == selectedXepLoai)
            }).ToList();
        }
    }
}
