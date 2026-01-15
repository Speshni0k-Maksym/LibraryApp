
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Book
    {
        [Key]
        public int BookID { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int? PublicationYear { get; set; }
        public int? Pages { get; set; }
        public decimal? Price { get; set; }
        public int? PublisherID { get; set; }
        public int CopiesAvailable { get; set; }
        public string Language { get; set; }

        public Publisher Publisher { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; }
        public ICollection<BookGenre> BookGenres { get; set; }
        public ICollection<BookLoan> BookLoans { get; set; }
    }
}
