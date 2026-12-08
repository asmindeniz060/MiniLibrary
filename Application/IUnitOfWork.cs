using MiniLibrary.Domain;   
namespace MiniLibrary.Application; 

public interface IUnitOfWork{
    IRepository<Author> Authors { get; }
    IRepository<Book> Books { get; }
    Task<int> SaveChangesAsync();
}