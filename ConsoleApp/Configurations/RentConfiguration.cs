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
    public class RentConfiguration:IEntityTypeConfiguration<Rent>
    {
        public void Configure(EntityTypeBuilder<Rent> builder)
        {
            builder.HasKey(r => r.RentId);

            builder.Property(r => r.RentedDate)
                   .IsRequired();

            builder.Property(r => r.Charge)
                   .HasColumnType("decimal(10,2)");

            builder.HasOne(r => r.Member)
                   .WithMany(m => m.Rents)
                   .HasForeignKey(r => r.MemberId);

            builder.HasOne(r => r.TapeDVD)
                   .WithMany(t => t.Rents)
                   .HasForeignKey(r => r.CopyId);
            builder.HasOne(r => r.Member)
                   .WithMany(m => m.Rents)
                   .HasForeignKey(r => r.MemberId);

            builder.HasOne(r => r.TapeDVD)
                   .WithMany(t => t.Rents)
                   .HasForeignKey(r => r.CopyId);

        }
    }
}
