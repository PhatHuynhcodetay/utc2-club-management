using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BTL_SQL_LTWEB.Database;
using BTL_SQL_LTWEB.Models.Entities;
using BTL_SQL_LTWEB.Models.ViewModels;

namespace BTL_SQL_LTWEB.Controllers
{
    /// <summary>
    /// Controller phụ trách phân hệ Quản lý Cán bộ (CAN_BO) - Chỉ dành cho Admin Đoàn - Hội
    /// </summary>
    [Authorize(Roles = "ADMIN")]
    public class OfficerController : Controller
    {
        private readonly IDbHelper _dbHelper;
        private readonly ILogger<OfficerController> _logger;

        public OfficerController(IDbHelper dbHelper, ILogger<OfficerController> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        // GET: Officer
        public async Task<IActionResult> Index(string? searchTerm, string? donViFilter)
        {
            var viewModel = new CanBoListViewModel
            {
                SearchTerm = searchTerm?.Trim(),
                DonViFilter = donViFilter?.Trim()
            };

            try
            {
                // 1. Lấy danh sách các đơn vị để nạp vào bộ lọc dropdown
                string queryDonVi = "SELECT DISTINCT DonVi FROM CAN_BO WHERE DonVi IS NOT NULL AND DonVi <> '' ORDER BY DonVi";
                var dtDonVi = await _dbHelper.ExecuteQueryAsync(queryDonVi);
                foreach (DataRow row in dtDonVi.Rows)
                {
                    if (row["DonVi"] != DBNull.Value)
                    {
                        viewModel.DanhSachDonVi.Add(row["DonVi"].ToString()!);
                    }
                }

                // 2. Lấy danh sách cán bộ có hỗ trợ tìm kiếm và lọc
                string queryCanBo = @"
                    SELECT MaCB, HoTen, ChucVu, DonVi, SDT 
                    FROM CAN_BO 
                    WHERE (@SearchTerm IS NULL OR HoTen LIKE '%' + @SearchTerm + '%' OR MaCB LIKE '%' + @SearchTerm + '%')
                      AND (@DonViFilter IS NULL OR DonVi = @DonViFilter)
                    ORDER BY MaCB";

                var parameters = new[]
                {
                    new SqlParameter("@SearchTerm", string.IsNullOrWhiteSpace(viewModel.SearchTerm) ? DBNull.Value : viewModel.SearchTerm),
                    new SqlParameter("@DonViFilter", string.IsNullOrWhiteSpace(viewModel.DonViFilter) ? DBNull.Value : viewModel.DonViFilter)
                };

                var dtCanBo = await _dbHelper.ExecuteQueryAsync(queryCanBo, parameters);
                foreach (DataRow row in dtCanBo.Rows)
                {
                    viewModel.CanBos.Add(new CanBo
                    {
                        MaCB = row["MaCB"].ToString()!,
                        HoTen = row["HoTen"].ToString()!,
                        ChucVu = row["ChucVu"] != DBNull.Value ? row["ChucVu"].ToString() : null,
                        DonVi = row["DonVi"] != DBNull.Value ? row["DonVi"].ToString() : null,
                        SDT = row["SDT"] != DBNull.Value ? row["SDT"].ToString() : null
                    });
                }
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi tải danh sách cán bộ");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tải danh sách cán bộ");
                TempData["ErrorMessage"] = "Không thể tải dữ liệu cán bộ. Vui lòng liên hệ quản trị viên.";
            }

            return View(viewModel);
        }

        // GET: Officer/Create
        public IActionResult Create()
        {
            return View(new CanBo());
        }

        // POST: Officer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CanBo model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Kiểm tra trùng lặp khóa chính MaCB
                string checkQuery = "SELECT COUNT(1) FROM CAN_BO WHERE MaCB = @MaCB";
                var checkParam = new[] { new SqlParameter("@MaCB", model.MaCB.Trim()) };
                int exists = await _dbHelper.ExecuteScalarAsync<int>(checkQuery, checkParam);

                if (exists > 0)
                {
                    ModelState.AddModelError("MaCB", $"Mã cán bộ '{model.MaCB}' đã tồn tại trong hệ thống!");
                    return View(model);
                }

                // Thực hiện thêm mới cán bộ
                string insertQuery = @"
                    INSERT INTO CAN_BO (MaCB, HoTen, ChucVu, DonVi, SDT) 
                    VALUES (@MaCB, @HoTen, @ChucVu, @DonVi, @SDT)";

                var insertParams = new[]
                {
                    new SqlParameter("@MaCB", model.MaCB.Trim()),
                    new SqlParameter("@HoTen", model.HoTen.Trim()),
                    new SqlParameter("@ChucVu", (object?)model.ChucVu?.Trim() ?? DBNull.Value),
                    new SqlParameter("@DonVi", (object?)model.DonVi?.Trim() ?? DBNull.Value),
                    new SqlParameter("@SDT", (object?)model.SDT?.Trim() ?? DBNull.Value)
                };

                await _dbHelper.ExecuteNonQueryAsync(insertQuery, insertParams);

                TempData["SuccessMessage"] = $"Thêm mới cán bộ {model.HoTen} ({model.MaCB}) thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi thêm cán bộ");
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi lưu cán bộ. Vui lòng liên hệ quản trị viên.");
                return View(model);
            }
        }

        // GET: Officer/Edit/DTN01
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Mã cán bộ không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                string query = "SELECT MaCB, HoTen, ChucVu, DonVi, SDT FROM CAN_BO WHERE MaCB = @MaCB";
                var dt = await _dbHelper.ExecuteQueryAsync(query, new[] { new SqlParameter("@MaCB", id.Trim()) });

                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"Không tìm thấy cán bộ với mã '{id}'!";
                    return RedirectToAction(nameof(Index));
                }

                var row = dt.Rows[0];
                var model = new CanBo
                {
                    MaCB = row["MaCB"].ToString()!,
                    HoTen = row["HoTen"].ToString()!,
                    ChucVu = row["ChucVu"] != DBNull.Value ? row["ChucVu"].ToString() : null,
                    DonVi = row["DonVi"] != DBNull.Value ? row["DonVi"].ToString() : null,
                    SDT = row["SDT"] != DBNull.Value ? row["SDT"].ToString() : null
                };

                return View(model);
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "Lỗi CSDL khi lấy thông tin cán bộ mã {MaCB}", id);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi lấy thông tin cán bộ mã {MaCB}", id);
                TempData["ErrorMessage"] = "Lỗi khi tải thông tin cán bộ. Vui lòng liên hệ quản trị viên.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Officer/Edit/DTN01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, CanBo model)
        {
            if (id != model.MaCB)
            {
                TempData["ErrorMessage"] = "Mã cán bộ không khớp!";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                string updateQuery = @"
                    UPDATE CAN_BO 
                    SET HoTen = @HoTen, 
                        ChucVu = @ChucVu, 
                        DonVi = @DonVi, 
                        SDT = @SDT 
                    WHERE MaCB = @MaCB";

                var updateParams = new[]
                {
                    new SqlParameter("@MaCB", model.MaCB.Trim()),
                    new SqlParameter("@HoTen", model.HoTen.Trim()),
                    new SqlParameter("@ChucVu", (object?)model.ChucVu?.Trim() ?? DBNull.Value),
                    new SqlParameter("@DonVi", (object?)model.DonVi?.Trim() ?? DBNull.Value),
                    new SqlParameter("@SDT", (object?)model.SDT?.Trim() ?? DBNull.Value)
                };

                await _dbHelper.ExecuteNonQueryAsync(updateQuery, updateParams);

                TempData["SuccessMessage"] = $"Cập nhật thông tin cán bộ {model.HoTen} thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DatabaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi cập nhật cán bộ");
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi cập nhật cán bộ. Vui lòng liên hệ quản trị viên.");
                return View(model);
            }
        }

        // POST: Officer/Delete/DTN01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Mã cán bộ không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // 1. Kiểm tra ràng buộc: Cán bộ có đang phụ trách CLB nào không?
                string checkClbQuery = "SELECT COUNT(1) FROM CLB_DOI_NHOM WHERE MaCB = @MaCB";
                int clbCount = await _dbHelper.ExecuteScalarAsync<int>(checkClbQuery, new[] { new SqlParameter("@MaCB", id) });
                if (clbCount > 0)
                {
                    TempData["ErrorMessage"] = $"Không thể xóa cán bộ '{id}' vì đang là cán bộ phụ trách của {clbCount} CLB/Đội/Nhóm!";
                    return RedirectToAction(nameof(Index));
                }

                // 2. Kiểm tra ràng buộc: Cán bộ có từng phê duyệt hoạt động nào không?
                string checkHdQuery = "SELECT COUNT(1) FROM HOAT_DONG WHERE MaCBDuyet = @MaCB";
                int hdCount = await _dbHelper.ExecuteScalarAsync<int>(checkHdQuery, new[] { new SqlParameter("@MaCB", id) });
                if (hdCount > 0)
                {
                    TempData["ErrorMessage"] = $"Không thể xóa cán bộ '{id}' vì đã có dữ liệu phê duyệt cho {hdCount} hoạt động!";
                    return RedirectToAction(nameof(Index));
                }

                // 3. Thực hiện xóa
                string deleteQuery = "DELETE FROM CAN_BO WHERE MaCB = @MaCB";
                await _dbHelper.ExecuteNonQueryAsync(deleteQuery, new[] { new SqlParameter("@MaCB", id) });

                TempData["SuccessMessage"] = $"Đã xóa cán bộ mã '{id}' thành công khỏi hệ thống!";
            }
            catch (DatabaseException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xóa cán bộ");
                TempData["ErrorMessage"] = "Không thể xóa cán bộ do xảy ra lỗi hệ thống. Vui lòng liên hệ quản trị viên.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
