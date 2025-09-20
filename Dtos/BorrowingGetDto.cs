using CrudEfResponse.Data.Entities;

namespace CrudEfResponse.Dtos;

public class BorrowingGetDto
{
    public int BorrowingId { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    
    public BorrowingGetDto(){}

    public BorrowingGetDto(Borrowing borrowing)
    {
        BorrowingId = borrowing.BorrowingId;
        BookId = borrowing.BookId;
        BorrowDate = borrowing.BorrowDate;
        DueDate = borrowing.DueDate;
        ReturnDate = borrowing.ReturnDate;
        UserId = borrowing.UserId;
    }
}