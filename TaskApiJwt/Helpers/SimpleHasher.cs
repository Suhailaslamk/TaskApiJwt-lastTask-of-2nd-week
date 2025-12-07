using System.Security.Cryptography;
using System.Text;

namespace TaskApiJwt.Helpers
{
    public static class SimpleHasher
    {
        public static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hashed = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hashed);
        }

        public static bool Verify(string input, string hash)
        {
            return Hash(input) == hash;
        }
    }
}