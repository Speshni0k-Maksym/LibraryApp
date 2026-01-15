
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class BookGenre
    {
        [Key]
        public int BookID { get; set; }
        [Key]
        public int GenreID { get; set; }

        public Book Book { get; set; }
        public Genre Genre { get; set; }
    }
}
