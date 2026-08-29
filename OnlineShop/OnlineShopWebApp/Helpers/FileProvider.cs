namespace OnlineShopWebApp.Helpers
{
    public class FileProvider
    {
        public static void Append(string fileName, string value)
        {
            using StreamWriter writer = new(fileName, true);
            writer.WriteLine(value);
        }
        public static void Replace(string fileName, string value)
        {
            using StreamWriter writer = new(fileName, false);
            writer.WriteLine(value);
        }
        public static string GetValues(string fileName)
        {
            using StreamReader reader = new(fileName);
            return reader.ReadToEnd();
        }
        public static bool Exists(string fileName)
        {
            return File.Exists(fileName);
        }
        public static void Clear(string fileName)
        {
            File.WriteAllText(fileName, string.Empty);
        }
    }
}