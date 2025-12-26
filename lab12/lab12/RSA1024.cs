using System.Security.Cryptography;
using System.Text;

namespace lab12
{
    public class RSA1024
    {
        private RSA _rsa;
        public RSA1024()
        {
            _rsa = RSA.Create(1024);
        }
        public void SaveKeys(string publicKeyPath, string privateKeyPath)
        {
            File.WriteAllText(publicKeyPath, Convert.ToBase64String(_rsa.ExportRSAPublicKey()));
            File.WriteAllText(privateKeyPath, Convert.ToBase64String(_rsa.ExportRSAPrivateKey()));
        }
        public byte[] Encrypt(string data)
        {
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);
            return _rsa.Encrypt(dataBytes, RSAEncryptionPadding.OaepSHA256);
        }
        public string Decrypt(byte[] encryptedData)
        {
            byte[] decryptedBytes = _rsa.Decrypt(encryptedData, RSAEncryptionPadding.OaepSHA256);
            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}
