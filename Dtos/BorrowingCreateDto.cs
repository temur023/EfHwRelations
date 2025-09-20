using CrudEfResponse.Data.Entities;

namespace CrudEfResponse.Dtos;

public class BorrowingCreateDto
{ 
    public int BorrowingId { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public Borrowing ConverToBorrowing()
    {
        return new Borrowing()
        {
            BorrowingId = this.BorrowingId,
            BookId = this.BookId,
            BorrowDate = this.BorrowDate,
            DueDate = this.DueDate,
            ReturnDate = this.ReturnDate,
            UserId = this.UserId
        };
    }
}