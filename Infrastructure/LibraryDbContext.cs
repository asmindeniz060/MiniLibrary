namespace MiniLibrary.Infrastructure;
using MiniLibrary.Domain;
using Microsoft.EntityFrameworkCore;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> o):
DbContext(o)
{
      public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
}