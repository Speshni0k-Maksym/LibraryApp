
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Reader
    {
        [Key]
        public int ReaderID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public ICollection<BookLoan> BookLoans { get; set; }
    }
}
