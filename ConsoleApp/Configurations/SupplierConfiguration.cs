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
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasKey(s => s.SupplierId);

            builder.Property(s => s.SupplierName)
                   .IsRequired()
                   .HasMaxLength(120);

            builder.Property(s => s.SupplierAddress)
                   .HasMaxLength(200);

            builder.HasMany(s => s.SuppliedCopies)
                   .WithOne(t => t.Supplier)
                   .HasForeignKey(t => t.SupplierId);
            builder.HasMany(s => s.SuppliedCopies)
                   .WithOne(t => t.Supplier)
                   .HasForeignKey(t => t.SupplierId);

        }
    }
}
