using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    class Author
    {
        public int Id { get; set; }
        public String Name { get; set; }
        public DateOnly? BirthDate  { get; set; }
        public ICollection<Book> Books { get; set; } = new HashSet<Book>();
    }
}
