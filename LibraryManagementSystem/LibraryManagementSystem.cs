using System;
using System.Collections.Generic;
using System.Text;


namespace LibraryManagementSystem
    {
        // 1. Create an Enum for Book Status
        public enum BookStatus
        {
            Available,
            Issued,
            Reserved
        }

        // 2. Creainternate a Book Class
        public class Book
        {
            // Properties with Access Modifiers
            public int BookId { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public BookStatus Status { get; set; }

            // 3. Constructor
            public Book(int id, string title, string author)
            {
                BookId = id;
                Title = title;
                Author = author;
                // Default status should be Available
                Status = BookStatus.Available;
            }

            // 4. Methods

            // Issue Book Method
            public void IssueBook()
            {
                if (Status == BookStatus.Available)
                {
                    Status = BookStatus.Issued;
                    Console.WriteLine($"Success: '{Title}' has been ISSUED.");
                }
                else if (Status == BookStatus.Issued)
                {
                    Console.WriteLine($"Error: '{Title}' is already issued.");
                }
                else if (Status == BookStatus.Reserved)
                {
                    Console.WriteLine($"Error: '{Title}' is reserved for someone else.");
                }
            }

            // Return Book Method
            public void ReturnBook()
            {
                Status = BookStatus.Available;
                Console.WriteLine($"Success: '{Title}' has been RETURNED and is now Available.");
            }

            // Reserve Book Method
            public void ReserveBook()
            {
                if (Status == BookStatus.Available)
                {
                    Status = BookStatus.Reserved;
                    Console.WriteLine($"Success: '{Title}' has been RESERVED.");
                }
                else
                {
                    Console.WriteLine($"Failed: Cannot reserve '{Title}' because it is currently {Status}.");
                }
            }

            // Display Details Method
            public void DisplayBookDetails()
            {
                string message = "";

                // Meaningful message string depending on status
                switch (Status)
                {
                    case BookStatus.Available:
                        message = "Ready to be picked up.";
                        break;
                    case BookStatus.Issued:
                        message = "Currently with a member.";
                        break;
                    case BookStatus.Reserved:
                        message = "On hold for a member.";
                        break;
                }

                Console.WriteLine("------------------------------------------------");
                Console.WriteLine($"ID: {BookId} | Title: {Title} | Author: {Author}");
                Console.WriteLine($"Status: {Status} ({message})");
                Console.WriteLine("------------------------------------------------");
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                // 5. Main Program Requirements
                Console.Write("Enter the maximum number of books for the library: ");
                int size = int.Parse(Console.ReadLine());

                // Create Book Array
                Book[] library = new Book[size];
                int bookCount = 0; // To keep track of how many books are added

                bool running = true;

                // Loop for Menu
                while (running)
                {
                    Console.WriteLine("\n=== LIBRARY MENU ===");
                    Console.WriteLine("1. Add Book");
                    Console.WriteLine("2. Issue Book");
                    Console.WriteLine("3. Return Book");
                    Console.WriteLine("4. Reserve Book");
                    Console.WriteLine("5. View All Books");
                    Console.WriteLine("6. Search Book by Title");
                    Console.WriteLine("7. Exit");
                    Console.Write("Select an option: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1": // Add Book
                            if (bookCount < size)
                            {
                                Console.Write("Enter Book ID: ");
                                int id = int.Parse(Console.ReadLine());
                                Console.Write("Enter Title: ");
                                string title = Console.ReadLine();
                                Console.Write("Enter Author: ");
                                string author = Console.ReadLine();

                                // Create object and add to array
                                library[bookCount] = new Book(id, title, author);
                                bookCount++;
                                Console.WriteLine("Book added successfully!");
                            }
                            else
                            {
                                Console.WriteLine("Library is full!");
                            }
                            break;

                        case "2": // Issue Book
                            Book bookToIssue = FindBookById(library, bookCount);
                            if (bookToIssue != null)
                            {
                                bookToIssue.IssueBook();
                            }
                            break;

                        case "3": // Return Book
                            Book bookToReturn = FindBookById(library, bookCount);
                            if (bookToReturn != null)
                            {
                                bookToReturn.ReturnBook();
                            }
                            break;

                        case "4": // Reserve Book
                            Book bookToReserve = FindBookById(library, bookCount);
                            if (bookToReserve != null)
                            {
                                bookToReserve.ReserveBook();
                            }
                            break;

                        case "5": // View All Books
                            if (bookCount == 0)
                            {
                                Console.WriteLine("No books in library.");
                            }
                            else
                            {
                                for (int i = 0; i < bookCount; i++)
                                {
                                    library[i].DisplayBookDetails();
                                }
                            }
                            break;

                        case "6": // Search by Title
                            Console.Write("Enter Title to search: ");
                            string searchTitle = Console.ReadLine();
                            bool found = false;

                            for (int i = 0; i < bookCount; i++)
                            {
                                // String comparison (Case insensitive)
                                if (library[i].Title.ToLower() == searchTitle.ToLower())
                                {
                                    library[i].DisplayBookDetails();
                                    found = true;
                                }
                            }

                            if (!found) Console.WriteLine("Book not found.");
                            break;

                        case "7": // Exit
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid option. Try again.");
                            break;
                    }
                }
            }

            // Helper method to find a book object in the array by ID
            // This avoids writing the same loop code inside Issue, Return, and Reserve cases
            static Book FindBookById(Book[] books, int count)
            {
                Console.Write("Enter Book ID: ");
                int id = int.Parse(Console.ReadLine());

                for (int i = 0; i < count; i++)
                {
                    if (books[i].BookId == id)
                    {
                        return books[i];
                    }
                }
                Console.WriteLine("Book with this ID not found.");
                return null;
            }
        }
    }


