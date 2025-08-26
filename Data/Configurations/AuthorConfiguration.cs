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
    class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable("Authors");

            builder.HasKey(A => A.Id);

            builder.Property(A => A.Id)
                .IsRequired()
                .UseIdentityColumn(1, 1);

            builder.Property(A => A.Name)
                .IsRequired();

            builder.Property(A => A.BirthDate)
                .IsRequired(false);
        }
    }
}
