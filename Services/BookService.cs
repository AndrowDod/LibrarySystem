using LibrarySystem.Data.Context;
using LibrarySystem.Helper;
using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    class BookService
    {

        public static String AddBook( LibrarySystemDbContext dbContext)
        {
            try
            {
                // Get all data form user 
                string title = HelperFunctions.ValidateString("Enter The book title :");
                DateOnly PublishDate = HelperFunctions.ValidateDate("Enter the PublishDate : ");
                decimal Price = HelperFunctions.ValidateDecimal("Enter the book price : ");
                int authorId = HelperFunctions.ValidateInt("Enter the authorId : ");

                // make opject of book with this data 
                Book book = new Book
                {
                    Title = title,
                    PublishDate = PublishDate,
                    Price = Price,
                    AuthorId = authorId,
                    Borrowed = false // Default value for new books
                };

                // add this book in database
                dbContext.Books.Add(book);
                dbContext.SaveChanges();

                return "The book has been added successfully "; 
            }
            catch (Exception E)
            {
                return "There is error , Not added";
                throw E;
            }
        }

        public static void RemoveBook( LibrarySystemDbContext dbContext)
        {
            //Get book id and check if is valid  
            int bookId = HelperFunctions.ValidateInt("Enter the book Id : ");

            var book = from b in dbContext.Books
                       where b.Id == bookId
                       select b;
            // If the book exists, remove it
            if (book.Any())
                dbContext.Books.Remove(book.First());

            dbContext.SaveChanges();
        }

        public static List<Book> GetAllBooks(LibrarySystemDbContext dbContext)
        {
            return dbContext.Books.ToList();
        }

        public static string GetBookDetails(LibrarySystemDbContext dbContext)
        {
            //Get book id and check if is valid  
            int bookId = HelperFunctions.ValidateInt("Enter the book Id : ");

            return (from b in dbContext.Books
                    join a in dbContext.Authors
                    on b.AuthorId equals a.Id
                    where b.Id == bookId
                    select

                    $"Title: {b.Title}, Author: {a.Name}, Publish Date: {b.PublishDate}, Price: {b.Price:C}"
                    ).FirstOrDefault() ?? "Book not found.";
        }

    }
    
}
