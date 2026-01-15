
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Publisher
    {
        [Key]
        public int PublisherID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public ICollection<Book> Books { get; set; }
    }
}
