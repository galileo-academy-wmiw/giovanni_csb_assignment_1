using System;
using System.Text.Json.Serialization;

namespace bibliotheeksysteem
{

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Book), "book")]
    [JsonDerivedType(typeof(EBook), "ebook")]
    public class Book : IReadable
    
    
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int ISBN { get; set; }
        public int PublicationYear { get; set; }
        public string Genre { get; set; }

        public string Type { get; }

        public Book() { } // default constructor

        protected Book(string title, string author, int isbn, int year, string genre) // parameterized constructor
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationYear = year;
            Genre = genre;
        }

        public virtual void DisplayDetails() // method to display book details
        {
            Console.WriteLine($"{Title} by {Author} written in {PublicationYear} with number {ISBN} in genre {Genre}");
        }
        
        public void Read()
        {
            Console.WriteLine($"Now reading the book \"{Title}\" by {Author}...");
        }
        
    }
}

