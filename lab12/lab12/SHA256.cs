using System.Text;
using System.Security.Cryptography;

namespace lab12
{
    public class SHA256
    {
        public string Hash(string text)
        {
            using (SHA1 sha256 = SHA1.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}