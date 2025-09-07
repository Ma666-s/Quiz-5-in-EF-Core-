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
    public class MovieConfiguration:IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.HasKey(m => m.MovieId);

            builder.Property(m => m.Title)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(m => m.Rating)
                   .HasMaxLength(10);

            builder.HasMany(m => m.Copies)
                   .WithOne(c => c.Movie)
                   .HasForeignKey(c => c.MovieId);
            builder.HasMany(m => m.Copies)
                   .WithOne(c => c.Movie)
                   .HasForeignKey(c => c.MovieId);

        }
    }
}
