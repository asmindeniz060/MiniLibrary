using System.Linq.Expressions;

namespace MiniLibrary.Application;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Delete(T entity);
}