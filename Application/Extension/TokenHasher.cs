using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Application.Extension
{
    public static class TokenHasher
    {
        public static string HashToken(string token)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
        public static bool VerifyToken(string token, string hashedToken)
        {
            var hashedInput = HashToken(token);
            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(hashedInput),
                Convert.FromBase64String(hashedToken));
        }
    }
}
