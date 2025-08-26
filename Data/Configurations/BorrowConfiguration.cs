using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Data.Configurations
{
    internal class BorrowConfiguration : IEntityTypeConfiguration<Borrow>
    {
        public void Configure(EntityTypeBuilder<Borrow> builder)
        {

            builder
                .HasKey(B => B.Id);

            builder
                .Property(B => B.Id)
                .IsRequired()
                .UseIdentityColumn(1, 1);

            builder
                .HasOne(B => B.Book)
                .WithMany(book => book.BookBorrows)
                .HasForeignKey(B => B.BookId);

            builder
                .HasOne(B => B.Member)
                .WithMany(member => member.MemberBorrows)
                .HasForeignKey(B => B.MemberId);


        }
    }
}
