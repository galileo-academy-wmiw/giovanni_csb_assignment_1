using System;

namespace bibliotheeksysteem
{
    public class UserInterface
    {
        private Library library = new Library(); // instance of the Library class
        private readonly AuthSystem auth = new AuthSystem(); // authentication system

        static void DisplayMenu() // shows the menu options
        {
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Remove Book");
            Console.WriteLine("3. Search Book");
            Console.WriteLine("4. Display All Books");
            Console.WriteLine("5. Read a Book");
            Console.WriteLine("6. Exit");
            Console.Write("Enter a number to pick an option: ");
        }
        
        public string GetUserInput() // gets user input
        {
            string input = Console.ReadLine();
            Console.WriteLine($"You entered: {input}");
            return input;
        }

        public void Run() // main loop for the UI 
        {
            // ask once if user wants to log in as admin
            Console.Write("Do you want to log in as administrator? (y/n): ");
            string adminChoice = Console.ReadLine()?.Trim().ToLower();

            if (adminChoice == "y")
            {
                auth.LoginAsAdmin(); // if login fails, stays guest
            }
            else
            {
                Console.WriteLine("Continuing as guest.");
            }

            while (true)
            {
                DisplayMenu();
                string choice = Console.ReadLine().Trim();

                if (choice == "1") // option to add a book
                {
                    if (!auth.IsAdmin())
                    {
                        Console.WriteLine("Access denied. Only administrator can add books.");
                    }
                    else
                    {
                        string isEbook = "";
                        while (true) // keep looping until valid input
                        {
                            Console.Write("Is this an eBook? (y/n): ");
                            isEbook = Console.ReadLine()?.Trim().ToLower();

                            if (isEbook == "y" || isEbook == "n")
                            {
                                break; // valid input, exit loop
                            }

                            Console.WriteLine("Invalid choice. Please enter 'y' or 'n'.");
                        }

                        if (isEbook == "y")
                        {
                            // Add eBook
                            EBook newEbook = new EBook();

                            Console.Write("Enter Title: ");
                            newEbook.Title = Console.ReadLine().Trim();
                            Console.Write("Enter Author: ");
                            newEbook.Author = Console.ReadLine().Trim();
                            Console.Write("Enter Publication Year: ");
                            newEbook.PublicationYear = int.Parse(Console.ReadLine().Trim());
                            Console.Write("Enter ISBN: ");
                            newEbook.ISBN = int.Parse(Console.ReadLine().Trim());
                            Console.Write("Enter Genre: ");
                            newEbook.Genre = Console.ReadLine().Trim();
                            Console.Write("Enter File Size (MB): ");
                            newEbook.FileSize = double.Parse(Console.ReadLine().Trim());

                            string message = library.AddBook(newEbook);
                            Console.WriteLine(message);
                        }
                        else if (isEbook == "n")
                        {
                            // Add normal book
                            Book newBook = new Book();

                            Console.Write("Enter Title: ");
                            newBook.Title = Console.ReadLine().Trim();
                            Console.Write("Enter Author: ");
                            newBook.Author = Console.ReadLine().Trim();
                            Console.Write("Enter Publication Year: ");
                            newBook.PublicationYear = int.Parse(Console.ReadLine().Trim());
                            Console.Write("Enter ISBN: ");
                            newBook.ISBN = int.Parse(Console.ReadLine().Trim());
                            Console.Write("Enter Genre: ");
                            newBook.Genre = Console.ReadLine().Trim();

                            string message = library.AddBook(newBook);
                            Console.WriteLine(message);
                        }
                    }
                }
                else if (choice == "2") // option to remove a book
                {
                    if (!auth.IsAdmin())
                    {
                        Console.WriteLine("Access denied. Only administrator can remove books.");
                    }
                    else
                    {
                        Console.Write("Enter title to remove: ");
                        string title = Console.ReadLine().Trim();
                        library.RemoveBook(title);
                    }
                }
                else if (choice == "3") // option to search for a book
                {
                    Console.WriteLine(" Search Options:");
                    Console.WriteLine("1. Search by Title (partial match)");
                    Console.WriteLine("2. Search by Author (exact match)");
                    Console.WriteLine("3. Search by Publication Year (exact match)");
                    Console.WriteLine("4. Search by ISBN (exact match)");
                    Console.Write("Choose an option: ");
                    string searchChoice = Console.ReadLine()?.Trim();

                    string criteria = "";
                    string value = "";

                    if (searchChoice == "1") // search by title
                    {
                        criteria = "title";
                        Console.Write("Enter part of the title: ");
                        value = Console.ReadLine();
                    }
                    else if (searchChoice == "2") // search by author
                    {
                        criteria = "author";
                        Console.Write("Enter author name: ");
                        value = Console.ReadLine();
                    }
                    else if (searchChoice == "3") // search by publication year
                    {
                        criteria = "year";
                        Console.Write("Enter publication year: ");
                        value = Console.ReadLine();
                    }
                    else if (searchChoice == "4") // search by ISBN
                    {
                        criteria = "isbn";
                        Console.Write("Enter ISBN: ");
                        value = Console.ReadLine();
                    }
                    else // invalid option
                    {
                        Console.WriteLine("Invalid search option.");
                        continue;
                    }

                    var results = library.Search(criteria, value); // performs the search
                    foreach (var book in results)
                    {
                        book.DisplayDetails();
                    }
                }
                else if (choice == "4") // option to display all books
                {
                    library.DisplayBooks();
                }
                
                else if (choice == "5") // read a book
                {
                    Console.Write("Enter the title of the book you want to read: ");
                    string title = Console.ReadLine().Trim();
                    library.ReadBook(title);
                }
                
                else if (choice == "6") // option to exit the program
                {
                    auth.Logout();
                    Console.WriteLine("Exiting...");
                    return;
                }
                else // invalid option
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
        }
    }
}
