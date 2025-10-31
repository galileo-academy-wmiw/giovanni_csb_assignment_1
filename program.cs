using System;

namespace bibliotheeksysteem
{
    static class Program
    {
        static void Main()
        {
            // Initialize library
            Library library = new Library();

            // Start the UI
            UserInterface ui = new UserInterface();
            ui.Run();
   

        }
    }
}
