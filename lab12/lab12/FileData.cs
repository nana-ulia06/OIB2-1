using System.IO;

namespace lab12
{
    public class FileData
    {
        public void SaveToFile(string fileName, string data)
        {
            File.WriteAllText(fileName, data);
        }
        public string ReadFromFile(string fileName)
        {
            return File.ReadAllText(fileName);
        }
    }
}