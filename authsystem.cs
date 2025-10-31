using System;
using System.Collections.Generic;
using System.Linq;

namespace bibliotheeksysteem
{
    public class AuthSystem
    {
        private readonly List<User> users;
        private User loggedInUser;

        public AuthSystem()
        {
            users = new List<User>
            {
                new User("admin", "admin123", true), // administrator
                new User("guest", "", false)         // guest has no password
            };

            // default is guest
            loggedInUser = users.First(u => u.Username == "guest");
        }

        public bool LoginAsAdmin()
        {
            Console.Write("Enter admin username: ");
            string username = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Enter admin password: ");
            string password = Console.ReadLine()?.Trim() ?? "";

            var admin = users.FirstOrDefault(u => u.IsAdmin && u.Validate(username, password));
            if (admin != null)
            {
                loggedInUser = admin;
                Console.WriteLine("Administrator login successful.");
                return true;
            }

            Console.WriteLine("Invalid administrator credentials. Continuing as guest.");
            return false;
        }

        public bool IsAdmin() => loggedInUser.IsAdmin;

        public void Logout()
        {
            Console.WriteLine($"{loggedInUser.Username} logged out.");
            loggedInUser = users.First(u => u.Username == "guest");
        }
    }
}