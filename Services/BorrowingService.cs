using CrudEfResponse.Data;
using CrudEfResponse.Dtos;

namespace CrudEfResponse.Services;

public class BorrowingService(DataContext context):IBorrowingService
{
    public List<BorrowingGetDto> GetAll()
    {
        var borrowings = context.Borrowings.Select(b => new BorrowingGetDto(b)).ToList();
        return borrowings;
    }

    public BorrowingGetDto GetById(int id)
    {
        var exist = context.Borrowings.Find(id);
        if (exist == null) throw new Exception("No Borrowing found!");
        return new BorrowingGetDto(exist);
    }

    public BorrowingGetDto Add(BorrowingCreateDto borrowing)
    {
        var entity = borrowing.ConverToBorrowing();
        context.Borrowings.Add(entity);
        context.SaveChanges();
        return new BorrowingGetDto()
        {
            BorrowingId = entity.BorrowingId,
            BookId = borrowing.BookId,
            UserId = borrowing.UserId,
            BorrowDate = borrowing.BorrowDate,
            DueDate = borrowing.DueDate,
            ReturnDate = borrowing.ReturnDate
        };
    }

    public BorrowingGetDto Update(BorrowingCreateDto borrowing)
    {
        var exist = context.Borrowings.Find(borrowing.BorrowingId);
        if (exist == null) throw new Exception("No Borrowing found!");

        exist.BorrowingId = borrowing.BorrowingId;
        exist.BookId = borrowing.BookId;
        exist.UserId = borrowing.UserId;
        exist.BorrowDate = borrowing.BorrowDate;
        exist.DueDate = borrowing.DueDate;
        exist.ReturnDate = borrowing.ReturnDate;

        context.SaveChanges();
        return new BorrowingGetDto(exist);
    }

    public bool Delete(int id)
    {
        var exist = context.Borrowings.Find(id);
        if (exist == null) throw new Exception("No Borrowing found!");
        context.Borrowings.Remove(exist);
        context.SaveChanges();
        return true;
    }
}