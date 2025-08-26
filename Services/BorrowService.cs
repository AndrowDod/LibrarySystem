using LibrarySystem.Data.Context;
using LibrarySystem.Helper;
using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    class BorrowService
    {
        public static String BorrowBook(LibrarySystemDbContext BorrowDbContext)
        {
            try
            {
                int bookId = HelperFunctions.ValidateInt("Enter Book Id to Borrow : ");
                int memberId = HelperFunctions.ValidateInt("Enter Member Id to Borrow Book : ");

                var book = BorrowDbContext.Books.FirstOrDefault(b => b.Id == bookId);

                if (!book?.Borrowed ?? true)
                {
                    Borrow borrow = new Borrow
                    {
                        BookId = bookId,
                        MemberId = memberId,
                        BorrowDate = DateOnly.FromDateTime(DateTime.Now),
                        ReturnDate = DateOnly.FromDateTime(DateTime.Now.AddDays(7))
                    };
                    BorrowDbContext.Borrows.Add(borrow);

                    // Mark the book as borrowed
                    book.Borrowed = true;

                    BorrowDbContext.SaveChanges();
                }
                    return "Book Borrow done Successfully";

            }
            catch (Exception)
            {

                return "There is Error, Book Borrow Failed";
                throw;
            } 
        }
        
        public static void RemoveBorrowBook(int borrowId, LibrarySystemDbContext BorrowDbContext)
        {
            var borrow = from b in BorrowDbContext.Borrows
                         where b.Id == borrowId
                         select b;
            // If the borrow record exists, remove it
            if (borrow.Any())
                BorrowDbContext.Borrows.Remove(borrow.First());
            BorrowDbContext.SaveChanges();
        }

        public static List<Borrow> GetAllBorrows(LibrarySystemDbContext BorrowDbContext)
        {
            return BorrowDbContext.Borrows.ToList();
        }

        public static String ReturnBook( LibrarySystemDbContext BorrowDbContext)
        {
            try
            {
                int bookId = HelperFunctions.ValidateInt("Enter Book Id to Return : ");

                // Find the book by Id
                var book = from b in BorrowDbContext.Books
                           where b.Id == bookId
                           select b;

                // If the book exists, Mark it Returned
                if (book.Any())
                    book.First().Borrowed = false;
                BorrowDbContext.SaveChanges();


                return "Book Returned Successfully";
            }
            catch (Exception)
            {
                return "There is an error, Book Return Failed";
                throw;
            }
        }

    }
}
