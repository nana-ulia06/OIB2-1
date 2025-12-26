namespace lab12
{
    public class DigitalSignature
    {
        public bool VerifyHash(string origHash, string newHash)
        {
            return origHash.Equals(newHash);
        }
    }
}