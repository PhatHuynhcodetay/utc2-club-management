using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace BTL_SQL_LTWEB.Database
{
    /// <summary>
    /// Hosted Service chạy khi khởi động ứng dụng để băm các mật khẩu còn ở dạng plaintext trong bảng TAI_KHOAN.
    /// Đảm bảo idempotent: chỉ băm các dòng chưa có tiền tố "AQAAAA".
    /// </summary>
    public class AccountSeeder : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<AccountSeeder> _logger;

        public AccountSeeder(
            IServiceProvider serviceProvider,
            IPasswordService passwordService,
            ILogger<AccountSeeder> logger)
        {
            _serviceProvider = serviceProvider;
            _passwordService = passwordService;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbHelper = scope.ServiceProvider.GetRequiredService<IDbHelper>();

                var dt = await dbHelper.ExecuteQueryAsync("SELECT TenDangNhap, MatKhau FROM TAI_KHOAN");
                int hashedCount = 0;

                var toUpdate = new List<(string Username, string Hash)>();
                foreach (DataRow row in dt.Rows)
                {
                    string username = row["TenDangNhap"]?.ToString() ?? string.Empty;
                    string password = row["MatKhau"] != DBNull.Value ? row["MatKhau"].ToString() ?? string.Empty : string.Empty;

                    if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password) && !password.StartsWith("AQAAAA", StringComparison.Ordinal))
                    {
                        string hash = _passwordService.HashPassword(username, password);
                        toUpdate.Add((username, hash));
                    }
                }

                if (toUpdate.Count > 0)
                {
                    await dbHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        foreach (var item in toUpdate)
                        {
                            await using var cmd = conn.CreateCommand();
                            cmd.Transaction = tran;
                            cmd.CommandText = "UPDATE TAI_KHOAN SET MatKhau = @MatKhau WHERE TenDangNhap = @TenDangNhap";
                            cmd.Parameters.Add(new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = item.Hash });
                            cmd.Parameters.Add(new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = item.Username });
                            await cmd.ExecuteNonQueryAsync(cancellationToken);
                            hashedCount++;
                        }
                    });
                }

                _logger.LogInformation("AccountSeeder hoàn tất kiểm tra TAI_KHOAN: đã băm {Count} tài khoản.", hashedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AccountSeeder gặp lỗi khi băm mật khẩu khởi động.");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
