using ConsoleApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Configurations
{
    public class MemberConfiguration:IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.HasKey(m => m.MemberId);

            builder.Property(m => m.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(m => m.Address)
                   .HasMaxLength(200);

            builder.HasMany(m => m.Rents)
                   .WithOne(r => r.Member)
                   .HasForeignKey(r => r.MemberId);
            builder.HasMany(m => m.Rents)
                   .WithOne(r => r.Member)
                   .HasForeignKey(r => r.MemberId);

        }
    }
}
