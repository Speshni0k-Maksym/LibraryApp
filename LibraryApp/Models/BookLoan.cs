
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class BookLoan
    {
        [Key]
        public int LoanID { get; set; }
        public int BookID { get; set; }
        public int ReaderID { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal LateFee { get; set; }

        public Book Book { get; set; }
        public Reader Reader { get; set; }
    }
}
