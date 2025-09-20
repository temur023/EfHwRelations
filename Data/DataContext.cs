using CrudEfResponse.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudEfResponse.Data;

public class DataContext:DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Borrowing> Borrowings { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DataContext(DbContextOptions<DataContext> options):base(options) { }
}