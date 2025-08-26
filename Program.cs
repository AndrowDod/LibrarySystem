using LibrarySystem.Data.Context;
using LibrarySystem.Helper;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using LibrarySystemDbContext dbContext = new LibrarySystemDbContext();
            bool exit = false;

            Console.WriteLine("==========   Welcome in Library   ==========");

            do
            {
                Console.WriteLine();
                Console.WriteLine(" 1- Add Book");
                Console.WriteLine(" 2- Add Member");
                Console.WriteLine(" 3- Remove Member");
                Console.WriteLine(" 4- Borrow Book");
                Console.WriteLine(" 5- Return Book");
                Console.WriteLine(" 6- Display All Books");
                Console.WriteLine(" 7- Display All Member Borrows");

                int option = 0;
                bool Flag;

                // valedate the option input
                do
                {
                    Console.WriteLine();
                    Console.Write("Enter your Option (1-7): ");
                    Flag = int.TryParse(Console.ReadLine(), out option);

                    if (!Flag || option < 1 || option > 7)
                        Console.WriteLine("Invalid Option, Please try again.");
                    

                } while (!Flag || option < 1 || option > 7);

                // Execute the selected option
                switch (option)
                {
                    case 1:
                        Console.WriteLine(BookService.AddBook(dbContext));
                        break;

                    case 2:
                        Console.WriteLine(MemberService.AddMember(dbContext));
                        break;

                    case 3:
                        Console.WriteLine(MemberService.RemoveMember(dbContext));
                        break;

                    case 4:
                        Console.WriteLine(BorrowService.BorrowBook(dbContext));
                        break;

                    case 5:
                        Console.WriteLine(BorrowService.ReturnBook(dbContext));
                        break;

                    case 6:
                        foreach (var book in BookService.GetAllBooks(dbContext))
                            Console.WriteLine(book.Title);
                        break;

                    case 7:
                        foreach (var member in MemberService.GetMemberBorrows(dbContext))
                            Console.WriteLine(member);
                        break;
                }

                Console.WriteLine();

                // Ask if the user wants to do another option
                exit = HelperFunctions.ValidateString("Do you want to do another option ( y / n ) : ").ToLower() == "y";

            } while (exit);

            // Exit message
            Console.WriteLine("Exiting... Goodbye!");
        }
    }
}
