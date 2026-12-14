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
    /// Controller phụ trách phân hệ Quản lý Khen thưởng & Kỷ luật (KHEN_THUONG_KY_LUAT)
    /// </summary>
    public class RewardDisciplineController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<RewardDisciplineController> _logger;

        public RewardDisciplineController(IDbHelper dbHelper, ILogger<RewardDisciplineController> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: RewardDiscipline
        public async Task<IActionResult> Index(string? tab, string? loaiQuyetDinh, string? loaiDoiTuong, string? searchTerm, int page = 1, int pageSize = 10)
        {
            bool isAdmin = User.IsInRole("ADMIN");
            bool isChuNhiem = !isAdmin && User.IsInRole("CHU_NHIEM");
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 5, 50);

            string activeTab = isChuNhiem
                ? (tab == "toan-truong" ? "toan-truong" : "noi-bo")
                : (!isAdmin ? (tab == "tap-the" ? "tap-the" : "ca-nhan") : string.Empty);

            var viewModel = new RewardDisciplineListViewModel
            {
                Tab = activeTab,
                LoaiQuyetDinh = isAdmin || (isChuNhiem && activeTab == "noi-bo") ? loaiQuyetDinh?.Trim() : "Khen thưởng",
                LoaiDoiTuong = loaiDoiTuong?.Trim(),
                SearchTerm = searchTerm?.Trim(),
                Page = page,
                PageSize = pageSize
            };

            try
            {
                string sql = @"
                    SELECT 
                        kt.SoQuyetDinh,
                        kt.NgayCap,
                        kt.LoaiQuyetDinh,
                        kt.CapBanHanh,
                        kt.HinhThuc,
                        kt.MaSV,
                        sv.HoTenSV,
                        sv.MaLop,
                        kt.MaCLB,
                        clb.TenCLB,
                        kt.LyDo
                    FROM KHEN_THUONG_KY_LUAT kt
                    LEFT JOIN SINH_VIEN sv ON kt.MaSV = sv.MaSV
                    LEFT JOIN CLB_DOI_NHOM clb ON kt.MaCLB = clb.MaCLB
                    WHERE 1 = 1";

                var parameters = new List<SqlParameter>();

                if (isAdmin)
                {
                    if (!string.IsNullOrWhiteSpace(viewModel.LoaiQuyetDinh) && viewModel.LoaiQuyetDinh != "Tất cả")
                    {
                        sql += " AND kt.LoaiQuyetDinh = @LoaiQuyetDinh";
                        parameters.Add(new SqlParameter("@LoaiQuyetDinh", viewModel.LoaiQuyetDinh));
                    }

                    if (viewModel.LoaiDoiTuong == "CaNhan")
                    {
                        sql += " AND kt.MaSV IS NOT NULL";
                    }
                    else if (viewModel.LoaiDoiTuong == "TapThe")
                    {
                        sql += " AND kt.MaCLB IS NOT NULL";
                    }
                }
                else if (isChuNhiem)
                {
                    string scopedMaClb = User.FindFirst("MaCLB")?.Value?.Trim() ?? "__NONE__";
                    viewModel.ScopedMaCLB = scopedMaClb;

                    const string kpiSql = @"
                        SELECT
                            SUM(CASE WHEN kt.LoaiQuyetDinh = N'Khen thưởng' AND (kt.MaCLB = @ScopedMaCLB OR tg.MaSV IS NOT NULL) THEN 1 ELSE 0 END) AS InternalReward,
                            SUM(CASE WHEN kt.LoaiQuyetDinh = N'Kỷ luật' AND (kt.MaCLB = @ScopedMaCLB OR tg.MaSV IS NOT NULL) THEN 1 ELSE 0 END) AS InternalDiscipline,
                            SUM(CASE WHEN (kt.MaCLB = @ScopedMaCLB OR tg.MaSV IS NOT NULL) THEN 1 ELSE 0 END) AS InternalTotal,
                            SUM(CASE WHEN kt.LoaiQuyetDinh = N'Khen thưởng' THEN 1 ELSE 0 END) AS SchoolReward
                        FROM KHEN_THUONG_KY_LUAT kt
                        LEFT JOIN (
                            SELECT DISTINCT MaSV
                            FROM THAM_GIA
                            WHERE MaCLB = @ScopedMaCLB
                        ) tg ON kt.MaSV = tg.MaSV";
                    var kpiDt = await _dbHelper.ExecuteQueryAsync(kpiSql, new[] { new SqlParameter("@ScopedMaCLB", scopedMaClb) });
                    if (kpiDt.Rows.Count > 0)
                    {
                        var kr = kpiDt.Rows[0];
                        viewModel.InternalRewardCount = kr["InternalReward"] != DBNull.Value ? Convert.ToInt32(kr["InternalReward"]) : 0;
                        viewModel.InternalDisciplineCount = kr["InternalDiscipline"] != DBNull.Value ? Convert.ToInt32(kr["InternalDiscipline"]) : 0;
                        viewModel.InternalTotalCount = kr["InternalTotal"] != DBNull.Value ? Convert.ToInt32(kr["InternalTotal"]) : 0;
                        viewModel.SchoolRewardCount = kr["SchoolReward"] != DBNull.Value ? Convert.ToInt32(kr["SchoolReward"]) : 0;
                    }

                    if (activeTab == "noi-bo")
                    {
                        sql += " AND (kt.MaCLB = @ScopedMaCLB OR EXISTS (SELECT 1 FROM THAM_GIA tg WHERE tg.MaSV = kt.MaSV AND tg.MaCLB = @ScopedMaCLB))";
                        parameters.Add(new SqlParameter("@ScopedMaCLB", scopedMaClb));

                        if (!string.IsNullOrWhiteSpace(viewModel.LoaiQuyetDinh) && viewModel.LoaiQuyetDinh != "Tất cả")
                        {
                            sql += " AND kt.LoaiQuyetDinh = @LoaiQuyetDinh";
                            parameters.Add(new SqlParameter("@LoaiQuyetDinh", viewModel.LoaiQuyetDinh));
                        }
                    }
                    else
                    {
                        sql += " AND kt.LoaiQuyetDinh = N'Khen thưởng'";
                    }

                    if (viewModel.LoaiDoiTuong == "CaNhan")
                    {
                        sql += " AND kt.MaSV IS NOT NULL";
                    }
                    else if (viewModel.LoaiDoiTuong == "TapThe")
                    {
                        sql += " AND kt.MaCLB IS NOT NULL";
                    }
                }
                else
                {
                    const string publicCountSql = @"
                        SELECT
                            SUM(CASE WHEN LoaiQuyetDinh = N'Khen thưởng' AND MaSV IS NOT NULL THEN 1 ELSE 0 END) AS IndividualCount,
                            SUM(CASE WHEN LoaiQuyetDinh = N'Khen thưởng' AND MaCLB IS NOT NULL THEN 1 ELSE 0 END) AS ClubCount
                        FROM KHEN_THUONG_KY_LUAT";
                    var cntDt = await _dbHelper.ExecuteQueryAsync(publicCountSql);
                    if (cntDt.Rows.Count > 0)
                    {
                        viewModel.IndividualCount = cntDt.Rows[0]["IndividualCount"] != DBNull.Value ? Convert.ToInt32(cntDt.Rows[0]["IndividualCount"]) : 0;
                        viewModel.ClubCount = cntDt.Rows[0]["ClubCount"] != DBNull.Value ? Convert.ToInt32(cntDt.Rows[0]["ClubCount"]) : 0;
                    }

                    sql += activeTab == "tap-the"
                        ? " AND kt.LoaiQuyetDinh = N'Khen thưởng' AND kt.MaCLB IS NOT NULL"
                        : " AND kt.LoaiQuyetDinh = N'Khen thưởng' AND kt.MaSV IS NOT NULL";
                }

                if (!string.IsNullOrWhiteSpace(viewModel.SearchTerm))
                {
                    sql += @" AND (
                        kt.SoQuyetDinh LIKE @SearchPattern 
                        OR sv.HoTenSV LIKE @SearchPattern 
                        OR sv.MaSV LIKE @SearchPattern 
                        OR sv.MaLop LIKE @SearchPattern 
                        OR clb.TenCLB LIKE @SearchPattern 
                        OR clb.MaCLB LIKE @SearchPattern 
                        OR kt.LyDo LIKE @SearchPattern 
                        OR kt.HinhThuc LIKE @SearchPattern 
                        OR kt.CapBanHanh LIKE @SearchPattern
                    )";
                    parameters.Add(new SqlParameter("@SearchPattern", $"%{viewModel.SearchTerm}%"));
                }

                sql += " ORDER BY kt.NgayCap DESC, kt.SoQuyetDinh DESC";

                var dt = await _dbHelper.ExecuteQueryAsync(sql, parameters.Count > 0 ? parameters.ToArray() : null);

                var allItems = new List<RewardDisciplineItemViewModel>();
                foreach (DataRow row in dt.Rows)
                {
                    allItems.Add(new RewardDisciplineItemViewModel
                    {
                        SoQuyetDinh = row["SoQuyetDinh"].ToString()!,
                        NgayCap = Convert.ToDateTime(row["NgayCap"]),
                        LoaiQuyetDinh = row["LoaiQuyetDinh"].ToString()!,
                        CapBanHanh = row["CapBanHanh"] != DBNull.Value ? row["CapBanHanh"].ToString() : "",
                        HinhThuc = row["HinhThuc"] != DBNull.Value ? row["HinhThuc"].ToString() : "",
                        MaSV = row["MaSV"] != DBNull.Value ? row["MaSV"].ToString() : null,
                        HoTenSV = row["HoTenSV"] != DBNull.Value ? row["HoTenSV"].ToString() : null,
                        MaLop = row["MaLop"] != DBNull.Value ? row["MaLop"].ToString() : null,
                        MaCLB = row["MaCLB"] != DBNull.Value ? row["MaCLB"].ToString() : null,
                        TenCLB = row["TenCLB"] != DBNull.Value ? row["TenCLB"].ToString() : null,
                        LyDo = row["LyDo"] != DBNull.Value ? row["LyDo"].ToString() : ""
                    });
                }

                viewModel.TotalItems = allItems.Count;
                if (!isAdmin && !isChuNhiem)
                {
                    if (viewModel.Page > viewModel.TotalPages) viewModel.Page = viewModel.TotalPages;
                    viewModel.DanhSachQuyetDinh = allItems
                        .Skip((viewModel.Page - 1) * viewModel.PageSize)
                        .Take(viewModel.PageSize)
                        .ToList();
                }
                else
                {
                    viewModel.DanhSachQuyetDinh = allItems;
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải danh sách khen thưởng / kỷ luật");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách khen thưởng / kỷ luật");
                TempData["ErrorMessage"] = "Không thể tải danh sách khen thưởng / kỷ luật. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // GET: RewardDiscipline/Create
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create()
        {
            var viewModel = new RewardDisciplineFormViewModel
            {
                NgayBanHanh = DateTime.Today,
                LoaiQuyetDinh = "Khen thưởng",
                LoaiDoiTuong = "CaNhan",
                CapBanHanh = "Đoàn trường",
                HinhThuc = "Giấy khen"
            };

            await PopulateDropdownsAsync(viewModel);
            return View(viewModel);
        }

        // GET: RewardDiscipline/GetStudentClubs?maSV=...
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetStudentClubs(string? maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
            {
                return Json(Array.Empty<object>());
            }

            try
            {
                const string sql = @"
                    SELECT tg.MaCLB, clb.TenCLB, ISNULL(ls.ChucVu, N'Thành viên') AS ChucVu
                    FROM THAM_GIA tg
                    JOIN CLB_DOI_NHOM clb ON tg.MaCLB = clb.MaCLB
                    LEFT JOIN LICH_SU_CHUC_VU ls
                        ON ls.MaSV = tg.MaSV
                       AND ls.MaCLB = tg.MaCLB
                       AND ls.NgayKetThuc IS NULL
                    WHERE tg.MaSV = @MaSV
                      AND tg.TrangThaiHoatDong = N'Đang tham gia'
                    ORDER BY clb.TenCLB";

                var dt = await _dbHelper.ExecuteQueryAsync(sql, new[] { new SqlParameter("@MaSV", maSV.Trim()) });
                var result = dt.Rows.Cast<DataRow>().Select(r => new
                {
                    maCLB = r["MaCLB"].ToString(),
                    tenCLB = r["TenCLB"].ToString(),
                    chucVu = r["ChucVu"].ToString()
                });

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách CLB của sinh viên {MaSV}", maSV);
                return Json(Array.Empty<object>());
            }
        }

        // POST: RewardDiscipline/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create(RewardDisciplineFormViewModel model)
        {
            // Chuẩn hóa và xác thực đối tượng thụ hưởng theo logic XOR
            if (model.LoaiDoiTuong == "CaNhan")
            {
                model.MaCLB = null;
                if (string.IsNullOrWhiteSpace(model.MaSV))
                {
                    ModelState.AddModelError(nameof(model.MaSV), "Vui lòng chọn cá nhân sinh viên nhận quyết định.");
                }
            }
            else if (model.LoaiDoiTuong == "TapThe")
            {
                model.MaSV = null;
                if (string.IsNullOrWhiteSpace(model.MaCLB))
                {
                    ModelState.AddModelError(nameof(model.MaCLB), "Vui lòng chọn tập thể CLB / Đội / Nhóm nhận quyết định.");
                }
            }
            else
            {
                ModelState.AddModelError(nameof(model.LoaiDoiTuong), "Vui lòng chọn đối tượng thụ hưởng hợp lệ (Cá nhân hoặc Tập thể).");
            }

            // Kiểm tra trùng lặp số quyết định
            if (!string.IsNullOrWhiteSpace(model.SoQuyetDinh))
            {
                try
                {
                    string checkDupSql = "SELECT COUNT(1) FROM KHEN_THUONG_KY_LUAT WHERE SoQuyetDinh = @SoQuyetDinh";
                    var checkParam = new[] { new SqlParameter("@SoQuyetDinh", model.SoQuyetDinh.Trim()) };
                    int exists = await _dbHelper.ExecuteScalarAsync<int>(checkDupSql, checkParam);
                    if (exists > 0)
                    {
                        ModelState.AddModelError(nameof(model.SoQuyetDinh), $"Số quyết định '{model.SoQuyetDinh}' đã tồn tại trong hệ thống. Vui lòng nhập số khác.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi kiểm tra trùng số quyết định");
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model);
                return View(model);
            }

            try
            {
                await _dbHelper.ExecuteTransactionAsync(async (conn, trans) =>
                {
                    const string insertSql = @"
                        INSERT INTO KHEN_THUONG_KY_LUAT 
                            (SoQuyetDinh, NgayCap, LoaiQuyetDinh, CapBanHanh, HinhThuc, MaSV, MaCLB, LyDo)
                        VALUES 
                            (@SoQuyetDinh, @NgayCap, @LoaiQuyetDinh, @CapBanHanh, @HinhThuc, @MaSV, @MaCLB, @LyDo);";

                    using (var insertCmd = new SqlCommand(insertSql, conn, trans))
                    {
                        insertCmd.Parameters.AddWithValue("@SoQuyetDinh", model.SoQuyetDinh.Trim());
                        insertCmd.Parameters.AddWithValue("@NgayCap", model.NgayBanHanh.Date);
                        insertCmd.Parameters.AddWithValue("@LoaiQuyetDinh", model.LoaiQuyetDinh.Trim());
                        insertCmd.Parameters.AddWithValue("@CapBanHanh", (object?)model.CapBanHanh?.Trim() ?? DBNull.Value);
                        insertCmd.Parameters.AddWithValue("@HinhThuc", (object?)model.HinhThuc?.Trim() ?? DBNull.Value);
                        insertCmd.Parameters.AddWithValue("@MaSV", (model.LoaiDoiTuong == "CaNhan" && !string.IsNullOrWhiteSpace(model.MaSV)) ? model.MaSV.Trim() : (object)DBNull.Value);
                        insertCmd.Parameters.AddWithValue("@MaCLB", (model.LoaiDoiTuong == "TapThe" && !string.IsNullOrWhiteSpace(model.MaCLB)) ? model.MaCLB.Trim() : (object)DBNull.Value);
                        insertCmd.Parameters.AddWithValue("@LyDo", (object?)model.LyDo?.Trim() ?? DBNull.Value);
                        await insertCmd.ExecuteNonQueryAsync();
                    }

                    if (model.LoaiQuyetDinh == "Kỷ luật"
                        && model.LoaiDoiTuong == "CaNhan"
                        && !string.IsNullOrWhiteSpace(model.MaSV)
                        && !string.IsNullOrWhiteSpace(model.MaCLBKyluat))
                    {
                        string hinhThucVaLyDo = $"{model.HinhThuc} {model.LyDo}";
                        string maSv = model.MaSV.Trim();
                        string selectedClub = model.MaCLBKyluat.Trim();
                        var targetClubs = new List<string>();

                        if (string.Equals(selectedClub, "ALL", StringComparison.OrdinalIgnoreCase))
                        {
                            const string activeClubsSql = @"
                                SELECT MaCLB
                                FROM THAM_GIA
                                WHERE MaSV = @MaSV AND TrangThaiHoatDong = N'Đang tham gia'";
                            using var listCmd = new SqlCommand(activeClubsSql, conn, trans);
                            listCmd.Parameters.AddWithValue("@MaSV", maSv);
                            using var reader = await listCmd.ExecuteReaderAsync();
                            while (await reader.ReadAsync())
                            {
                                targetClubs.Add(reader.GetString(0));
                            }
                        }
                        else
                        {
                            const string checkActiveSql = @"
                                SELECT COUNT(1)
                                FROM THAM_GIA
                                WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang tham gia'";
                            using var checkCmd = new SqlCommand(checkActiveSql, conn, trans);
                            checkCmd.Parameters.AddWithValue("@MaSV", maSv);
                            checkCmd.Parameters.AddWithValue("@MaCLB", selectedClub);
                            int isActive = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());
                            if (isActive == 0)
                            {
                                throw new InvalidOperationException($"Sinh viên '{maSv}' hiện không ở trạng thái 'Đang tham gia' tại CLB '{selectedClub}'.");
                            }
                            targetClubs.Add(selectedClub);
                        }

                        bool isExpel = hinhThucVaLyDo.Contains("Buộc thôi sinh hoạt", StringComparison.OrdinalIgnoreCase)
                            || hinhThucVaLyDo.Contains("Buộc rời", StringComparison.OrdinalIgnoreCase)
                            || hinhThucVaLyDo.Contains("Khai trừ", StringComparison.OrdinalIgnoreCase);
                        bool isSuspend = !isExpel && hinhThucVaLyDo.Contains("Đình chỉ", StringComparison.OrdinalIgnoreCase);
                        string nguoiQuyetDinh = User.FindFirst(System.Security.Claims.ClaimTypes.GivenName)?.Value
                            ?? User.Identity?.Name
                            ?? "Ban Quản trị Đoàn - Hội";

                        foreach (string maClb in targetClubs)
                        {
                            if (isExpel)
                            {
                                using var spCmd = new SqlCommand("sp_CapNhatRoiCLB", conn, trans)
                                {
                                    CommandType = CommandType.StoredProcedure
                                };
                                spCmd.Parameters.AddWithValue("@MaSV", maSv);
                                spCmd.Parameters.AddWithValue("@MaCLB", maClb);
                                spCmd.Parameters.AddWithValue("@NgayRoiDi", model.NgayBanHanh.Date);
                                spCmd.Parameters.AddWithValue("@HinhThucRoi", "Buộc thôi sinh hoạt");
                                spCmd.Parameters.AddWithValue("@LyDoRoi", $"{model.LyDo?.Trim()} ({model.SoQuyetDinh.Trim()})");
                                spCmd.Parameters.AddWithValue("@NguoiQuyetDinhRoi", nguoiQuyetDinh);
                                await spCmd.ExecuteNonQueryAsync();
                            }
                            else if (isSuspend)
                            {
                                const string closeRoleSql = @"
                                    UPDATE LICH_SU_CHUC_VU
                                    SET NgayKetThuc = @NgayBanHanh
                                    WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND NgayKetThuc IS NULL;";
                                using (var roleCmd = new SqlCommand(closeRoleSql, conn, trans))
                                {
                                    roleCmd.Parameters.AddWithValue("@NgayBanHanh", model.NgayBanHanh.Date);
                                    roleCmd.Parameters.AddWithValue("@MaSV", maSv);
                                    roleCmd.Parameters.AddWithValue("@MaCLB", maClb);
                                    await roleCmd.ExecuteNonQueryAsync();
                                }

                                const string suspendSql = @"
                                    UPDATE THAM_GIA
                                    SET TrangThaiHoatDong = N'Tạm nghỉ'
                                    WHERE MaSV = @MaSV AND MaCLB = @MaCLB AND TrangThaiHoatDong = N'Đang tham gia';";
                                using (var suspendCmd = new SqlCommand(suspendSql, conn, trans))
                                {
                                    suspendCmd.Parameters.AddWithValue("@MaSV", maSv);
                                    suspendCmd.Parameters.AddWithValue("@MaCLB", maClb);
                                    await suspendCmd.ExecuteNonQueryAsync();
                                }
                            }
                        }
                    }
                });

                TempData["SuccessMessage"] = $"Ban hành quyết định {model.LoaiQuyetDinh.ToLower()} số '{model.SoQuyetDinh}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.MaCLBKyluat), ex.Message);
                await PopulateDropdownsAsync(model);
                return View(model);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi lưu quyết định khen thưởng / kỷ luật");

                if (ex.Message.Contains("CK_DoiTuongKhenThuong") || (ex.InnerException is SqlException sqlEx && sqlEx.Message.Contains("CK_DoiTuongKhenThuong")))
                {
                    ModelState.AddModelError(string.Empty, "Vi phạm ràng buộc cơ sở dữ liệu: Một quyết định chỉ được áp dụng cho duy nhất một đối tượng (Cá nhân hoặc Tập thể), không thể để trống hoặc chọn cả hai.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

                await PopulateDropdownsAsync(model);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi lưu quyết định khen thưởng / kỷ luật");
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi lưu quyết định. Vui lòng liên hệ quản trị viên.");
                await PopulateDropdownsAsync(model);
                return View(model);
            }
        }

        // GET: RewardDiscipline/Edit?soQuyetDinh=...
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Edit(string soQuyetDinh)
        {
            if (string.IsNullOrWhiteSpace(soQuyetDinh))
            {
                return NotFound();
            }

            try
            {
                const string sql = @"
                    SELECT kt.SoQuyetDinh, kt.NgayCap, kt.LoaiQuyetDinh, kt.CapBanHanh, kt.HinhThuc,
                           kt.MaSV, sv.HoTenSV, sv.MaLop, kt.MaCLB, clb.TenCLB, kt.LyDo
                    FROM KHEN_THUONG_KY_LUAT kt
                    LEFT JOIN SINH_VIEN sv ON kt.MaSV = sv.MaSV
                    LEFT JOIN CLB_DOI_NHOM clb ON kt.MaCLB = clb.MaCLB
                    WHERE kt.SoQuyetDinh = @SoQuyetDinh";

                var dt = await _dbHelper.ExecuteQueryAsync(sql, new[] { new SqlParameter("@SoQuyetDinh", soQuyetDinh.Trim()) });
                if (dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var row = dt.Rows[0];
                string? maSv = row["MaSV"] != DBNull.Value ? row["MaSV"].ToString() : null;
                string? maClb = row["MaCLB"] != DBNull.Value ? row["MaCLB"].ToString() : null;
                string targetDisplay = !string.IsNullOrEmpty(maSv)
                    ? $"Cá nhân: [{maSv}] {row["HoTenSV"]}" + (row["MaLop"] != DBNull.Value ? $" ({row["MaLop"]})" : "")
                    : $"Tập thể: [{maClb}] {row["TenCLB"]}";

                var viewModel = new RewardDisciplineFormViewModel
                {
                    OriginalSoQuyetDinh = row["SoQuyetDinh"].ToString()!,
                    SoQuyetDinh = row["SoQuyetDinh"].ToString()!,
                    NgayBanHanh = Convert.ToDateTime(row["NgayCap"]),
                    LoaiQuyetDinh = row["LoaiQuyetDinh"]?.ToString() ?? "Khen thưởng",
                    CapBanHanh = row["CapBanHanh"] != DBNull.Value ? row["CapBanHanh"].ToString()! : string.Empty,
                    HinhThuc = row["HinhThuc"] != DBNull.Value ? row["HinhThuc"].ToString()! : string.Empty,
                    LyDo = row["LyDo"] != DBNull.Value ? row["LyDo"].ToString()! : string.Empty,
                    LoaiDoiTuong = !string.IsNullOrEmpty(maSv) ? "CaNhan" : "TapThe",
                    MaSV = maSv,
                    MaCLB = maClb,
                    TargetDisplay = targetDisplay
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải thông tin quyết định {SoQD} để chỉnh sửa", soQuyetDinh);
                TempData["ErrorMessage"] = "Không thể tải thông tin quyết định để chỉnh sửa.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: RewardDiscipline/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Edit(RewardDisciplineFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.OriginalSoQuyetDinh))
            {
                return NotFound();
            }

            // Giữ nguyên LoaiQuyetDinh và đối tượng từ DB (chống sửa qua DevTools)
            try
            {
                const string origSql = @"
                    SELECT kt.LoaiQuyetDinh, kt.MaSV, sv.HoTenSV, sv.MaLop, kt.MaCLB, clb.TenCLB
                    FROM KHEN_THUONG_KY_LUAT kt
                    LEFT JOIN SINH_VIEN sv ON kt.MaSV = sv.MaSV
                    LEFT JOIN CLB_DOI_NHOM clb ON kt.MaCLB = clb.MaCLB
                    WHERE kt.SoQuyetDinh = @OriginalSoQuyetDinh";

                var origDt = await _dbHelper.ExecuteQueryAsync(origSql, new[] { new SqlParameter("@OriginalSoQuyetDinh", model.OriginalSoQuyetDinh.Trim()) });
                if (origDt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var origRow = origDt.Rows[0];
                string? maSv = origRow["MaSV"] != DBNull.Value ? origRow["MaSV"].ToString() : null;
                string? maClb = origRow["MaCLB"] != DBNull.Value ? origRow["MaCLB"].ToString() : null;
                model.LoaiQuyetDinh = origRow["LoaiQuyetDinh"]?.ToString() ?? "Khen thưởng";
                model.LoaiDoiTuong = !string.IsNullOrEmpty(maSv) ? "CaNhan" : "TapThe";
                model.MaSV = maSv;
                model.MaCLB = maClb;
                model.TargetDisplay = !string.IsNullOrEmpty(maSv)
                    ? $"Cá nhân: [{maSv}] {origRow["HoTenSV"]}" + (origRow["MaLop"] != DBNull.Value ? $" ({origRow["MaLop"]})" : "")
                    : $"Tập thể: [{maClb}] {origRow["TenCLB"]}";

                if (!string.IsNullOrWhiteSpace(model.SoQuyetDinh) &&
                    !string.Equals(model.SoQuyetDinh.Trim(), model.OriginalSoQuyetDinh.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    const string checkDupSql = "SELECT COUNT(1) FROM KHEN_THUONG_KY_LUAT WHERE SoQuyetDinh = @SoQuyetDinh";
                    int exists = await _dbHelper.ExecuteScalarAsync<int>(checkDupSql, new[] { new SqlParameter("@SoQuyetDinh", model.SoQuyetDinh.Trim()) });
                    if (exists > 0)
                    {
                        ModelState.AddModelError(nameof(model.SoQuyetDinh), $"Số quyết định '{model.SoQuyetDinh}' đã tồn tại trong hệ thống.");
                    }
                }

                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                const string updateSql = @"
                    UPDATE KHEN_THUONG_KY_LUAT
                    SET SoQuyetDinh = @SoQuyetDinh,
                        NgayCap = @NgayCap,
                        CapBanHanh = @CapBanHanh,
                        HinhThuc = @HinhThuc,
                        LyDo = @LyDo
                    WHERE SoQuyetDinh = @OriginalSoQuyetDinh";

                var updateParams = new[]
                {
                    new SqlParameter("@SoQuyetDinh", model.SoQuyetDinh.Trim()),
                    new SqlParameter("@NgayCap", model.NgayBanHanh.Date),
                    new SqlParameter("@CapBanHanh", (object?)model.CapBanHanh?.Trim() ?? DBNull.Value),
                    new SqlParameter("@HinhThuc", (object?)model.HinhThuc?.Trim() ?? DBNull.Value),
                    new SqlParameter("@LyDo", (object?)model.LyDo?.Trim() ?? DBNull.Value),
                    new SqlParameter("@OriginalSoQuyetDinh", model.OriginalSoQuyetDinh.Trim())
                };

                int affected = await _dbHelper.ExecuteNonQueryAsync(updateSql, updateParams);
                if (affected == 0)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy quyết định cần cập nhật.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = $"Cập nhật quyết định '{model.SoQuyetDinh.Trim()}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi cập nhật quyết định {SoQD}", model.OriginalSoQuyetDinh);
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi cập nhật quyết định {SoQD}", model.OriginalSoQuyetDinh);
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi cập nhật quyết định.");
                return View(model);
            }
        }

        // POST: RewardDiscipline/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(string soQuyetDinh)
        {
            if (string.IsNullOrWhiteSpace(soQuyetDinh))
            {
                TempData["ErrorMessage"] = "Thiếu số quyết định cần xóa.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                const string deleteSql = "DELETE FROM KHEN_THUONG_KY_LUAT WHERE SoQuyetDinh = @SoQuyetDinh";
                int affected = await _dbHelper.ExecuteNonQueryAsync(deleteSql, new[] { new SqlParameter("@SoQuyetDinh", soQuyetDinh.Trim()) });
                if (affected > 0)
                {
                    TempData["SuccessMessage"] = $"Đã xóa quyết định '{soQuyetDinh.Trim()}' thành công.";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy quyết định '{soQuyetDinh.Trim()}' để xóa.";
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi xóa quyết định {SoQD}", soQuyetDinh);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi xóa quyết định {SoQD}", soQuyetDinh);
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi xóa quyết định.";
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Nạp danh sách Sinh viên và Câu lạc bộ vào SelectList cho Form
        /// </summary>
        private async Task PopulateDropdownsAsync(RewardDisciplineFormViewModel model)
        {
            try
            {
                // 1. Tải danh sách Sinh viên
                string svSql = "SELECT MaSV, HoTenSV, MaLop FROM SINH_VIEN ORDER BY HoTenSV";
                var svDt = await _dbHelper.ExecuteQueryAsync(svSql);
                model.SinhVienList = svDt.Rows.Cast<DataRow>().Select(r => new SelectListItem
                {
                    Value = r["MaSV"].ToString(),
                    Text = $"{r["MaSV"]} - {r["HoTenSV"]}" + (r["MaLop"] != DBNull.Value ? $" ({r["MaLop"]})" : "")
                }).ToList();

                // 2. Tải danh sách CLB
                string clbSql = "SELECT MaCLB, TenCLB FROM CLB_DOI_NHOM ORDER BY TenCLB";
                var clbDt = await _dbHelper.ExecuteQueryAsync(clbSql);
                model.ClbList = clbDt.Rows.Cast<DataRow>().Select(r => new SelectListItem
                {
                    Value = r["MaCLB"].ToString(),
                    Text = $"{r["MaCLB"]} - {r["TenCLB"]}"
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi nạp dữ liệu danh sách Sinh viên và CLB cho Form");
            }
        }
    }
}
