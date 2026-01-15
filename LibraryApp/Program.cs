using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            using var context = new LibraryContext();

            await context.Database.EnsureCreatedAsync();
            Console.WriteLine("Database created successfully!");

            var availableBooks = await context.Books
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Where(b => b.CopiesAvailable > 0)
                .ToListAsync();

            Console.WriteLine("Available Books:");
            foreach (var book in availableBooks)
            {
                var authors = string.Join(", ",
                    book.BookAuthors.Select(ba => $"{ba.Author.FirstName} {ba.Author.LastName}"));

                Console.WriteLine($"{book.Title} ({book.ISBN}) by {authors} - Available: {book.CopiesAvailable}");
            }
        }
    }
}