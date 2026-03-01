using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace LibraryApp.Data
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Используем локальную БД SQLite
            optionsBuilder.UseSqlite("Data Source=library.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Настройка сущности Book ---
            modelBuilder.Entity<Book>().HasKey(b => b.Id); // Первичный ключ
            modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(200); // Обязательное поле и длина
            modelBuilder.Entity<Book>().Property(b => b.ISBN).HasMaxLength(20);

            // Связь: Книга - Автор (Один ко многим) с каскадным удалением
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь: Книга - Жанр (Один ко многим) с каскадным удалением
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Genre)
                .WithMany(g => g.Books)
                .HasForeignKey(b => b.GenreId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Настройка сущности Author ---
            modelBuilder.Entity<Author>().HasKey(a => a.Id);
            modelBuilder.Entity<Author>().Property(a => a.FirstName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Author>().Property(a => a.LastName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Author>().Property(a => a.Country).HasMaxLength(100);

            // --- Настройка сущности Genre ---
            modelBuilder.Entity<Genre>().HasKey(g => g.Id);
            modelBuilder.Entity<Genre>().Property(g => g.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Genre>().Property(g => g.Description).HasMaxLength(500);
        }
    }
}