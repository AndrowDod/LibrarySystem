using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    class Member
    {
        public int Id { get; set; }
        public String Name { get; set; }
        public String Email { get; set; }
        public ICollection<Borrow> MemberBorrows { get; set; } = new HashSet<Borrow>();
    }
}
