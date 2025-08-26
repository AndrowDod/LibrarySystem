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
    class MemberService
    {
        public static String AddMember(LibrarySystemDbContext memberDbContext)
        {
            try
            {
                // Get all data from user and validate it 
                string Name = HelperFunctions.ValidateString("Enter the name of member : ");
                string Email = HelperFunctions.ValidateString("Enter the Email of member : ");


                Member member = new Member
                {
                    Name = Name,
                    Email = Email
                };
                memberDbContext.Members.Add(member);
                memberDbContext.SaveChanges();
                return "The book has been added successfully ";
            }
            catch (Exception)
            {
                return "There is error , Not added";
                throw;
            }
        }

        public static String RemoveMember( LibrarySystemDbContext dbContext)
        {
            try
            {
                int memberId = HelperFunctions.ValidateInt("Enter member id : ");

                var member = from m in dbContext.Members
                             where m.Id == memberId
                             select m;
                // If the book exists, remove it
                if (member.Any())
                    dbContext.Members.Remove(member.First());
                dbContext.SaveChanges();
                return "Removed successfully ";
            }
            catch (Exception)
            {
                return "there is Error, Not Removed";

                throw;
            }        
        }

        public static List<Member> GetAllMembers(LibrarySystemDbContext dbContext)
        {
            return dbContext.Members.ToList();
        }

        public static List<String> GetMemberBorrows( LibrarySystemDbContext dbContext)
        {
            String memberName = HelperFunctions.ValidateString("Enter member name : ");

            return (from m in dbContext.Members
                   join bw in dbContext.Borrows
                      on m.Id equals bw.MemberId
                   join b in dbContext.Books
                      on bw.BookId equals b.Id
                   where m.Name == memberName
                   select $"borrow id : {bw.Id} , book name : {b.Title} , borrow Date : {bw.BorrowDate} , Return date : {bw.ReturnDate}" ?? "Member not Found").ToList() ;
                         


        }
    }
}
