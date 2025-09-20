using CrudEfResponse.Data.Entities;

namespace CrudEfResponse.Dtos;

public class CategoryCreateDto
{
    public int Id { get; set; } 
    public string CategoryName { get; set; }
    public ICollection<BookCreateDto> Books { get; set; } = new List<BookCreateDto>();

    public Category ConvertToCategory()
    {
        return new Category()
        {
            Id = this.Id,
            CategoryName = this.CategoryName,
            Books = this.Books.Select(b => b.ConvertToBook()).ToList()
        };
    }
}