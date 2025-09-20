using CrudEfResponse.Data.Entities;

namespace CrudEfResponse.Dtos;

public class BookCreateDto
{
    public int BookId { get; set; }
    public string BookName { get; set; }
    public string Author { get; set; }
    public int PublishedYear { get; set; }
    public int TotalCopies { get; set; }

    public Book ConvertToBook()
    {
        return new Book()
        {
            BookId = this.BookId,
            Author = this.Author,
            BookName = this.BookName,
            PublishedYear = this.PublishedYear,
            TotalCopies = this.TotalCopies
        };
    }
}