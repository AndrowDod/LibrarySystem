using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    class Book
    {
        public int Id { get; set; }
        public String Title { get; set; }
        public DateOnly PublishDate { get; set; }
        public decimal Price { get; set; }
        public Boolean Borrowed { get; set; }
        // Author Navigation proprty
        public int AuthorId { get; set; }
        public Author Author { get; set; }

        // Borrow Navigation proprty

        public ICollection<Borrow> BookBorrows { get; set; } = new HashSet<Borrow>();


    }
}
