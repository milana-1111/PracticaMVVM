using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HomeLibrary.Models;
using Microsoft.EntityFrameworkCore;


namespace PZ14.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()  
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)   
        {
        }

        public DbSet<Book> Books { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(DatabaseSettings.ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(book => book.Id);
                entity.Property(book => book.Title).IsRequired().HasMaxLength(200);
                entity.Property(book => book.Author).IsRequired().HasMaxLength(150);
            });
        }
    }
}