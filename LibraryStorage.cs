using System;
using System.IO;
using System.Text.Json;

namespace bibliotheeksysteem
{
    public class LibraryStorage
    {
        private readonly string dataFile;

        public LibraryStorage()
        {
            // search for folder named "bibliotheeksysteem"
            string currentDir = Directory.GetCurrentDirectory();
            while (!string.IsNullOrEmpty(currentDir) &&
                   Path.GetFileName(currentDir) != "bibliotheeksysteem")
            {
                currentDir = Directory.GetParent(currentDir)?.FullName;
            }

            if (!string.IsNullOrEmpty(currentDir))
            {
                dataFile = Path.Combine(currentDir, "library.json");
            }
            else
            {
                // fallback: save in working directory
                dataFile = Path.Combine(Directory.GetCurrentDirectory(), "library.json");
            }
        }

        public void Save(List<Book> books) //writes data to file
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(books, options);
            File.WriteAllText(dataFile, json);
        }

        public List<Book> Load() //loads data from file
        {
            if (File.Exists(dataFile))
            {
                string json = File.ReadAllText(dataFile);
                return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
            }
            return new List<Book>();
        }
        
    }
}