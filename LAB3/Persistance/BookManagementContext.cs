using Microsoft.EntityFrameworkCore;

namespace LAB3.Persistance;

public class BookManagementContext (DbContextOptions<BookManagementContext> options) : DbContext(options)
{
        public DbSet<Book> Books { get; set; }
}