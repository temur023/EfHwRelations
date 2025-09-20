using CrudEfResponse.Dtos;

namespace CrudEfResponse.Services;

public interface IBookService
{
    List<BookGetDto> GetAll();
    BookGetDto GetById(int id);
    BookGetDto Add(BookCreateDto book);
    BookGetDto Update(BookCreateDto book);
    bool Delete(int id);
}