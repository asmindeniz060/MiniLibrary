using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MiniLibrary.Application;

namespace MiniLibrary.Infrastructure;

public class Repository<T>(LibraryDbContext ctx) : IRepository<T> where T : class
{
    public async Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = ctx.Set<T>();
        foreach (var include in includes)
            query = query.Include(include);
        return await query.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id) => await ctx.Set<T>().FindAsync(id);
    public async Task AddAsync(T e) => await ctx.Set<T>().AddAsync(e);
    public void Delete(T e) => ctx.Set<T>().Remove(e);
}