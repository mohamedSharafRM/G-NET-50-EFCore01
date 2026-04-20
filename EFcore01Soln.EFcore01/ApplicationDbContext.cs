using EFcore01Soln.EFcore01.Models;
using Microsoft.EntityFrameworkCore;

namespace EFcore01Soln.EFcore01;

// i can name it ReadMoreBooksDbContext or BookStoreContext either.

public class ApplicationDbContext : DbContext
{

    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost\\MSSQLSERVER01; Database=EFcoreAssignment01; Trusted_Connection=True; TrustServerCertificate=True;");
    }
}
