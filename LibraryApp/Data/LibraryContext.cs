using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class LibraryContext : DbContext
{
    public DbSet<Author> Authors { get; set; }
    public DbSet<Publisher> Publishers { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Reader> Readers { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<BookLoan> BookLoans { get; set; }
    public DbSet<BookAuthor> BookAuthors { get; set; }
    public DbSet<BookGenre> BookGenres { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LibraryApp;Integrated Security=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookAuthor>()
            .HasKey(ba => new { ba.BookID, ba.AuthorID });

        modelBuilder.Entity<BookGenre>()
            .HasKey(bg => new { bg.BookID, bg.GenreID });

        modelBuilder.Entity<Book>()
            .Property(b => b.CopiesAvailable)
            .HasDefaultValue(1);

        modelBuilder.Entity<Book>()
            .Property(b => b.Language)
            .HasDefaultValue("Ukrainian");

        modelBuilder.Entity<Reader>()
            .Property(r => r.RegistrationDate)
            .HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<Reader>()
            .Property(r => r.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<BookLoan>()
            .Property(bl => bl.LoanDate)
            .HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<BookLoan>()
            .Property(bl => bl.LateFee)
            .HasDefaultValue(0);

        modelBuilder.Entity<Publisher>()
            .HasIndex(p => p.Name)
            .IsUnique();

        modelBuilder.Entity<Book>()
            .HasIndex(b => b.ISBN)
            .IsUnique();

        modelBuilder.Entity<Reader>()
            .HasIndex(r => r.Email)
            .IsUnique();

        modelBuilder.Entity<Genre>()
            .HasIndex(g => g.Name)
            .IsUnique();
    }
}