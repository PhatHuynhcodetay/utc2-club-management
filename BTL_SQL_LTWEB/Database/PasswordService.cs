using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace BTL_SQL_LTWEB.Database
{
    public interface IPasswordService
    {
        string HashPassword(string username, string password);
        (bool IsValid, bool NeedsRehash) VerifyPassword(string username, string storedPassword, string inputPassword);
    }

    /// <summary>
    /// Service dùng chung cho băm và xác minh mật khẩu bằng PasswordHasher&lt;string&gt;.
    /// </summary>
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<string> _passwordHasher;

        public PasswordService(PasswordHasher<string> passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        public string HashPassword(string username, string password)
        {
            return _passwordHasher.HashPassword(username, password);
        }

        public (bool IsValid, bool NeedsRehash) VerifyPassword(string username, string storedPassword, string inputPassword)
        {
            if (string.IsNullOrEmpty(storedPassword) || string.IsNullOrEmpty(inputPassword))
            {
                return (false, false);
            }

            if (storedPassword.StartsWith("AQAAAA", StringComparison.Ordinal))
            {
                var result = _passwordHasher.VerifyHashedPassword(username, storedPassword, inputPassword);
                return result switch
                {
                    PasswordVerificationResult.Success => (true, false),
                    PasswordVerificationResult.SuccessRehashNeeded => (true, true),
                    _ => (false, false)
                };
            }

            byte[] storedBytes = Encoding.UTF8.GetBytes(storedPassword);
            byte[] inputBytes = Encoding.UTF8.GetBytes(inputPassword);
            bool match = storedBytes.Length > 0 && CryptographicOperations.FixedTimeEquals(storedBytes, inputBytes);
            return (match, match);
        }
    }
}
