namespace Library.Infrastructure.Repositories;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}
