using Library.Infrastructure.Data;

namespace Library.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryContext _context;

    public UnitOfWork(LibraryContext context) => _context = context;

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
