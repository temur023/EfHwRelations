using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrudEfResponse.Data.Entities;

public class Borrowing
{
    [Key] public int BorrowingId { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    [ForeignKey(nameof(BookId))]
    public Book Book { get; set; }
    [ForeignKey(nameof(UserId))]
    public User User { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}