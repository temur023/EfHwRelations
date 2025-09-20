using CrudEfResponse.Data.Entities;

namespace CrudEfResponse.Dtos;

public class BookGetDto
{
    public int BookId { get; set; }
    public string BookName { get; set; }
    public string Author { get; set; }
    public int PublishedYear { get; set; }
    public int TotalCopies { get; set; }
    
    public BookGetDto(){}

    public BookGetDto(Book book)
    {
        BookId = book.BookId;
        BookName = book.BookName;
        Author = book.Author;
        PublishedYear = book.PublishedYear;
        TotalCopies = book.TotalCopies;
    }
}