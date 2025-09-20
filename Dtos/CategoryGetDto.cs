using CrudEfResponse.Data.Entities;

namespace CrudEfResponse.Dtos;

public class CategoryGetDto
{
    public int Id { get; set; } 
    public string CategoryName { get; set; }
    public ICollection<BookGetDto> Books { get; set; } = new List<BookGetDto>();

    public CategoryGetDto() { }

    public CategoryGetDto(Category category)
    {
        Id = category.Id;
        CategoryName = category.CategoryName;
        Books = category.Books.Select(b=>new BookGetDto(b)).ToList();
    }
}