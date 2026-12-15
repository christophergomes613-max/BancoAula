using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync(CancellationToken ct = default);
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
    Task SaveAsync(CancellationToken ct = default);
}

public class Repository<T>(BancoContext context) : IRepository<T> where T : class
{
    private readonly DbSet<T> _set = context.Set<T>();
    public Task<List<T>> GetAllAsync(CancellationToken ct = default) => _set.AsNoTracking().ToListAsync(ct);
    public Task<T?> GetByIdAsync(int id, CancellationToken ct = default) => _set.FindAsync([id], ct).AsTask();
    public Task AddAsync(T entity, CancellationToken ct = default) => _set.AddAsync(entity, ct).AsTask();
    public void Update(T entity) => _set.Update(entity);
    public void Remove(T entity) => _set.Remove(entity);
    public Task SaveAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
