namespace MiniLibrary.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MiniLibrary.Application;
using MiniLibrary.Domain;

public class UnitOfWork(LibraryDbContext ctx) : IUnitOfWork
{
    public IRepository<Author> Authors { get; } = new Repository<Author>(ctx);
    public IRepository<Book> Books { get; } = new Repository<Book>(ctx);
    public Task<int> SaveChangesAsync() => ctx.SaveChangesAsync();
}