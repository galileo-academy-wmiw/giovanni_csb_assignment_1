using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;    

namespace bibliotheeksysteem
{
  public class Library
  {
      private List<Book> books; // list to store books
      private readonly LibraryStorage storage; // storage handler for JSON persistence

      public Library() // constructor initializes storage and loads saved books
      {
          storage = new LibraryStorage();
          books = storage.Load();
      }

    public string AddBook(Book book) // method to add a book
    { 
        books.Add(book);
        storage.Save(books);   
      if (book is EBook ebook)
        return $"eBook \"{ebook.Title}\" added successfully!";
      else
        return $"Book \"{book.Title}\" added successfully!";
    }

      public List<Book> Search(string criteria, string value) // method to search for books
        {
            List<Book> results = new List<Book>();

            switch (criteria.ToLower())
            {
                case "title": // search by title with partial match
                    results = books
                        .Where(b => !string.IsNullOrEmpty(b.Title) &&
                                    b.Title.IndexOf(value.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();
                    break;

                case "author": // search by author with exact match
                    results = books
                        .Where(b => string.Equals(b.Author?.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    break;

                case "year": // search by publication year with exact match
                    if (int.TryParse(value.Trim(), out int year))
                    {
                        results = books.Where(b => b.PublicationYear == year).ToList();
                    }
                    break;

                case "isbn": //  search by ISBN with exact match
                    if (int.TryParse(value.Trim(), out int isbn))
                    {
                        results = books.Where(b => b.ISBN == isbn).ToList();
                    }
                    break;

                default: // invalid criteria
                    Console.WriteLine("Invalid search criteria.");
                    break;
            }

            // Feedback
            if (results.Count > 0)
                Console.WriteLine($"Found {results.Count} book(s) for {criteria}: \"{value}\"");
            else
                Console.WriteLine($"No books found for {criteria}: \"{value}\"");

            return results;
        }

    public void DisplayBooks() // method to display all books
    {
      if (books.Count == 0)
      {
        Console.WriteLine("No books in the library.");
        return;
      }

      foreach (Book book in books)
      {
        Console.WriteLine($"{book.Title} by {book.Author} written in {book.PublicationYear} with number {book.ISBN} in genre {book.Genre}");
      }
    }
        

    public bool RemoveBook(string title) // method to remove a book by title
    {
        var bookToRemove = books.FirstOrDefault(b =>
            string.Equals(b.Title?.Trim(), title.Trim(), StringComparison.OrdinalIgnoreCase));

        if (bookToRemove != null)
        {
            books.Remove(bookToRemove);
            storage.Save(books);
            Console.WriteLine($"Book \"{title}\" removed successfully.");
            return true;
        }

        Console.WriteLine($"No book found with title \"{title}\".");
        return false;
    }
    
    public void ReadBook(string title)
    {
        storage.Load();

        var bookToRead = books.FirstOrDefault(b =>
            string.Equals(b.Title?.Trim(), title.Trim(), StringComparison.OrdinalIgnoreCase));

        if (bookToRead != null && bookToRead is IReadable readableBook)
        {
            readableBook.Read();
        }
        else
        {
            Console.WriteLine($"No book found with title \"{title}\".");
        }
    }

}

}