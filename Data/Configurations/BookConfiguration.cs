using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Data.Configurations
{
    class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");

            builder.HasKey(B => B.Id);

            builder.Property(B => B.Id)
                .IsRequired()
                .UseIdentityColumn(1, 1);

            builder.Property(B => B.Title)
                .IsRequired();

            builder.Property(B => B.PublishDate)
                .IsRequired();

            builder.Property(B => B.Price)
                .IsRequired()
                .HasColumnType("decimal(18,3)");
        }
    }
}
