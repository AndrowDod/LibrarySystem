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
    class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.ToTable("Members");

            builder.HasKey(M => M.Id);

            builder.HasIndex(M => M.Email).IsUnique();

            builder.Property(M => M.Id)
                .IsRequired()
                .UseIdentityColumn(1, 1);

            builder.Property(M => M.Name)
                .IsRequired();
                

            builder.Property(M => M.Email)
                .IsRequired();


        }
    }
}
