using System;

namespace bibliotheeksysteem
{
    public class EBook : Book, IReadable // eBook class inheriting from Book and implementing IReadable
    {
        public double FileSize { get; set; }
        public string Type => "eBook";
        

        public EBook() { }

        public EBook(string title, string author, int isbn, int year, string genre, double fileSize)
            : base(title, author, isbn, year, genre)
        {
            FileSize = fileSize;
        }

        // Implement IReadable

        public new void Read()
        {
            Console.WriteLine($"Now reading the Ebook \"{Title}\" by {Author}...");
        }

        // Shadow base method with 'new' instead of override

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"Format: {Type}, File Size: {FileSize} MB");
        }
    }
}