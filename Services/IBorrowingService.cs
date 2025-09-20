using CrudEfResponse.Dtos;

namespace CrudEfResponse.Services;

public interface IBorrowingService
{
    List<BorrowingGetDto> GetAll();
    BorrowingGetDto GetById(int id);
    BorrowingGetDto Add(BorrowingCreateDto borrowing);
    BorrowingGetDto Update(BorrowingCreateDto borrowing);
    bool Delete(int id);
}