
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class BookAuthor
    {
        [Key]
        public int BookID { get; set; }
        [Key]
        public int AuthorID { get; set; }

        public Book Book { get; set; }
        public Author Author { get; set; }
    }
}
