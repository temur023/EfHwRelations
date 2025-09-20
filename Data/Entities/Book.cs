using System.ComponentModel.DataAnnotations;

namespace CrudEfResponse.Data.Entities;

public class Book
{
    [Key] public int BookId { get; set; }
    [MaxLength(30)] public string BookName { get; set; }
    [MaxLength(40)] public string Author { get; set; }
    public int PublishedYear { get; set; }
    public int TotalCopies { get; set; }
}