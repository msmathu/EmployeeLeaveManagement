using Microsoft.AspNetCore.Identity;
using System.Text;

namespace Madhusuthanan_.DB
{
    public class PasswordHasher
    {
        private static readonly PasswordHasher<object> _hasher = new();

        public static string Hash(string password) => _hasher.HashPassword(null, password);

        public static bool Verify(string hash, string provided) =>
            _hasher.VerifyHashedPassword(null, hash, provided) == PasswordVerificationResult.Success
            || _hasher.VerifyHashedPassword(null, hash, provided) == PasswordVerificationResult.SuccessRehashNeeded;
    }

    public static class SimplePasswordHasher
    {
        public static string EncodeBase64(string password)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
        }

        public static bool Verify(string storedBase64, string inputPassword)
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(storedBase64));
            return decoded == inputPassword;
        }
    }
}
