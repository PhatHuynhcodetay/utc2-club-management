using System.Data;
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
    /// Controller phụ trách phân hệ Quản lý CLB / Đội / Nhóm (CLB_DOI_NHOM)
    /// </summary>
    public class ClubController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<ClubController> _logger;

        public ClubController(IDbHelper dbHelper, ILogger<ClubController> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: Club
        public async Task<IActionResult> Index(string? searchTerm, string? phanLoaiFilter, string viewMode = "card")
        {
            var viewModel = new ClubListViewModel
            {
                SearchTerm = searchTerm?.Trim(),
                PhanLoaiFilter = phanLoaiFilter?.Trim(),
                ViewMode = viewMode?.ToLower() == "table" ? "table" : "card"
            };

            try
            {
                bool isManager = User.IsInRole("ADMIN") || User.IsInRole("CHU_NHIEM");

                // Truy vấn trực tiếp từ View SQL v_ThongKeTongQuanCLB kết hợp lấy MucDich từ CLB_DOI_NHOM
                string query = @"
                    SELECT 
                        v.MaCLB, v.TenCLB, v.PhanLoai, v.NgayThanhLap, v.TrangThaiHoatDong,
                        c.MucDich,
                        v.CanBoPhuTrach, v.ChucVuCB, 
                        v.SoThanhVienHienTai, v.SoHoatDongToChuc, v.TongKinhPhiThucTe
                    FROM v_ThongKeTongQuanCLB v
                    LEFT JOIN CLB_DOI_NHOM c ON v.MaCLB = c.MaCLB
                    WHERE (@SearchTerm IS NULL OR v.TenCLB LIKE '%' + @SearchTerm + '%' OR v.MaCLB LIKE '%' + @SearchTerm + '%')
                      AND (@PhanLoaiFilter IS NULL OR v.PhanLoai = @PhanLoaiFilter)
                    ORDER BY v.MaCLB";

                var parameters = new[]
                {
                    new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(viewModel.SearchTerm) ? DBNull.Value : viewModel.SearchTerm),
                    new SqlParameter("@PhanLoaiFilter", string.IsNullOrWhiteSpace(viewModel.PhanLoaiFilter) ? DBNull.Value : viewModel.PhanLoaiFilter)
                };

                var dt = await _dbHelper.ExecuteQueryAsync(query, parameters);
                foreach (DataRow row in dt.Rows)
                {
                    viewModel.Clubs.Add(new ClubOverviewViewModel
                    {
                        MaCLB = row["MaCLB"].ToString()!,
                        TenCLB = row["TenCLB"].ToString()!,
                        PhanLoai = row["PhanLoai"].ToString()!,
                        NgayThanhLap = row["NgayThanhLap"] != DBNull.Value ? Convert.ToDateTime(row["NgayThanhLap"]) : null,
                        TrangThaiHoatDong = row["TrangThaiHoatDong"].ToString()!,
                        MucDich = row["MucDich"] != DBNull.Value ? row["MucDich"].ToString() : null,
                        CanBoPhuTrach = row["CanBoPhuTrach"] != DBNull.Value ? row["CanBoPhuTrach"].ToString() : null,
                        ChucVuCB = row["ChucVuCB"] != DBNull.Value ? row["ChucVuCB"].ToString() : null,
                        SoThanhVienHienTai = row["SoThanhVienHienTai"] != DBNull.Value ? Convert.ToInt32(row["SoThanhVienHienTai"]) : 0,
                        SoHoatDongToChuc = row["SoHoatDongToChuc"] != DBNull.Value ? Convert.ToInt32(row["SoHoatDongToChuc"]) : 0,
                        TongKinhPhiThucTe = (isManager && row["TongKinhPhiThucTe"] != DBNull.Value) ? Convert.ToDecimal(row["TongKinhPhiThucTe"]) : 0
                    });
                }

                // Đồng bộ 2 thẻ KPI tổng (Sự kiện đã tổ chức & Kinh phí thực tế) trực tiếp từ HOAT_DONG
                const string kpiTotalSql = @"
                    SELECT
                        COUNT(*) AS TongSuKien,
                        ISNULL(SUM(NganSachThucTe), 0) AS TongKinhPhi,
                        (SELECT COUNT(*) FROM (
                            SELECT tc.MaHD
                            FROM TO_CHUC tc
                            JOIN HOAT_DONG h ON tc.MaHD = h.MaHD
                            WHERE h.TrangThai = N'Đã hoàn thành'
                            GROUP BY tc.MaHD
                            HAVING COUNT(*) >= 2
                        ) co) AS SoSuKienDongToChuc
                    FROM HOAT_DONG
                    WHERE TrangThai = N'Đã hoàn thành'";
                var kpiDt = await _dbHelper.ExecuteQueryAsync(kpiTotalSql);
                if (kpiDt.Rows.Count > 0)
                {
                    viewModel.TongSuKienThucTe = Convert.ToInt32(kpiDt.Rows[0]["TongSuKien"]);
                    viewModel.TongKinhPhiThucTeToanTruong = isManager ? Convert.ToDecimal(kpiDt.Rows[0]["TongKinhPhi"]) : 0;
                    viewModel.SoSuKienDongToChuc = Convert.ToInt32(kpiDt.Rows[0]["SoSuKienDongToChuc"]);
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải danh sách CLB từ v_ThongKeTongQuanCLB");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách CLB từ v_ThongKeTongQuanCLB");
                TempData["ErrorMessage"] = "Không thể tải dữ liệu câu lạc bộ. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // GET: Club/Create
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create()
        {
            var viewModel = new ClubFormViewModel
            {
                Club = new ClbDoiNhom
                {
                    NgayThanhLap = DateTime.Today,
                    PhanLoai = "Câu lạc bộ",
                    TrangThaiHoatDong = "Đang hoạt động"
                },
                OfficerList = await LoadOfficerSelectListAsync()
            };

            return View(viewModel);
        }

        // POST: Club/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create(ClubFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                return View(viewModel);
            }

            try
            {
                // 1. Kiểm tra trùng lặp khóa chính MaCLB
                string checkIdQuery = "SELECT COUNT(1) FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB";
                int idExists = await _dbHelper.ExecuteScalarAsync<int>(checkIdQuery, new[] { new SqlParameter("@MaCLB", viewModel.Club.MaCLB.Trim()) });
                if (idExists > 0)
                {
                    ModelState.AddModelError("Club.MaCLB", $"Mã tổ chức '{viewModel.Club.MaCLB}' đã tồn tại!");
                    viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                    return View(viewModel);
                }

                // 2. Kiểm tra ràng buộc UNIQUE cho TenCLB
                string checkNameQuery = "SELECT COUNT(1) FROM CLB_DOI_NHOM WHERE TenCLB = @TenCLB";
                int nameExists = await _dbHelper.ExecuteScalarAsync<int>(checkNameQuery, new[] { new SqlParameter("@TenCLB", viewModel.Club.TenCLB.Trim()) });
                if (nameExists > 0)
                {
                    ModelState.AddModelError("Club.TenCLB", $"Tên '{viewModel.Club.TenCLB}' đã được sử dụng bởi một tổ chức khác!");
                    viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                    return View(viewModel);
                }

                // 3. Thực thi INSERT
                string insertQuery = @"
                    INSERT INTO CLB_DOI_NHOM (MaCLB, TenCLB, PhanLoai, NgayThanhLap, MucDich, MaCB, TrangThaiHoatDong)
                    VALUES (@MaCLB, @TenCLB, @PhanLoai, @NgayThanhLap, @MucDich, @MaCB, @TrangThaiHoatDong)";

                var insertParams = new[]
                {
                    new SqlParameter("@MaCLB", viewModel.Club.MaCLB.Trim()),
                    new SqlParameter("@TenCLB", viewModel.Club.TenCLB.Trim()),
                    new SqlParameter("@PhanLoai", viewModel.Club.PhanLoai),
                    new SqlParameter("@NgayThanhLap", (object?)viewModel.Club.NgayThanhLap ?? DBNull.Value),
                    new SqlParameter("@MucDich", (object?)viewModel.Club.MucDich?.Trim() ?? DBNull.Value),
                    new SqlParameter("@MaCB", string.IsNullOrWhiteSpace(viewModel.Club.MaCB) ? DBNull.Value : viewModel.Club.MaCB),
                    new SqlParameter("@TrangThaiHoatDong", viewModel.Club.TrangThaiHoatDong)
                };

                await _dbHelper.ExecuteNonQueryAsync(insertQuery, insertParams);

                TempData["SuccessMessage"] = $"Thêm mới {viewModel.Club.PhanLoai} '{viewModel.Club.TenCLB}' ({viewModel.Club.MaCLB}) thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm mới CLB");
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi lưu thông tin. Vui lòng liên hệ quản trị viên.");
                viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                return View(viewModel);
            }
        }

        // GET: Club/Edit/STKT
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Mã tổ chức không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("CHU_NHIEM"))
            {
                string? userMaClb = User.FindFirst("MaCLB")?.Value;
                if (!string.Equals(id.Trim(), userMaClb, StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }
            }

            try
            {
                string query = "SELECT MaCLB, TenCLB, PhanLoai, NgayThanhLap, MucDich, MaCB, TrangThaiHoatDong FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB";
                var dt = await _dbHelper.ExecuteQueryAsync(query, new[] { new SqlParameter("@MaCLB", id.Trim()) });

                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy tổ chức có mã '{id}'!";
                    return RedirectToAction(nameof(Index));
                }

                var row = dt.Rows[0];
                var club = new ClbDoiNhom
                {
                    MaCLB = row["MaCLB"].ToString()!,
                    TenCLB = row["TenCLB"].ToString()!,
                    PhanLoai = row["PhanLoai"].ToString()!,
                    NgayThanhLap = row["NgayThanhLap"] != DBNull.Value ? Convert.ToDateTime(row["NgayThanhLap"]) : null,
                    MucDich = row["MucDich"] != DBNull.Value ? row["MucDich"].ToString() : null,
                    MaCB = row["MaCB"] != DBNull.Value ? row["MaCB"].ToString() : null,
                    TrangThaiHoatDong = row["TrangThaiHoatDong"].ToString()!
                };

                var viewModel = new ClubFormViewModel
                {
                    Club = club,
                    OfficerList = await LoadOfficerSelectListAsync(club.MaCB)
                };

                return View(viewModel);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải dữ liệu CLB mã {MaCLB}", id);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải dữ liệu CLB mã {MaCLB}", id);
                TempData["ErrorMessage"] = "Lỗi khi tải thông tin tổ chức. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Club/Edit/STKT
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,CHU_NHIEM")]
        public async Task<IActionResult> Edit(string id, ClubFormViewModel viewModel)
        {
            if (User.IsInRole("CHU_NHIEM"))
            {
                string? userMaClb = User.FindFirst("MaCLB")?.Value;
                if (!string.Equals(id?.Trim(), userMaClb, StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }
            }

            if (id != viewModel.Club.MaCLB)
            {
                TempData["ErrorMessage"] = "Mã tổ chức không khớp!";
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("CHU_NHIEM"))
            {
                string? maClbUser = User.FindFirst("MaCLB")?.Value;
                if (!string.Equals(maClbUser, id, StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                // Khóa quyền sửa các trường quản trị gốc đối với Chủ nhiệm (chống sửa qua DevTools)
                const string originalQuery = "SELECT PhanLoai, NgayThanhLap, MaCB, TrangThaiHoatDong FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB";
                var originalDt = await _dbHelper.ExecuteQueryAsync(originalQuery, new[] { new SqlParameter("@MaCLB", id) });
                if (originalDt.Rows.Count == 0)
                {
                    return NotFound();
                }

                var origRow = originalDt.Rows[0];
                viewModel.Club.PhanLoai = origRow["PhanLoai"]?.ToString() ?? string.Empty;
                viewModel.Club.NgayThanhLap = origRow["NgayThanhLap"] == DBNull.Value ? null : Convert.ToDateTime(origRow["NgayThanhLap"]);
                viewModel.Club.MaCB = origRow["MaCB"] == DBNull.Value ? null : origRow["MaCB"].ToString();
                viewModel.Club.TrangThaiHoatDong = origRow["TrangThaiHoatDong"]?.ToString() ?? "Đang hoạt động";
            }

            if (!ModelState.IsValid)
            {
                viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                return View(viewModel);
            }

            try
            {
                // Kiểm tra tên trùng với CLB khác (trừ chính nó)
                string checkNameQuery = "SELECT COUNT(1) FROM CLB_DOI_NHOM WHERE TenCLB = @TenCLB AND MaCLB <> @MaCLB";
                var checkParams = new[]
                {
                    new SqlParameter("@TenCLB", viewModel.Club.TenCLB.Trim()),
                    new SqlParameter("@MaCLB", viewModel.Club.MaCLB.Trim())
                };
                int nameExists = await _dbHelper.ExecuteScalarAsync<int>(checkNameQuery, checkParams);
                if (nameExists > 0)
                {
                    ModelState.AddModelError("Club.TenCLB", $"Tên '{viewModel.Club.TenCLB}' đã được sử dụng bởi một tổ chức khác!");
                    viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                    return View(viewModel);
                }

                // Thực thi UPDATE
                string updateQuery = @"
                    UPDATE CLB_DOI_NHOM 
                    SET TenCLB = @TenCLB, 
                        PhanLoai = @PhanLoai, 
                        NgayThanhLap = @NgayThanhLap, 
                        MucDich = @MucDich, 
                        MaCB = @MaCB, 
                        TrangThaiHoatDong = @TrangThaiHoatDong 
                    WHERE MaCLB = @MaCLB";

                var updateParams = new[]
                {
                    new SqlParameter("@MaCLB", viewModel.Club.MaCLB.Trim()),
                    new SqlParameter("@TenCLB", viewModel.Club.TenCLB.Trim()),
                    new SqlParameter("@PhanLoai", viewModel.Club.PhanLoai),
                    new SqlParameter("@NgayThanhLap", (object?)viewModel.Club.NgayThanhLap ?? DBNull.Value),
                    new SqlParameter("@MucDich", (object?)viewModel.Club.MucDich?.Trim() ?? DBNull.Value),
                    new SqlParameter("@MaCB", string.IsNullOrWhiteSpace(viewModel.Club.MaCB) ? DBNull.Value : viewModel.Club.MaCB),
                    new SqlParameter("@TrangThaiHoatDong", viewModel.Club.TrangThaiHoatDong)
                };

                await _dbHelper.ExecuteNonQueryAsync(updateQuery, updateParams);

                TempData["SuccessMessage"] = $"Cập nhật thông tin '{viewModel.Club.TenCLB}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi cập nhật CLB");
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi cập nhật. Vui lòng liên hệ quản trị viên.");
                viewModel.OfficerList = await LoadOfficerSelectListAsync(viewModel.Club.MaCB);
                return View(viewModel);
            }
        }

        // POST: Club/Delete/STKT
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Mã tổ chức không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Kiểm tra ràng buộc khóa ngoại (THAM_GIA, TO_CHUC, LICH_SINH_HOAT, LICH_SU_CHUC_VU, KHEN_THUONG_KY_LUAT)
                string checkQuery = @"
                    SELECT 
                        (SELECT COUNT(1) FROM THAM_GIA WHERE MaCLB = @MaCLB) +
                        (SELECT COUNT(1) FROM TO_CHUC WHERE MaCLB = @MaCLB) +
                        (SELECT COUNT(1) FROM LICH_SINH_HOAT WHERE MaCLB = @MaCLB) +
                        (SELECT COUNT(1) FROM LICH_SU_CHUC_VU WHERE MaCLB = @MaCLB) +
                        (SELECT COUNT(1) FROM KHEN_THUONG_KY_LUAT WHERE MaCLB = @MaCLB)";

                int refCount = await _dbHelper.ExecuteScalarAsync<int>(checkQuery, new[] { new SqlParameter("@MaCLB", id.Trim()) });
                if (refCount > 0)
                {
                    TempData["ErrorMessage"] = $"Không thể xóa tổ chức '{id}' vì đã có dữ liệu thành viên, hoạt động tổ chức, lịch sinh hoạt hoặc khen thưởng liên quan!";
                    return RedirectToAction(nameof(Index));
                }

                string deleteQuery = "DELETE FROM CLB_DOI_NHOM WHERE MaCLB = @MaCLB";
                await _dbHelper.ExecuteNonQueryAsync(deleteQuery, new[] { new SqlParameter("@MaCLB", id.Trim()) });

                TempData["SuccessMessage"] = $"Đã xóa tổ chức mã '{id}' thành công khỏi hệ thống!";
            }
            catch (DatabaseException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xóa CLB");
                TempData["ErrorMessage"] = "Không thể xóa tổ chức do xảy ra lỗi hệ thống. Vui lòng liên hệ quản trị viên.";
            }

            return RedirectToAction(nameof(Index));
        }

        // --- HÀM PHỤ TRỢ: LOAD DANH SÁCH CÁN BỘ VÀO SELECTLISTITEM ---
        private async Task<List<SelectListItem>> LoadOfficerSelectListAsync(string? selectedMaCB = null)
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem("-- Chưa phân công cán bộ phụ trách --", "")
            };

            try
            {
                string query = "SELECT MaCB, HoTen, ChucVu, DonVi FROM CAN_BO ORDER BY HoTen";
                var dt = await _dbHelper.ExecuteQueryAsync(query);

                foreach (DataRow row in dt.Rows)
                {
                    string maCB = row["MaCB"].ToString()!;
                    string hoTen = row["HoTen"].ToString()!;
                    string chucVu = row["ChucVu"] != DBNull.Value ? row["ChucVu"].ToString()! : "Cán bộ";

                    list.Add(new SelectListItem
                    {
                        Value = maCB,
                        Text = $"{maCB} - {hoTen} ({chucVu})",
                        Selected = (maCB == selectedMaCB)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách cán bộ cho dropdown");
            }

            return list;
        }
    }
}
