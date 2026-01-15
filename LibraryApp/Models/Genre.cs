
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Genre
    {
        [Key]
        public int GenreID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<BookGenre> BookGenres { get; set; }
    }
}
