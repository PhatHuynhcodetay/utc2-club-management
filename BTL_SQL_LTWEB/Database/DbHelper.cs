using System.Data;
using Microsoft.Data.SqlClient;

namespace BTL_SQL_LTWEB.Database
{
    /// <summary>
    /// Giao diện định nghĩa các thao tác tương tác dữ liệu với SQL Server (Data Access Layer)
    /// </summary>
    public interface IDbHelper
    {
        /// <summary>
        /// Tạo một kết nối SqlConnection mới từ chuỗi kết nối cấu hình
        /// </summary>
        SqlConnection CreateConnection();

        /// <summary>
        /// Thực thi câu lệnh SQL hoặc Stored Procedure không trả về dữ liệu (INSERT, UPDATE, DELETE)
        /// </summary>
        Task<int> ExecuteNonQueryAsync(string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Thực thi câu lệnh SQL hoặc Stored Procedure trả về một giá trị duy nhất (ô đầu tiên của dòng đầu tiên)
        /// </summary>
        Task<T?> ExecuteScalarAsync<T>(string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Thực thi câu lệnh SQL hoặc Stored Procedure trả về một bảng dữ liệu (DataTable)
        /// </summary>
        Task<DataTable> ExecuteQueryAsync(string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text);

        /// <summary>
        /// Thực thi câu lệnh SQL hoặc Stored Procedure trả về nhiều bảng dữ liệu (DataSet)
        /// </summary>
        Task<DataSet> ExecuteDataSetAsync(string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text);

        // --- CÁC HÀM TIỆN ÍCH DÀNH RIÊNG CHO STORED PROCEDURE ---

        /// <summary>
        /// Gọi Stored Procedure thực hiện cập nhật/thêm mới (vd: sp_ThemThanhVienCLB, sp_CapNhatRoiCLB, sp_DuyetHoatDong)
        /// </summary>
        Task<int> ExecuteStoredProcedureNonQueryAsync(string spName, params SqlParameter[] parameters);

        /// <summary>
        /// Gọi Stored Procedure trả về DataTable (vd: xem danh sách qua Procedure)
        /// </summary>
        Task<DataTable> ExecuteStoredProcedureQueryAsync(string spName, params SqlParameter[] parameters);

        /// <summary>
        /// Gọi Stored Procedure trả về nhiều bảng dữ liệu DataSet (vd: sp_BaoCaoTongKetCLB)
        /// </summary>
        Task<DataSet> ExecuteStoredProcedureDataSetAsync(string spName, params SqlParameter[] parameters);

        // --- CÁC HÀM TIỆN ÍCH DÀNH RIÊNG CHO USER-DEFINED FUNCTION ---

        /// <summary>
        /// Thực thi Scalar Function trả về một giá trị (vd: dbo.fn_DemThanhVienHienTai, dbo.fn_TongKinhPhiThucTeCLB)
        /// </summary>
        Task<T?> ExecuteScalarFunctionAsync<T>(string functionCall, params SqlParameter[] parameters);

        /// <summary>
        /// Thực thi Table-Valued Function trả về bảng dữ liệu (vd: dbo.fn_DanhSachHoatDongTrongKhoang, dbo.fn_LichSuSinhVienToanDien)
        /// </summary>
        Task<DataTable> ExecuteTableFunctionAsync(string functionCall, params SqlParameter[] parameters);

        /// <summary>
        /// Thực thi nhiều câu lệnh / tác vụ CSDL trong MỘT SqlTransaction duy nhất (tự động rollback khi xảy ra lỗi)
        /// </summary>
        Task ExecuteTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action);
    }

    /// <summary>
    /// Ngoại lệ tùy chỉnh cho tầng CSDL, bóc tách thông báo lỗi tiếng Việt thân thiện từ Trigger / RAISERROR
    /// </summary>
    public class DatabaseException : Exception
    {
        public int ErrorNumber { get; }

        public DatabaseException(string message, SqlException innerException)
            : base(message, innerException)
        {
            ErrorNumber = innerException.Number;
        }
    }

    /// <summary>
    /// Lớp triển khai ADO.NET Helper tương tác với CSDL SQL Server (QuanLyCLB_UTC2)
    /// </summary>
    public class DbHelper : IDbHelper
    {
        private readonly string _connectionString;
        private readonly ILogger<DbHelper> _logger;

        public DbHelper(IConfiguration configuration, ILogger<DbHelper> logger)
        {
            _logger = logger;
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chuỗi kết nối 'DefaultConnection' không tìm thấy trong appsettings.json.");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task ExecuteTransactionAsync(Func<SqlConnection, SqlTransaction, Task> action)
        {
            await using var connection = CreateConnection();
            await connection.OpenAsync();
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
            try
            {
                await action(connection, transaction);
                await transaction.CommitAsync();
            }
            catch (SqlException ex)
            {
                try
                {
                    await transaction.RollbackAsync();
                }
                catch (Exception rbEx)
                {
                    _logger.LogWarning(rbEx, "Lỗi khi rollback transaction");
                }
                throw HandleSqlException(ex, "ExecuteTransactionAsync");
            }
            catch (Exception)
            {
                try
                {
                    await transaction.RollbackAsync();
                }
                catch (Exception rbEx)
                {
                    _logger.LogWarning(rbEx, "Lỗi khi rollback transaction");
                }
                throw;
            }
        }

        public async Task<int> ExecuteNonQueryAsync(string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            try
            {
                await using var connection = CreateConnection();
                await using var command = CreateCommand(connection, commandText, parameters, commandType);

                await connection.OpenAsync();
                return await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                throw HandleSqlException(ex, commandText);
            }
        }

        public async Task<T?> ExecuteScalarAsync<T>(string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            try
            {
                await using var connection = CreateConnection();
                await using var command = CreateCommand(connection, commandText, parameters, commandType);

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();

                if (result == null || result == DBNull.Value)
                {
                    return default;
                }

                // Hỗ trợ chuyển đổi kiểu dữ liệu an toàn
                Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
                return (T)Convert.ChangeType(result, targetType);
            }
            catch (SqlException ex)
            {
                throw HandleSqlException(ex, commandText);
            }
        }

        public async Task<DataTable> ExecuteQueryAsync(string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            try
            {
                await using var connection = CreateConnection();
                await using var command = CreateCommand(connection, commandText, parameters, commandType);

                await connection.OpenAsync();
                await using var reader = await command.ExecuteReaderAsync();

                var dataTable = new DataTable();
                dataTable.Load(reader);
                return dataTable;
            }
            catch (SqlException ex)
            {
                throw HandleSqlException(ex, commandText);
            }
        }

        public async Task<DataSet> ExecuteDataSetAsync(string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text)
        {
            try
            {
                await using var connection = CreateConnection();
                await using var command = CreateCommand(connection, commandText, parameters, commandType);

                await connection.OpenAsync();
                await using var reader = await command.ExecuteReaderAsync();

                var dataSet = new DataSet();
                while (!reader.IsClosed)
                {
                    var table = new DataTable();
                    table.Load(reader);
                    dataSet.Tables.Add(table);
                }

                return dataSet;
            }
            catch (SqlException ex)
            {
                throw HandleSqlException(ex, commandText);
            }
        }

        // --- TRIỂN KHAI CÁC HÀM TIỆN ÍCH DÀNH CHO STORED PROCEDURE ---

        public Task<int> ExecuteStoredProcedureNonQueryAsync(string spName, params SqlParameter[] parameters)
        {
            return ExecuteNonQueryAsync(spName, parameters, CommandType.StoredProcedure);
        }

        public Task<DataTable> ExecuteStoredProcedureQueryAsync(string spName, params SqlParameter[] parameters)
        {
            return ExecuteQueryAsync(spName, parameters, CommandType.StoredProcedure);
        }

        public Task<DataSet> ExecuteStoredProcedureDataSetAsync(string spName, params SqlParameter[] parameters)
        {
            return ExecuteDataSetAsync(spName, parameters, CommandType.StoredProcedure);
        }

        // --- TRIỂN KHAI CÁC HÀM TIỆN ÍCH DÀNH CHO FUNCTION ---

        public Task<T?> ExecuteScalarFunctionAsync<T>(string functionCall, params SqlParameter[] parameters)
        {
            // functionCall ví dụ: "SELECT dbo.fn_DemThanhVienHienTai(@MaCLB)"
            string query = functionCall.Trim().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)
                ? functionCall
                : $"SELECT {functionCall}";

            return ExecuteScalarAsync<T>(query, parameters, CommandType.Text);
        }

        public Task<DataTable> ExecuteTableFunctionAsync(string functionCall, params SqlParameter[] parameters)
        {
            // functionCall ví dụ: "SELECT * FROM dbo.fn_DanhSachHoatDongTrongKhoang(@TuNgay, @DenNgay)"
            string query = functionCall.Trim().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)
                ? functionCall
                : $"SELECT * FROM {functionCall}";

            return ExecuteQueryAsync(query, parameters, CommandType.Text);
        }

        // --- HÀM PHỤ TRỢ (HELPERS) ---

        public static SqlCommand CreateCommand(SqlConnection connection, string commandText, SqlParameter[]? parameters = null, CommandType commandType = CommandType.Text, SqlTransaction? transaction = null)
        {
            var command = connection.CreateCommand();
            if (transaction != null)
            {
                command.Transaction = transaction;
            }
            command.CommandText = commandText;
            command.CommandType = commandType;
            command.CommandTimeout = 30;

            if (parameters != null && parameters.Length > 0)
            {
                foreach (var param in parameters)
                {
                    // Đảm bảo không truyền giá trị C# null thô (tránh lỗi SqlParameter null)
                    param.Value ??= DBNull.Value;
                    command.Parameters.Add(param);
                }
            }

            return command;
        }

        /// <summary>
        /// Bóc tách thông báo lỗi tiếng Việt từ RAISERROR trong Procedure hoặc Trigger (Number = 50000 hoặc mã lỗi vi phạm)
        /// </summary>
        private DatabaseException HandleSqlException(SqlException ex, string commandText)
        {
            _logger.LogError(ex, "Lỗi thực thi SQL trên lệnh '{CommandText}': {ErrorMessage}", commandText, ex.Message);

            string userFriendlyMessage = ExtractUserFriendlyMessage(ex);
            return new DatabaseException(userFriendlyMessage, ex);
        }

        /// <summary>
        /// Trích xuất thông điệp thân thiện: lọc bỏ các tiền tố hoặc định dạng kỹ thuật của SQL Server
        /// </summary>
        private static string ExtractUserFriendlyMessage(SqlException ex)
        {
            string rawMessage = ex.Message;

            // Xử lý các thông báo từ Trigger/Procedure tự định nghĩa có chứa "LỖI:" hoặc "Lỗi:"
            int indexLoi = rawMessage.IndexOf("LỖI:", StringComparison.OrdinalIgnoreCase);
            if (indexLoi >= 0)
            {
                return rawMessage[indexLoi..].Trim();
            }

            indexLoi = rawMessage.IndexOf("Lỗi:", StringComparison.OrdinalIgnoreCase);
            if (indexLoi >= 0)
            {
                return rawMessage[indexLoi..].Trim();
            }

            // Xử lý một số mã lỗi phổ biến của SQL Server
            return ex.Number switch
            {
                2627 or 2601 => "Dữ liệu bị trùng lặp (khóa chính hoặc giá trị duy nhất đã tồn tại trong hệ thống).",
                547 => "Vi phạm ràng buộc dữ liệu quan hệ hoặc điều kiện kiểm tra (Foreign Key/Check Constraint).",
                4060 => "Không thể mở cơ sở dữ liệu đã yêu cầu. Vui lòng kiểm tra tên Database.",
                18456 => "Đăng nhập SQL Server thất bại. Vui lòng kiểm tra tài khoản hoặc phân quyền.",
                53 or 2 => "Không thể kết nối đến máy chủ SQL Server. Vui lòng kiểm tra dịch vụ SQL Server đang chạy.",
                _ => rawMessage
            };
        }
    }
}
