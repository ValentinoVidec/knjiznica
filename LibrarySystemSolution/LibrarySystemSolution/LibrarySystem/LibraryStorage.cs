using System.Text.Json;

namespace LibrarySystem
{
    public static class LibraryStorage
    {
        private static readonly string filePath = "books.json";

        public static List<Book> LoadBooks()
        {
            if (!File.Exists(filePath))
                return new List<Book>();

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Book>();

            return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
        }

        public static void SaveBooks(List<Book> books)
        {
            string json = JsonSerializer.Serialize(books, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }
    }
}