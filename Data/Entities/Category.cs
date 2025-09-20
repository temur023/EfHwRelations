using System.ComponentModel.DataAnnotations;

namespace CrudEfResponse.Data.Entities;

public class Category
{ 
    [Key]
    public int Id { get; set; } 
    [MaxLength(20)]
    public string CategoryName { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}