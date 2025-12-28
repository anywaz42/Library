using Library.Infrastructure.Repositories;

namespace Library.Infrastructure.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class
{
    private readonly IRepository<T> _repository;

    // Важливо: Save робиться через Unit of Work/DbContext.
    // Щоб не ускладнювати, додамо IUnitOfWork з SaveChangesAsync.
    private readonly IUnitOfWork _uow;

    public CrudServiceAsync(IRepository<T> repository, IUnitOfWork uow)
    {
        _repository = repository;
        _uow = uow;
    }

    public async Task<bool> CreateAsync(T element)
    {
        await _repository.AddAsync(element);
        return true;
    }

    public async Task<T?> ReadAsync(Guid id)
        => await _repository.GetByIdAsync(id);

    public async Task<IEnumerable<T>> ReadAllAsync()
        => await _repository.GetAllAsync();

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        var all = await _repository.GetAllAsync();
        return all.Skip((page - 1) * amount).Take(amount);
    }

    public async Task<bool> UpdateAsync(T element)
    {
        await _repository.Update(element);
        return true;
    }

    public async Task<bool> RemoveAsync(T element)
    {
        await _repository.Delete(element);
        return true;
    }

    public async Task<bool> SaveAsync()
        => (await _uow.SaveChangesAsync()) > 0;
}
