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
    /// Controller phụ trách phân hệ Kế hoạch Hoạt động & Sự kiện (HOAT_DONG, TO_CHUC)
    /// </summary>
    public class ActivityController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<ActivityController> _logger;

        public ActivityController(IDbHelper dbHelper, ILogger<ActivityController> logger)
        {   
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: Activity
        public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay, string? trangThai, string? keyword, string? statusFilter)
        {
            string? effectiveStatus = !string.IsNullOrWhiteSpace(statusFilter) ? statusFilter.Trim() : trangThai?.Trim();
            var viewModel = new ActivityListViewModel
            {
                TuNgay = tuNgay,
                DenNgay = denNgay,
                TrangThai = effectiveStatus,
                Keyword = keyword?.Trim()
            };

            try
            {
                // B4: Gọi sp_CapNhatTrangThaiHoatDong khi mở Activity/Index
                await _dbHelper.ExecuteStoredProcedureNonQueryAsync("sp_CapNhatTrangThaiHoatDong");

                DataTable dt;
                bool isAdmin = User.IsInRole("ADMIN");
                bool isChuNhiem = User.IsInRole("CHU_NHIEM");
                string? scopedMaClb = GetScopedClubId();
                bool isPublicOrStudent = !isAdmin && !isChuNhiem;

                // Nếu có bộ lọc khoảng ngày (TuNgay & DenNgay), thực thi Function Table-Valued fn_DanhSachHoatDongTrongKhoang
                if (tuNgay.HasValue && denNgay.HasValue)
                {
                    string functionQuery = @"
                        SELECT 
                            fn.MaHD, fn.TenHD, fn.LoaiHD, fn.DiaDiem, fn.NgayBatDau, fn.NgayKetThuc, 
                            fn.TrangThai, fn.NganSachDuKien, fn.NganSachThucTe,
                            v.CanBoDuyet, v.NgayDuyet, v.ChenhLechNganSach, v.SoCLBToChuc, v.SoLuotCoMat,
                            v.CanQuyetToan,
                            lead_clb.TenCLB AS DonViChuTri
                        FROM dbo.fn_DanhSachHoatDongTrongKhoang(@TuNgay, @DenNgay) fn
                        LEFT JOIN v_TheoDoiHoatDongSuKien v ON fn.MaHD = v.MaHD
                        LEFT JOIN (
                            SELECT tc.MaHD, MIN(c.TenCLB) AS TenCLB
                            FROM TO_CHUC tc
                            JOIN CLB_DOI_NHOM c ON tc.MaCLB = c.MaCLB
                            GROUP BY tc.MaHD
                        ) lead_clb ON fn.MaHD = lead_clb.MaHD
                        WHERE (@ScopedMaCLB IS NULL OR EXISTS (
                            SELECT 1 FROM TO_CHUC tc_scope WHERE tc_scope.MaHD = fn.MaHD AND tc_scope.MaCLB = @ScopedMaCLB
                        ))
                          AND (@OnlyApproved = 0 OR (fn.TrangThai IN (N'Đang diễn ra', N'Sắp diễn ra') AND fn.NgayKetThuc >= CAST(GETDATE() AS DATE)))
                        ORDER BY fn.NgayBatDau DESC";

                    var parameters = new[]
                    {
                        new SqlParameter("@TuNgay", tuNgay.Value.Date),
                        new SqlParameter("@DenNgay", denNgay.Value.Date),
                        new SqlParameter("@ScopedMaCLB", (object?)scopedMaClb ?? DBNull.Value),
                        new SqlParameter("@OnlyApproved", isPublicOrStudent ? 1 : 0)
                    };

                    dt = await _dbHelper.ExecuteQueryAsync(functionQuery, parameters);
                }
                else
                {
                    // Mặc định truy vấn dữ liệu từ View v_TheoDoiHoatDongSuKien
                    string viewQuery = @"
                        SELECT 
                            v.MaHD, v.TenHD, v.LoaiHD, v.DiaDiem, v.NgayBatDau, v.NgayKetThuc, 
                            v.TrangThai, v.CanBoDuyet, v.NgayDuyet, v.NganSachDuKien, v.NganSachThucTe, 
                            v.ChenhLechNganSach, v.SoCLBToChuc, v.SoLuotCoMat,
                            v.CanQuyetToan,
                            lead_clb.TenCLB AS DonViChuTri
                        FROM v_TheoDoiHoatDongSuKien v
                        LEFT JOIN (
                            SELECT tc.MaHD, MIN(c.TenCLB) AS TenCLB
                            FROM TO_CHUC tc
                            JOIN CLB_DOI_NHOM c ON tc.MaCLB = c.MaCLB
                            GROUP BY tc.MaHD
                        ) lead_clb ON v.MaHD = lead_clb.MaHD
                        WHERE (@ScopedMaCLB IS NULL OR EXISTS (
                            SELECT 1 FROM TO_CHUC tc_scope WHERE tc_scope.MaHD = v.MaHD AND tc_scope.MaCLB = @ScopedMaCLB
                        ))
                          AND (@OnlyApproved = 0 OR (v.TrangThai IN (N'Đang diễn ra', N'Sắp diễn ra') AND v.NgayKetThuc >= CAST(GETDATE() AS DATE)))
                        ORDER BY v.NgayBatDau DESC";

                    var parameters = new[]
                    {
                        new SqlParameter("@ScopedMaCLB", (object?)scopedMaClb ?? DBNull.Value),
                        new SqlParameter("@OnlyApproved", isPublicOrStudent ? 1 : 0)
                    };

                    dt = await _dbHelper.ExecuteQueryAsync(viewQuery, parameters);
                }

                foreach (DataRow row in dt.Rows)
                {
                    var item = new ActivityItemViewModel
                    {
                        MaHD = row["MaHD"].ToString()!,
                        TenHD = row["TenHD"].ToString()!,
                        LoaiHD = row["LoaiHD"] != DBNull.Value ? row["LoaiHD"].ToString() : null,
                        DiaDiem = row["DiaDiem"] != DBNull.Value ? row["DiaDiem"].ToString() : null,
                        NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
                        NgayKetThuc = Convert.ToDateTime(row["NgayKetThuc"]),
                        TrangThai = row["TrangThai"].ToString()!,
                        CanQuyetToan = !isPublicOrStudent && row.Table.Columns.Contains("CanQuyetToan") && row["CanQuyetToan"] != DBNull.Value && Convert.ToBoolean(row["CanQuyetToan"]),
                        CanBoDuyet = row["CanBoDuyet"] != DBNull.Value ? row["CanBoDuyet"].ToString() : null,
                        NgayDuyet = row["NgayDuyet"] != DBNull.Value ? Convert.ToDateTime(row["NgayDuyet"]) : null,
                        NganSachDuKien = row["NganSachDuKien"] != DBNull.Value ? Convert.ToDecimal(row["NganSachDuKien"]) : null,
                        NganSachThucTe = row["NganSachThucTe"] != DBNull.Value ? Convert.ToDecimal(row["NganSachThucTe"]) : null,
                        ChenhLechNganSach = row["ChenhLechNganSach"] != DBNull.Value ? Convert.ToDecimal(row["ChenhLechNganSach"]) : null,
                        SoCLBToChuc = row["SoCLBToChuc"] != DBNull.Value ? Convert.ToInt32(row["SoCLBToChuc"]) : 0,
                        SoLuotCoMat = row["SoLuotCoMat"] != DBNull.Value ? Convert.ToInt32(row["SoLuotCoMat"]) : 0,
                        DonViChuTri = row["DonViChuTri"] != DBNull.Value ? row["DonViChuTri"].ToString() : "Chưa phân công"
                    };

                    // Áp dụng bộ lọc phụ (TrangThai, Keyword)
                    if (!string.IsNullOrEmpty(viewModel.TrangThai))
                    {
                        if (string.Equals(viewModel.TrangThai, "UPCOMING_PENDING", StringComparison.OrdinalIgnoreCase))
                        {
                            if (item.TrangThai != "Chờ duyệt" && item.TrangThai != "Sắp diễn ra" && item.TrangThai != "Đang diễn ra")
                                continue;
                        }
                        else if (item.TrangThai != viewModel.TrangThai)
                        {
                            continue;
                        }
                    }

                    if (!string.IsNullOrEmpty(viewModel.Keyword))
                    {
                        string kw = viewModel.Keyword.ToLower();
                        bool match = item.TenHD.ToLower().Contains(kw) ||
                                     item.MaHD.ToLower().Contains(kw) ||
                                     (item.DiaDiem != null && item.DiaDiem.ToLower().Contains(kw)) ||
                                     (item.DonViChuTri != null && item.DonViChuTri.ToLower().Contains(kw));
                        if (!match) continue;
                    }

                    viewModel.Activities.Add(item);
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải danh sách hoạt động sự kiện");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách hoạt động sự kiện");
                TempData["ErrorMessage"] = "Không thể tải danh sách hoạt động. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // GET: Activity/Create
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Create()
        {
            string? scopedMaClb = GetScopedClubId();
            var model = new ActivityFormViewModel
            {
                MaHD = await GenerateNextActivityIdAsync(),
                NgayBatDau = DateTime.Today.AddDays(7),
                NgayKetThuc = DateTime.Today.AddDays(7),
                TrangThai = "Chờ duyệt",
                MaCLBChuTri = scopedMaClb ?? string.Empty
            };

            await PopulateFormDropdowns(model);
            return View(model);
        }

        // POST: Activity/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Create(ActivityFormViewModel model)
        {
            // B3: Mọi vai trò đều ép TrangThai = "Chờ duyệt" và NganSachThucTe = null
            model.TrangThai = "Chờ duyệt";
            model.NganSachThucTe = null;

            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb))
            {
                model.MaCLBChuTri = scopedMaClb;
            }

            // B3: Ngày bắt đầu không được trước hôm nay
            if (model.NgayBatDau.Date < DateTime.Today)
            {
                ModelState.AddModelError("NgayBatDau", "Ngày bắt đầu hoạt động không được trước ngày hôm nay!");
            }

            // Kiểm tra thời gian logic
            if (User.IsInRole("CHU_NHIEM") || model.TrangThai != "Đã hoàn thành")
            {
                if (model.NgayBatDau.Date < DateTime.Today)
                {
                    ModelState.AddModelError(nameof(model.NgayBatDau), "Ngày bắt đầu sự kiện không được nhỏ hơn ngày hiện tại.");
                }
            }

            if (model.NgayKetThuc < model.NgayBatDau)
            {
                ModelState.AddModelError("NgayKetThuc", "Ngày kết thúc không được trước ngày bắt đầu sự kiện!");
            }
            else
            {
                string? conflictMsg = await FindConflictingActivityAsync(model.DiaDiem, model.NgayBatDau, model.NgayKetThuc);
                if (!string.IsNullOrEmpty(conflictMsg))
                {
                    ModelState.AddModelError(nameof(model.DiaDiem), conflictMsg);
                }

                int tongSoBuoi = (model.NgayKetThuc.Date - model.NgayBatDau.Date).Days + 1;
                if (model.CapChungNhan)
                {
                    if (model.SoBuoiToiThieu.HasValue)
                    {
                        if (model.SoBuoiToiThieu.Value < 1 || model.SoBuoiToiThieu.Value > tongSoBuoi)
                        {
                            ModelState.AddModelError(nameof(model.SoBuoiToiThieu), $"Số buổi tối thiểu phải từ 1 đến {tongSoBuoi} (tổng số ngày diễn ra sự kiện).");
                        }
                    }
                    else
                    {
                        model.SoBuoiToiThieu = tongSoBuoi;
                    }
                }
                else
                {
                    model.SoBuoiToiThieu = null;
                }
            }

            if (model.NgayKetThuc >= model.NgayBatDau)
            {
                int tongSoBuoi = (model.NgayKetThuc.Date - model.NgayBatDau.Date).Days + 1;
                if (model.CapChungNhan)
                {
                    if (model.SoBuoiToiThieu.HasValue)
                    {
                        if (model.SoBuoiToiThieu.Value < 1 || model.SoBuoiToiThieu.Value > tongSoBuoi)
                        {
                            ModelState.AddModelError(nameof(model.SoBuoiToiThieu), $"Số buổi tối thiểu phải từ 1 đến {tongSoBuoi} (tổng số ngày diễn ra sự kiện).");
                        }
                    }
                    else
                    {
                        model.SoBuoiToiThieu = tongSoBuoi;
                    }
                }
                else
                {
                    model.SoBuoiToiThieu = null;
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateFormDropdowns(model);
                return View(model);
            }

            try
            {
                // Thực thi thêm mới HOAT_DONG và TO_CHUC trong MỘT Transaction (B1)
                await _dbHelper.ExecuteTransactionAsync(async (conn, tran) =>
                {
                    // 1. Thêm mới bản ghi vào HOAT_DONG
                    string insertHdSql = @"
                        INSERT INTO HOAT_DONG (
                            MaHD, TenHD, LoaiHD, DiaDiem, 
                            NgayBatDau, NgayKetThuc, 
                            NganSachDuKien, NganSachThucTe, NguonKinhPhi, 
                            TrangThai, CapChungNhan, SoBuoiToiThieu
                        ) VALUES (
                            @MaHD, @TenHD, @LoaiHD, @DiaDiem, 
                            @NgayBatDau, @NgayKetThuc, 
                            @NganSachDuKien, @NganSachThucTe, @NguonKinhPhi, 
                            @TrangThai, @CapChungNhan, @SoBuoiToiThieu
                        )";

                    await using (var cmdHd = conn.CreateCommand())
                    {
                        cmdHd.Transaction = tran;
                        cmdHd.CommandText = insertHdSql;
                        cmdHd.Parameters.Add(new SqlParameter("@MaHD", model.MaHD.Trim()));
                        cmdHd.Parameters.Add(new SqlParameter("@TenHD", model.TenHD.Trim()));
                        cmdHd.Parameters.Add(new SqlParameter("@LoaiHD", (object?)model.LoaiHD ?? DBNull.Value));
                        cmdHd.Parameters.Add(new SqlParameter("@DiaDiem", (object?)model.DiaDiem?.Trim() ?? DBNull.Value));
                        cmdHd.Parameters.Add(new SqlParameter("@NgayBatDau", model.NgayBatDau.Date));
                        cmdHd.Parameters.Add(new SqlParameter("@NgayKetThuc", model.NgayKetThuc.Date));
                        cmdHd.Parameters.Add(new SqlParameter("@NganSachDuKien", (object?)model.NganSachDuKien ?? DBNull.Value));
                        cmdHd.Parameters.Add(new SqlParameter("@NganSachThucTe", DBNull.Value));
                        cmdHd.Parameters.Add(new SqlParameter("@NguonKinhPhi", (object?)model.NguonKinhPhi?.Trim() ?? DBNull.Value));
                        cmdHd.Parameters.Add(new SqlParameter("@TrangThai", "Chờ duyệt"));
                        cmdHd.Parameters.Add(new SqlParameter("@CapChungNhan", model.CapChungNhan));
                        cmdHd.Parameters.Add(new SqlParameter("@SoBuoiToiThieu", (object?)model.SoBuoiToiThieu ?? DBNull.Value));
                        await cmdHd.ExecuteNonQueryAsync();
                    }

                    // 2. Thêm đơn vị chủ trì vào TO_CHUC
                    if (!string.IsNullOrEmpty(model.MaCLBChuTri))
                    {
                        string insertLeadTcSql = @"
                            INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
                            VALUES (@MaCLB, @MaHD, N'Trưởng ban tổ chức')";

                        await using var cmdLead = conn.CreateCommand();
                        cmdLead.Transaction = tran;
                        cmdLead.CommandText = insertLeadTcSql;
                        cmdLead.Parameters.Add(new SqlParameter("@MaCLB", model.MaCLBChuTri));
                        cmdLead.Parameters.Add(new SqlParameter("@MaHD", model.MaHD.Trim()));
                        await cmdLead.ExecuteNonQueryAsync();
                    }

                    // 3. Thêm đơn vị phối hợp (nếu có và khác chủ trì)
                    if (!string.IsNullOrEmpty(model.MaCLBPhoiHop) && model.MaCLBPhoiHop != model.MaCLBChuTri)
                    {
                        string insertSubTcSql = @"
                            INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc)
                            VALUES (@MaCLB, @MaHD, N'Đồng tổ chức')";

                        await using var cmdSub = conn.CreateCommand();
                        cmdSub.Transaction = tran;
                        cmdSub.CommandText = insertSubTcSql;
                        cmdSub.Parameters.Add(new SqlParameter("@MaCLB", model.MaCLBPhoiHop));
                        cmdSub.Parameters.Add(new SqlParameter("@MaHD", model.MaHD.Trim()));
                        await cmdSub.ExecuteNonQueryAsync();
                    }
                });

                TempData["SuccessMessage"] = $"Lập kế hoạch hoạt động [{model.TenHD}] thành công (trạng thái: Chờ duyệt)!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tạo hoạt động");
                TempData["ErrorMessage"] = ex.Message;
                await PopulateFormDropdowns(model);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi tạo hoạt động");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi tạo hoạt động. Vui lòng liên hệ quản trị viên.";
                await PopulateFormDropdowns(model);
                return View(model);
            }
        }

        // GET: Activity/Edit/{id}
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Mã hoạt động không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb) && !await IsActivityOwnedByClubAsync(id.Trim(), scopedMaClb))
            {
                return Forbid();
            }

            try
            {
                string query = @"
                    SELECT 
                        hd.MaHD, hd.TenHD, hd.LoaiHD, hd.DiaDiem, 
                        hd.NgayBatDau, hd.NgayKetThuc, 
                        hd.NganSachDuKien, hd.NganSachThucTe, hd.NguonKinhPhi, 
                        hd.TrangThai, hd.MaCBDuyet, hd.NgayDuyet,
                        hd.CapChungNhan, hd.SoBuoiToiThieu,
                        cb.HoTen AS TenCBDuyet
                    FROM HOAT_DONG hd
                    LEFT JOIN CAN_BO cb ON hd.MaCBDuyet = cb.MaCB
                    WHERE hd.MaHD = @MaHD";

                var param = new[] { new SqlParameter("@MaHD", id.Trim()) };
                var dt = await _dbHelper.ExecuteQueryAsync(query, param);

                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy hoạt động có mã [{id}].";
                    return RedirectToAction(nameof(Index));
                }

                var row = dt.Rows[0];
                var model = new ActivityFormViewModel
                {
                    MaHD = row["MaHD"].ToString()!,
                    TenHD = row["TenHD"].ToString()!,
                    LoaiHD = row["LoaiHD"] != DBNull.Value ? row["LoaiHD"].ToString()! : "Khác",
                    DiaDiem = row["DiaDiem"] != DBNull.Value ? row["DiaDiem"].ToString() : null,
                    NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
                    NgayKetThuc = Convert.ToDateTime(row["NgayKetThuc"]),
                    NganSachDuKien = row["NganSachDuKien"] != DBNull.Value ? Convert.ToDecimal(row["NganSachDuKien"]) : null,
                    NganSachThucTe = row["NganSachThucTe"] != DBNull.Value ? Convert.ToDecimal(row["NganSachThucTe"]) : null,
                    NguonKinhPhi = row["NguonKinhPhi"] != DBNull.Value ? row["NguonKinhPhi"].ToString() : null,
                    TrangThai = row["TrangThai"].ToString()!,
                    MaCBDuyet = row["MaCBDuyet"] != DBNull.Value ? row["MaCBDuyet"].ToString() : null,
                    TenCBDuyet = row["TenCBDuyet"] != DBNull.Value ? row["TenCBDuyet"].ToString() : null,
                    NgayDuyet = row["NgayDuyet"] != DBNull.Value ? Convert.ToDateTime(row["NgayDuyet"]) : null,
                    CapChungNhan = row["CapChungNhan"] == DBNull.Value || Convert.ToBoolean(row["CapChungNhan"]),
                    SoBuoiToiThieu = row["SoBuoiToiThieu"] != DBNull.Value ? Convert.ToInt32(row["SoBuoiToiThieu"]) : null
                };

                // Lấy đơn vị chủ trì và phối hợp từ TO_CHUC
                string tcQuery = "SELECT MaCLB, VaiTroToChuc FROM TO_CHUC WHERE MaHD = @MaHD";
                var tcDt = await _dbHelper.ExecuteQueryAsync(tcQuery, new[] { new SqlParameter("@MaHD", id.Trim()) });

                foreach (DataRow tcRow in tcDt.Rows)
                {
                    string vaiTro = tcRow["VaiTroToChuc"]?.ToString() ?? "";
                    string clb = tcRow["MaCLB"].ToString()!;
                    if (vaiTro.Contains("Trưởng ban") || vaiTro.Contains("Chủ trì") || string.IsNullOrEmpty(model.MaCLBChuTri))
                    {
                        model.MaCLBChuTri = clb;
                    }
                    else if (string.IsNullOrEmpty(model.MaCLBPhoiHop))
                    {
                        model.MaCLBPhoiHop = clb;
                    }
                }

                await PopulateFormDropdowns(model);
                return View(model);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi lấy thông tin hoạt động để chỉnh sửa");
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thông tin hoạt động để chỉnh sửa");
                TempData["ErrorMessage"] = "Không thể tải thông tin hoạt động. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Activity/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Edit(ActivityFormViewModel model)
        {
            string? scopedMaClb = GetScopedClubId();
            if (!string.IsNullOrEmpty(scopedMaClb))
            {
                if (!await IsActivityOwnedByClubAsync(model.MaHD.Trim(), scopedMaClb))
                {
                    return Forbid();
                }
                // B3: Với CHU_NHIEM luôn ép MaCLBChuTri = CLB của mình (không nhận từ form)
                model.MaCLBChuTri = scopedMaClb;
            }

            // Lấy dữ liệu hiện có trong CSDL để thẩm định và khóa các trường đã duyệt
            string getExistingSql = "SELECT TrangThai, NgayBatDau, NgayKetThuc, DiaDiem, NganSachDuKien FROM HOAT_DONG WHERE MaHD = @MaHD";
            var dtExisting = await _dbHelper.ExecuteQueryAsync(getExistingSql, new[] { new SqlParameter("@MaHD", model.MaHD.Trim()) });
            if (dtExisting.Rows.Count == 0)
            {
                TempData["ErrorMessage"] = $"Không tìm thấy hoạt động có mã [{model.MaHD}].";
                return RedirectToAction(nameof(Index));
            }

            var rowEx = dtExisting.Rows[0];
            string existingTrangThai = rowEx["TrangThai"].ToString()!;
            DateTime existingNgayBatDau = Convert.ToDateTime(rowEx["NgayBatDau"]);
            DateTime existingNgayKetThuc = Convert.ToDateTime(rowEx["NgayKetThuc"]);
            string existingDiaDiem = rowEx["DiaDiem"] != DBNull.Value ? rowEx["DiaDiem"].ToString()! : "";
            decimal? existingNganSachDuKien = rowEx["NganSachDuKien"] != DBNull.Value ? Convert.ToDecimal(rowEx["NganSachDuKien"]) : null;

            // Mọi vai trò đều giữ nguyên TrangThai hiện tại, trừ:
            // - ADMIN chuyển từ "Chờ duyệt" hoặc "Sắp diễn ra" sang "Đã hủy"
            // - Sửa sự kiện "Từ chối" thì đưa về "Chờ duyệt" và xóa MaCBDuyet/NgayDuyet
            bool isAdmin = User.IsInRole("ADMIN");
            bool resetApproval = false;
            string targetTrangThai = existingTrangThai;

            if (existingTrangThai == "Từ chối")
            {
                targetTrangThai = "Chờ duyệt";
                resetApproval = true;
            }
            else if (isAdmin && (existingTrangThai == "Chờ duyệt" || existingTrangThai == "Sắp diễn ra") && model.TrangThai == "Đã hủy")
            {
                targetTrangThai = "Đã hủy";
            }

            // Chỉ khóa các trường khi sự kiện đã duyệt (Sắp diễn ra, Đang diễn ra, Đã hoàn thành, Đã duyệt, Đã hủy)
            // Cho phép sửa ngày/địa điểm/ngân sách dự kiến khi trạng thái là "Chờ duyệt" hoặc "Từ chối"
            bool isApprovedLocked = existingTrangThai != "Chờ duyệt" && existingTrangThai != "Từ chối";
            if (isApprovedLocked)
            {
                model.NgayBatDau = existingNgayBatDau;
                model.NgayKetThuc = existingNgayKetThuc;
                model.DiaDiem = existingDiaDiem;
                model.NganSachDuKien = existingNganSachDuKien;
            }
            else
            {
                // 1. Kiểm tra ràng buộc thời gian khi chưa duyệt hoặc bị từ chối
                if ((existingTrangThai == "Chờ duyệt" || existingTrangThai == "Sắp diễn ra") && model.NgayBatDau.Date < DateTime.Today)
                {
                    ModelState.AddModelError(nameof(model.NgayBatDau), "Ngày bắt đầu sự kiện không được nhỏ hơn ngày hiện tại.");
                }

                if (model.NgayKetThuc < model.NgayBatDau)
                {
                    ModelState.AddModelError("NgayKetThuc", "Ngày kết thúc không được trước ngày bắt đầu sự kiện!");
                }
            }

            if (targetTrangThai != "Đã hủy" && model.NgayKetThuc >= model.NgayBatDau)
            {
                string? conflictMsg = await FindConflictingActivityAsync(model.DiaDiem, model.NgayBatDau, model.NgayKetThuc, model.MaHD);
                if (!string.IsNullOrEmpty(conflictMsg))
                {
                    ModelState.AddModelError(nameof(model.DiaDiem), conflictMsg);
                }
            }

            // B3: Chỉ cho nhập NganSachThucTe khi NgayKetThuc <= hôm nay
            if (model.NganSachThucTe.HasValue && model.NgayKetThuc.Date > DateTime.Today)
            {
                ModelState.AddModelError("NganSachThucTe", "Chỉ được nhập ngân sách thực tế (quyết toán) khi hoạt động đã kết thúc (Ngày kết thúc <= ngày hiện tại)!");
            }

            // B3: Bẫy nghiệp vụ kinh phí: Thực tế không được vượt quá 150% dự kiến
            if (model.NganSachThucTe.HasValue && model.NganSachDuKien.HasValue && model.NganSachDuKien.Value > 0)
            {
                if (model.NganSachThucTe.Value > model.NganSachDuKien.Value * 1.5m)
                {
                    ModelState.AddModelError("NganSachThucTe", "Cảnh báo vi phạm ngân sách: Kinh phí thực tế quyết toán không được vượt quá 150% kinh phí dự kiến ban đầu!");
                }
            }

            if (model.NgayKetThuc >= model.NgayBatDau)
            {
                int tongSoBuoi = (model.NgayKetThuc.Date - model.NgayBatDau.Date).Days + 1;
                if (model.CapChungNhan)
                {
                    if (model.SoBuoiToiThieu.HasValue)
                    {
                        if (model.SoBuoiToiThieu.Value < 1 || model.SoBuoiToiThieu.Value > tongSoBuoi)
                        {
                            ModelState.AddModelError(nameof(model.SoBuoiToiThieu), $"Số buổi tối thiểu phải từ 1 đến {tongSoBuoi} (tổng số ngày diễn ra sự kiện).");
                        }
                    }
                    else
                    {
                        model.SoBuoiToiThieu = tongSoBuoi;
                    }
                }
                else
                {
                    model.SoBuoiToiThieu = null;
                }
            }

            if (!ModelState.IsValid)
            {
                model.TrangThai = existingTrangThai;
                await PopulateFormDropdowns(model);
                return View(model);
            }

            model.TrangThai = targetTrangThai;

            try
            {
                // B3: Phần DELETE + INSERT TO_CHUC phải nằm cùng transaction với UPDATE HOAT_DONG (B1)
                await _dbHelper.ExecuteTransactionAsync(async (conn, tran) =>
                {
                    // 1. Cập nhật HOAT_DONG
                    string updateSql = @"
                        UPDATE HOAT_DONG
                        SET TenHD = @TenHD,
                            LoaiHD = @LoaiHD,
                            DiaDiem = @DiaDiem,
                            NgayBatDau = @NgayBatDau,
                            NgayKetThuc = @NgayKetThuc,
                            NganSachDuKien = @NganSachDuKien,
                            NganSachThucTe = @NganSachThucTe,
                            NguonKinhPhi = @NguonKinhPhi,
                            TrangThai = @TrangThai,
                            CapChungNhan = @CapChungNhan,
                            SoBuoiToiThieu = @SoBuoiToiThieu,
                            MaCBDuyet = CASE WHEN @ResetApproval = 1 THEN NULL ELSE MaCBDuyet END,
                            NgayDuyet = CASE WHEN @ResetApproval = 1 THEN NULL ELSE NgayDuyet END
                        WHERE MaHD = @MaHD";

                    await using (var cmdUpdate = conn.CreateCommand())
                    {
                        cmdUpdate.Transaction = tran;
                        cmdUpdate.CommandText = updateSql;
                        cmdUpdate.Parameters.Add(new SqlParameter("@MaHD", model.MaHD.Trim()));
                        cmdUpdate.Parameters.Add(new SqlParameter("@TenHD", model.TenHD.Trim()));
                        cmdUpdate.Parameters.Add(new SqlParameter("@LoaiHD", (object?)model.LoaiHD ?? DBNull.Value));
                        cmdUpdate.Parameters.Add(new SqlParameter("@DiaDiem", (object?)model.DiaDiem?.Trim() ?? DBNull.Value));
                        cmdUpdate.Parameters.Add(new SqlParameter("@NgayBatDau", model.NgayBatDau.Date));
                        cmdUpdate.Parameters.Add(new SqlParameter("@NgayKetThuc", model.NgayKetThuc.Date));
                        cmdUpdate.Parameters.Add(new SqlParameter("@NganSachDuKien", (object?)model.NganSachDuKien ?? DBNull.Value));
                        cmdUpdate.Parameters.Add(new SqlParameter("@NganSachThucTe", (object?)model.NganSachThucTe ?? DBNull.Value));
                        cmdUpdate.Parameters.Add(new SqlParameter("@NguonKinhPhi", (object?)model.NguonKinhPhi?.Trim() ?? DBNull.Value));
                        cmdUpdate.Parameters.Add(new SqlParameter("@TrangThai", model.TrangThai ?? "Chờ duyệt"));
                        cmdUpdate.Parameters.Add(new SqlParameter("@CapChungNhan", model.CapChungNhan));
                        cmdUpdate.Parameters.Add(new SqlParameter("@SoBuoiToiThieu", (object?)model.SoBuoiToiThieu ?? DBNull.Value));
                        cmdUpdate.Parameters.Add(new SqlParameter("@ResetApproval", resetApproval ? 1 : 0));
                        await cmdUpdate.ExecuteNonQueryAsync();
                    }

                    // 2. Đồng bộ lại bảng TO_CHUC: DELETE
                    await using (var cmdDel = conn.CreateCommand())
                    {
                        cmdDel.Transaction = tran;
                        cmdDel.CommandText = "DELETE FROM TO_CHUC WHERE MaHD = @MaHD";
                        cmdDel.Parameters.Add(new SqlParameter("@MaHD", model.MaHD.Trim()));
                        await cmdDel.ExecuteNonQueryAsync();
                    }

                    // 3. INSERT đơn vị chủ trì
                    if (!string.IsNullOrEmpty(model.MaCLBChuTri))
                    {
                        await using var cmdLead = conn.CreateCommand();
                        cmdLead.Transaction = tran;
                        cmdLead.CommandText = "INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc) VALUES (@MaCLB, @MaHD, N'Trưởng ban tổ chức')";
                        cmdLead.Parameters.Add(new SqlParameter("@MaCLB", model.MaCLBChuTri));
                        cmdLead.Parameters.Add(new SqlParameter("@MaHD", model.MaHD.Trim()));
                        await cmdLead.ExecuteNonQueryAsync();
                    }

                    // 4. INSERT đơn vị phối hợp
                    if (!string.IsNullOrEmpty(model.MaCLBPhoiHop) && model.MaCLBPhoiHop != model.MaCLBChuTri)
                    {
                        await using var cmdSub = conn.CreateCommand();
                        cmdSub.Transaction = tran;
                        cmdSub.CommandText = "INSERT INTO TO_CHUC (MaCLB, MaHD, VaiTroToChuc) VALUES (@MaCLB, @MaHD, N'Đồng tổ chức')";
                        cmdSub.Parameters.Add(new SqlParameter("@MaCLB", model.MaCLBPhoiHop));
                        cmdSub.Parameters.Add(new SqlParameter("@MaHD", model.MaHD.Trim()));
                        await cmdSub.ExecuteNonQueryAsync();
                    }
                });

                TempData["SuccessMessage"] = $"Cập nhật kế hoạch và quyết toán hoạt động [{model.TenHD}] thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi cập nhật hoạt động");
                TempData["ErrorMessage"] = ex.Message;
                await PopulateFormDropdowns(model);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi cập nhật hoạt động");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi cập nhật hoạt động. Vui lòng liên hệ quản trị viên.";
                await PopulateFormDropdowns(model);
                return View(model);
            }
        }

        // GET: Activity/Approve
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Approve(string? maHoatDong, string? id)
        {
            string targetId = (!string.IsNullOrWhiteSpace(maHoatDong) ? maHoatDong : id)?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(targetId))
            {
                TempData["ErrorMessage"] = "Mã hoạt động không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            // B3: Lấy MaCB từ claim "MaCB" của người đăng nhập
            string? maCB = User.FindFirst("MaCB")?.Value?.Trim();
            if (string.IsNullOrEmpty(maCB))
            {
                TempData["ErrorMessage"] = "Tài khoản Quản trị viên chưa được cấu hình mã cán bộ (MaCB). Vui lòng kiểm tra lại tài khoản.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                string query = @"
                    SELECT 
                        hd.MaHD, hd.TenHD, hd.LoaiHD, hd.DiaDiem, 
                        hd.NgayBatDau, hd.NgayKetThuc, 
                        hd.NganSachDuKien, hd.TrangThai,
                        lead_clb.TenCLB AS DonViChuTri
                    FROM HOAT_DONG hd
                    LEFT JOIN (
                        SELECT tc.MaHD, MIN(c.TenCLB) AS TenCLB
                        FROM TO_CHUC tc
                        JOIN CLB_DOI_NHOM c ON tc.MaCLB = c.MaCLB
                        GROUP BY tc.MaHD
                    ) lead_clb ON hd.MaHD = lead_clb.MaHD
                    WHERE hd.MaHD = @MaHD";

                var param = new[] { new SqlParameter("@MaHD", targetId) };
                var dt = await _dbHelper.ExecuteQueryAsync(query, param);

                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy hoạt động có mã [{targetId}].";
                    return RedirectToAction(nameof(Index));
                }

                var row = dt.Rows[0];
                string trangThai = row["TrangThai"].ToString()!;
                DateTime nbd = Convert.ToDateTime(row["NgayBatDau"]);
                DateTime nkt = Convert.ToDateTime(row["NgayKetThuc"]);

                // B3: GET chuyển hướng kèm thông báo nếu hoạt động không ở trạng thái "Chờ duyệt"
                if (trangThai != "Chờ duyệt")
                {
                    TempData["ErrorMessage"] = $"Không thể thẩm định: Hoạt động [{targetId}] đang ở trạng thái '{trangThai}', chỉ thẩm định được kế hoạch 'Chờ duyệt'!";
                    return RedirectToAction(nameof(Index));
                }

                // BỔ SUNG: Nếu NgayKetThuc của hoạt động đã trước hôm nay thì không cho duyệt
                if (nkt.Date < DateTime.Today)
                {
                    TempData["ErrorMessage"] = "Hoạt động đã qua thời gian tổ chức, hãy chỉnh sửa ngày hoặc hủy kế hoạch.";
                    return RedirectToAction(nameof(Index));
                }

                string thoiGian = nbd.ToString("dd/MM/yyyy") + (nbd != nkt ? $" - {nkt:dd/MM/yyyy}" : "");

                var viewModel = new ApproveActivityViewModel
                {
                    MaHoatDong = row["MaHD"].ToString()!,
                    TenHoatDong = row["TenHD"].ToString()!,
                    LoaiHD = row["LoaiHD"] != DBNull.Value ? row["LoaiHD"].ToString() : "Chưa phân loại",
                    DiaDiem = row["DiaDiem"] != DBNull.Value ? row["DiaDiem"].ToString() : "Chưa xác định",
                    ThoiGianToChuc = thoiGian,
                    DonViChuTri = row["DonViChuTri"] != DBNull.Value ? row["DonViChuTri"].ToString() : "Chưa phân công",
                    NganSachDuKien = row["NganSachDuKien"] != DBNull.Value ? Convert.ToDecimal(row["NganSachDuKien"]) : null,
                    TrangThaiHienTai = trangThai,
                    TrangThaiDuyet = "Đã duyệt",
                    MaCanBo = maCB,
                    TenCanBoHienTai = User.Identity?.Name ?? maCB
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thông tin phê duyệt hoạt động");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi tải dữ liệu phê duyệt. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Activity/Approve
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Approve(ApproveActivityViewModel model)
        {
            // B3: Lấy MaCB từ claim "MaCB" của người đăng nhập (bỏ dropdown chọn cán bộ)
            string? maCB = User.FindFirst("MaCB")?.Value?.Trim();
            if (string.IsNullOrEmpty(maCB))
            {
                TempData["ErrorMessage"] = "Tài khoản Quản trị viên chưa được cấu hình mã cán bộ (MaCB). Vui lòng kiểm tra lại tài khoản.";
                return RedirectToAction(nameof(Index));
            }
            model.MaCanBo = maCB;

            if (model.TrangThaiDuyet != "Đã duyệt" && model.TrangThaiDuyet != "Từ chối")
            {
                ModelState.AddModelError("TrangThaiDuyet", "Quyết định phê duyệt chỉ có thể là 'Đã duyệt' hoặc 'Từ chối'!");
            }

            // Kiểm tra trạng thái hiện tại, địa điểm và thời gian từ CSDL trước khi duyệt
            string checkSql = "SELECT TrangThai, DiaDiem, NgayBatDau, NgayKetThuc FROM HOAT_DONG WHERE MaHD = @MaHD";
            var dtCheck = await _dbHelper.ExecuteQueryAsync(checkSql, new[] { new SqlParameter("@MaHD", model.MaHoatDong.Trim()) });
            if (dtCheck.Rows.Count == 0)
            {
                TempData["ErrorMessage"] = $"Không tìm thấy hoạt động có mã [{model.MaHoatDong}].";
                return RedirectToAction(nameof(Index));
            }

            string currentStatus = dtCheck.Rows[0]["TrangThai"].ToString()!;
            string? currentDiaDiem = dtCheck.Rows[0]["DiaDiem"] != DBNull.Value ? dtCheck.Rows[0]["DiaDiem"].ToString() : null;
            DateTime currentNbd = Convert.ToDateTime(dtCheck.Rows[0]["NgayBatDau"]);
            DateTime currentNkt = Convert.ToDateTime(dtCheck.Rows[0]["NgayKetThuc"]);

            if (currentStatus != "Chờ duyệt")
            {
                TempData["ErrorMessage"] = $"Lỗi: Hoạt động đang ở trạng thái '{currentStatus}', chỉ duyệt được kế hoạch đang 'Chờ duyệt'!";
                return RedirectToAction(nameof(Index));
            }

            // BỔ SUNG: Nếu NgayKetThuc của hoạt động đã trước hôm nay thì không cho duyệt
            if (currentNkt.Date < DateTime.Today)
            {
                TempData["ErrorMessage"] = "Hoạt động đã qua thời gian tổ chức, hãy chỉnh sửa ngày hoặc hủy kế hoạch.";
                return RedirectToAction(nameof(Index));
            }

            if (model.TrangThaiDuyet == "Đã duyệt")
            {
                string? conflictMsg = await FindConflictingActivityAsync(currentDiaDiem, currentNbd, currentNkt, model.MaHoatDong.Trim());
                if (!string.IsNullOrEmpty(conflictMsg))
                {
                    TempData["ErrorMessage"] = conflictMsg;
                    return RedirectToAction(nameof(Index));
                }
            }

            try
            {
                // Gọi Stored Procedure sp_DuyetHoatDong
                var parameters = new[]
                {
                    new SqlParameter("@MaHD", model.MaHoatDong.Trim()),
                    new SqlParameter("@MaCB", model.MaCanBo.Trim()),
                    new SqlParameter("@TrangThaiDuyet", model.TrangThaiDuyet.Trim())
                };

                await _dbHelper.ExecuteStoredProcedureNonQueryAsync("sp_DuyetHoatDong", parameters);

                TempData["SuccessMessage"] = $"Đã cập nhật quyết định [{model.TrangThaiDuyet}] cho kế hoạch hoạt động [{model.TenHoatDong}] thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi gọi sp_DuyetHoatDong");
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi phê duyệt hoạt động");
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi phê duyệt hoạt động. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Activity/Details/HD001
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            try
            {
                string? scopedMaClb = GetScopedClubId();
                if (!string.IsNullOrEmpty(scopedMaClb) && !await IsActivityOwnedByClubAsync(id.Trim(), scopedMaClb))
                {
                    return Forbid();
                }

                const string activitySql = @"
                    SELECT hd.MaHD, hd.TenHD, hd.LoaiHD, hd.DiaDiem, hd.NgayBatDau, hd.NgayKetThuc,
                           hd.NganSachDuKien, hd.NganSachThucTe, hd.NguonKinhPhi, hd.NgayDuyet, hd.TrangThai,
                           cb.HoTen AS CanBoDuyet
                    FROM HOAT_DONG hd
                    LEFT JOIN CAN_BO cb ON hd.MaCBDuyet = cb.MaCB
                    WHERE hd.MaHD = @MaHD";

                var dt = await _dbHelper.ExecuteQueryAsync(activitySql, new[] { new SqlParameter("@MaHD", id.Trim()) });
                if (dt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var row = dt.Rows[0];
                string trangThai = row["TrangThai"]?.ToString() ?? string.Empty;
                bool isAdminOrChuNhiem = User.IsInRole("ADMIN") || User.IsInRole("CHU_NHIEM");
                if (!isAdminOrChuNhiem && trangThai != "Đang diễn ra" && trangThai != "Sắp diễn ra")
                {
                    return NotFound();
                }

                decimal? duKien = row["NganSachDuKien"] != DBNull.Value ? Convert.ToDecimal(row["NganSachDuKien"]) : null;
                decimal? thucTe = row["NganSachThucTe"] != DBNull.Value ? Convert.ToDecimal(row["NganSachThucTe"]) : null;

                var viewModel = new ActivityDetailsViewModel
                {
                    MaHD = row["MaHD"].ToString()!,
                    TenHD = row["TenHD"].ToString()!,
                    LoaiHD = row["LoaiHD"] != DBNull.Value ? row["LoaiHD"].ToString() : null,
                    DiaDiem = row["DiaDiem"] != DBNull.Value ? row["DiaDiem"].ToString() : null,
                    NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
                    NgayKetThuc = Convert.ToDateTime(row["NgayKetThuc"]),
                    TrangThai = trangThai,
                    CanBoDuyet = row["CanBoDuyet"] != DBNull.Value ? row["CanBoDuyet"].ToString() : null,
                    NgayDuyet = row["NgayDuyet"] != DBNull.Value ? Convert.ToDateTime(row["NgayDuyet"]) : null,
                    NguonKinhPhi = isAdminOrChuNhiem && row["NguonKinhPhi"] != DBNull.Value ? row["NguonKinhPhi"].ToString() : null,
                    NganSachDuKien = isAdminOrChuNhiem ? duKien : null,
                    NganSachThucTe = isAdminOrChuNhiem ? thucTe : null,
                    ChenhLechNganSach = isAdminOrChuNhiem && duKien.HasValue && thucTe.HasValue ? duKien.Value - thucTe.Value : null
                };

                const string orgSql = @"
                    SELECT tc.MaCLB, clb.TenCLB, clb.PhanLoai, tc.VaiTroToChuc
                    FROM TO_CHUC tc
                    JOIN CLB_DOI_NHOM clb ON tc.MaCLB = clb.MaCLB
                    WHERE tc.MaHD = @MaHD
                    ORDER BY CASE WHEN tc.VaiTroToChuc = N'Chủ trì' THEN 0 ELSE 1 END, clb.TenCLB";
                var orgDt = await _dbHelper.ExecuteQueryAsync(orgSql, new[] { new SqlParameter("@MaHD", id.Trim()) });
                foreach (DataRow orgRow in orgDt.Rows)
                {
                    viewModel.OrganizingClubs.Add(new ActivityDetailsOrganizerViewModel
                    {
                        MaCLB = orgRow["MaCLB"].ToString()!,
                        TenCLB = orgRow["TenCLB"].ToString()!,
                        PhanLoai = orgRow["PhanLoai"] != DBNull.Value ? orgRow["PhanLoai"].ToString() : null,
                        VaiTroToChuc = orgRow["VaiTroToChuc"] != DBNull.Value ? orgRow["VaiTroToChuc"].ToString() : null
                    });
                }

                if (isAdminOrChuNhiem)
                {
                    const string attSql = @"
                        SELECT dd.MaSV, sv.HoTenSV, sv.MaLop, dd.NgayDiemDanh, dd.VaiTroSuKien, dd.TrangThaiDiemDanh
                        FROM DIEM_DANH dd
                        JOIN SINH_VIEN sv ON dd.MaSV = sv.MaSV
                        WHERE dd.MaHD = @MaHD
                        ORDER BY sv.HoTenSV";
                    var attDt = await _dbHelper.ExecuteQueryAsync(attSql, new[] { new SqlParameter("@MaHD", id.Trim()) });
                    foreach (DataRow attRow in attDt.Rows)
                    {
                        viewModel.AttendanceList.Add(new ActivityDetailsAttendanceViewModel
                        {
                            MaSV = attRow["MaSV"].ToString()!,
                            HoTenSV = attRow["HoTenSV"].ToString()!,
                            MaLop = attRow["MaLop"] != DBNull.Value ? attRow["MaLop"].ToString() : null,
                            NgayDiemDanh = attRow["NgayDiemDanh"] != DBNull.Value ? Convert.ToDateTime(attRow["NgayDiemDanh"]) : null,
                            VaiTroSuKien = attRow["VaiTroSuKien"] != DBNull.Value ? attRow["VaiTroSuKien"].ToString() : null,
                            TrangThaiDiemDanh = attRow["TrangThaiDiemDanh"] != DBNull.Value ? attRow["TrangThaiDiemDanh"].ToString() : null
                        });
                    }
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải chi tiết hoạt động {MaHD}", id);
                TempData["ErrorMessage"] = "Không thể tải chi tiết hoạt động.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Activity/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
            {
                TempData["ErrorMessage"] = "Thiếu mã hoạt động cần xóa.";
                return RedirectToAction(nameof(Index));
            }

            string trimmedMaHd = maHD.Trim();
            try
            {
                const string checkSql = @"
                    SELECT hd.TrangThai,
                           (SELECT COUNT(1) FROM DIEM_DANH dd WHERE dd.MaHD = hd.MaHD) AS SoDiemDanh
                    FROM HOAT_DONG hd
                    WHERE hd.MaHD = @MaHD";
                var dt = await _dbHelper.ExecuteQueryAsync(checkSql, new[] { new SqlParameter("@MaHD", trimmedMaHd) });
                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy hoạt động '{trimmedMaHd}'.";
                    return RedirectToAction(nameof(Index));
                }

                string trangThai = dt.Rows[0]["TrangThai"]?.ToString() ?? string.Empty;
                int soDiemDanh = Convert.ToInt32(dt.Rows[0]["SoDiemDanh"]);
                if (trangThai != "Chờ duyệt" && trangThai != "Đã hủy")
                {
                    TempData["ErrorMessage"] = $"Chỉ được xóa hoạt động ở trạng thái 'Chờ duyệt' hoặc 'Đã hủy' (trạng thái hiện tại: '{trangThai}').";
                    return RedirectToAction(nameof(Index));
                }

                if (soDiemDanh > 0)
                {
                    TempData["ErrorMessage"] = $"Không thể xóa hoạt động '{trimmedMaHd}' vì đã có {soDiemDanh} lượt điểm danh.";
                    return RedirectToAction(nameof(Index));
                }

                await _dbHelper.ExecuteTransactionAsync(async (conn, trans) =>
                {
                    using (var delOrgCmd = new SqlCommand("DELETE FROM TO_CHUC WHERE MaHD = @MaHD", conn, trans))
                    {
                        delOrgCmd.Parameters.AddWithValue("@MaHD", trimmedMaHd);
                        await delOrgCmd.ExecuteNonQueryAsync();
                    }

                    using (var delActCmd = new SqlCommand("DELETE FROM HOAT_DONG WHERE MaHD = @MaHD", conn, trans))
                    {
                        delActCmd.Parameters.AddWithValue("@MaHD", trimmedMaHd);
                        await delActCmd.ExecuteNonQueryAsync();
                    }
                });

                TempData["SuccessMessage"] = $"Đã xóa hoạt động '{trimmedMaHd}' thành công.";
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi xóa hoạt động {MaHD}", trimmedMaHd);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống khi xóa hoạt động {MaHD}", trimmedMaHd);
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi xóa hoạt động.";
            }

            return RedirectToAction(nameof(Index));
        }

        #region Helper Methods
        private async Task<string?> FindConflictingActivityAsync(string? diaDiem, DateTime ngayBatDau, DateTime ngayKetThuc, string? excludeMaHD = null)
        {
            if (string.IsNullOrWhiteSpace(diaDiem))
            {
                return null;
            }

            const string sql = @"
                SELECT TOP 1
                    hd.MaHD,
                    hd.TenHD,
                    hd.NgayBatDau,
                    hd.NgayKetThuc,
                    hd.TrangThai,
                    ISNULL((
                        SELECT STRING_AGG(clb.TenCLB, N', ')
                        FROM TO_CHUC tc
                        JOIN CLB_DOI_NHOM clb ON tc.MaCLB = clb.MaCLB
                        WHERE tc.MaHD = hd.MaHD
                    ), N'Chưa xác định') AS DonViToChuc
                FROM HOAT_DONG hd
                WHERE hd.TrangThai IN (N'Chờ duyệt', N'Sắp diễn ra', N'Đang diễn ra')
                  AND (@ExcludeMaHD IS NULL OR hd.MaHD <> @ExcludeMaHD)
                  AND LOWER(LTRIM(RTRIM(ISNULL(hd.DiaDiem, N'')))) = LOWER(LTRIM(RTRIM(@DiaDiem)))
                  AND hd.NgayBatDau <= @NgayKetThuc
                  AND hd.NgayKetThuc >= @NgayBatDau
                ORDER BY hd.NgayBatDau";

            var parameters = new[]
            {
                new SqlParameter("@ExcludeMaHD", string.IsNullOrWhiteSpace(excludeMaHD) ? (object)DBNull.Value : excludeMaHD.Trim()),
                new SqlParameter("@DiaDiem", diaDiem.Trim()),
                new SqlParameter("@NgayBatDau", ngayBatDau.Date),
                new SqlParameter("@NgayKetThuc", ngayKetThuc.Date)
            };

            var dt = await _dbHelper.ExecuteQueryAsync(sql, parameters);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            var row = dt.Rows[0];
            string maHd = row["MaHD"].ToString()!;
            string tenHd = row["TenHD"].ToString()!;
            string donVi = row["DonViToChuc"].ToString()!;
            string trangThai = row["TrangThai"].ToString()!;
            DateTime nbd = Convert.ToDateTime(row["NgayBatDau"]);
            DateTime nkt = Convert.ToDateTime(row["NgayKetThuc"]);

            return $"Địa điểm '{diaDiem.Trim()}' đã trùng lịch với sự kiện [{maHd}] {tenHd} (Đơn vị: {donVi}, {nbd:dd/MM/yyyy} - {nkt:dd/MM/yyyy}, Trạng thái: {trangThai}).";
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

        private async Task<bool> IsActivityOwnedByClubAsync(string maHd, string maClb)
        {
            string query = "SELECT COUNT(1) FROM TO_CHUC WHERE MaHD = @MaHD AND MaCLB = @MaCLB";
            var parameters = new[]
            {
                new SqlParameter("@MaHD", maHd),
                new SqlParameter("@MaCLB", maClb)
            };
            return await _dbHelper.ExecuteScalarAsync<int>(query, parameters) > 0;
        }

        private async Task PopulateOfficersDropdown(ApproveActivityViewModel model)
        {
            try
            {
                string cbQuery = "SELECT MaCB, HoTen, ChucVu, DonVi FROM CAN_BO ORDER BY DonVi, HoTen";
                var dt = await _dbHelper.ExecuteQueryAsync(cbQuery);

                model.OfficerList = dt.Rows.Cast<DataRow>().Select(r => new SelectListItem
                {
                    Value = r["MaCB"].ToString(),
                    Text = $"{r["HoTen"]} ({r["ChucVu"]} - {r["DonVi"]})"
                }).ToList();

                // Mặc định chọn cán bộ đầu tiên nếu chưa chọn
                if (string.IsNullOrEmpty(model.MaCanBo) && model.OfficerList.Count > 0)
                {
                    model.MaCanBo = model.OfficerList[0].Value;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách cán bộ phê duyệt");
                model.OfficerList = new List<SelectListItem>();
            }
        }

        private async Task PopulateFormDropdowns(ActivityFormViewModel model)
        {
            try
            {
                string clbQuery = "SELECT MaCLB, TenCLB, PhanLoai FROM CLB_DOI_NHOM WHERE TrangThaiHoatDong = N'Đang hoạt động' ORDER BY TenCLB";
                var dt = await _dbHelper.ExecuteQueryAsync(clbQuery);

                model.ClubList = dt.Rows.Cast<DataRow>().Select(r => new SelectListItem
                {
                    Value = r["MaCLB"].ToString(),
                    Text = $"{r["TenCLB"]} [{r["PhanLoai"]}]"
                }).ToList();

                if (User.IsInRole("ADMIN") && (model.TrangThai == "Chờ duyệt" || model.TrangThai == "Sắp diễn ra"))
                {
                    model.StatusList = new List<SelectListItem>
                    {
                        new SelectListItem { Value = model.TrangThai, Text = model.TrangThai },
                        new SelectListItem { Value = "Đã hủy", Text = "Đã hủy" }
                    };
                }
                else
                {
                    model.StatusList = new List<SelectListItem>
                    {
                        new SelectListItem { Value = model.TrangThai, Text = model.TrangThai }
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy danh sách CLB cho form hoạt động");
                model.ClubList = new List<SelectListItem>();
            }
        }

        private async Task<string> GenerateNextActivityIdAsync()
        {
            try
            {
                string query = "SELECT TOP 1 MaHD FROM HOAT_DONG ORDER BY LEN(MaHD) DESC, MaHD DESC";
                var dt = await _dbHelper.ExecuteQueryAsync(query);
                if (dt.Rows.Count > 0)
                {
                    string lastId = dt.Rows[0]["MaHD"].ToString()!;
                    if (lastId.StartsWith("HD") && int.TryParse(lastId.Substring(2), out int currentNum))
                    {
                        return $"HD{(currentNum + 1):D2}";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể tự sinh mã hoạt động, sử dụng mã ngẫu nhiên");
            }

            return $"HD{DateTime.Now:MMdd}";
        }
        #endregion
    }
}
