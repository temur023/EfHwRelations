using CrudEfResponse.Data;
using CrudEfResponse.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CrudEfResponse.Services;

public class BookService(DataContext context):IBookService
{
    public List<BookGetDto> GetAll()
    {
        var books = context.Books.Select(b => new BookGetDto(b)).ToList();
        return books;
    }

    public BookGetDto GetById(int id)
    {
        var book = context.Books.Find(id);
        if (book == null) throw new Exception("Book is not found!");
        return new BookGetDto(book);
    }

    public BookGetDto Add(BookCreateDto book)
    {
        var entity = book.ConvertToBook();
        context.Books.Add(entity);
        context.SaveChanges();

        return new BookGetDto()
        {
            Author = entity.Author,
            BookId = book.BookId,
            BookName = book.BookName,
            PublishedYear = book.PublishedYear,
            TotalCopies = book.TotalCopies
        };
    }

    public BookGetDto Update(BookCreateDto book)
    {
        var existing = context.Books.Find(book.BookId);
        if (existing == null) throw new Exception("Book not found");
        existing.Author = book.Author;
        existing.BookName = book.BookName;
        existing.PublishedYear = book.PublishedYear;
        existing.TotalCopies = book.TotalCopies;

        context.SaveChanges();

        return new BookGetDto(existing);
    }

    public bool Delete(int id)
    {
        var existing = context.Books.Find(id);
        if (existing == null) throw new Exception("Book not found");
        context.Books.Remove(existing);
        context.SaveChanges();
        return true;
    }
}