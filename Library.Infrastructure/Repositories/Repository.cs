using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly LibraryContext _context;
    private readonly DbSet<T> _set;

    public Repository(LibraryContext context)
    {
        _context = context;
        _set = _context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id)
        => await _set.FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _set.AsNoTracking().ToListAsync();

    public async Task AddAsync(T entity)
        => await _set.AddAsync(entity);

    public Task Update(T entity)
    {
        _set.Update(entity);
        return Task.CompletedTask;
    }

    public Task Delete(T entity)
    {
        _set.Remove(entity);
        return Task.CompletedTask;
    }
}
