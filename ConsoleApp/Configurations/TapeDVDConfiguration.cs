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
    public class TapeDVDConfiguration:IEntityTypeConfiguration<TapeDVD>
    {
        public void Configure(EntityTypeBuilder<TapeDVD> builder)
        {
            builder.HasKey(t => t.CopyId);

            builder.Property(t => t.PurchasedPrice)
                   .HasColumnType("decimal(10,2)");

            builder.Property(t => t.PurchaseDate)
                   .IsRequired();

            builder.HasOne(t => t.Movie)
                   .WithMany(m => m.Copies)
                   .HasForeignKey(t => t.MovieId);

            builder.HasOne(t => t.Supplier)
                   .WithMany(s => s.SuppliedCopies)
                   .HasForeignKey(t => t.SupplierId);

            builder.HasMany(t => t.Rents)
                   .WithOne(r => r.TapeDVD)
                   .HasForeignKey(r => r.CopyId);
            builder.HasOne(t => t.Movie)
                   .WithMany(m => m.Copies)
                   .HasForeignKey(t => t.MovieId);

            builder.HasOne(t => t.Supplier)
                   .WithMany(s => s.SuppliedCopies)
                   .HasForeignKey(t => t.SupplierId);

            builder.HasMany(t => t.Rents)
                   .WithOne(r => r.TapeDVD)
                   .HasForeignKey(r => r.CopyId);

        }
    }
}
