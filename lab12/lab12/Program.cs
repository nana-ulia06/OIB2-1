using lab12;
public class Program
{
    private static void Main(string[] args)
    {
        RSA1024 app = new RSA1024();

        string str = "Дужик Ульяна Сергеевна";
        byte[] encryptedData = app.Encrypt(str);
        string decryptedData = app.Decrypt(encryptedData);

        SHA256 sha256 = new SHA256();
        string hash = sha256.Hash(str);

        app.SaveKeys("publicKey.txt", "privateKey.txt");

        File.WriteAllBytes("encryptedData.bin", encryptedData);
        File.WriteAllText("hash.txt", hash);

        Console.WriteLine($"original: {str}");
        Console.WriteLine($"decrypted: {decryptedData}");
        Console.WriteLine($"hash: {hash}");

        DigitalSignature ds = new DigitalSignature();
        bool isHashVerified = ds.VerifyHash(hash, sha256.Hash(decryptedData));
        Console.WriteLine($"hash verified: {isHashVerified}");

        string newStr = "Duzhik Uliana Sergeevna";
        string alteredHash = sha256.Hash(newStr);
        bool isNewHashVerify = ds.VerifyHash(hash, alteredHash);

        Console.WriteLine($"newStr: {newStr}");
        Console.WriteLine($"hash: {alteredHash}");
        Console.WriteLine($"alteredHash verified: {isNewHashVerify}");
    }
}