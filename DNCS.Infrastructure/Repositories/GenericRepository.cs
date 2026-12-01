using DNCS.Application.Interfaces.Repositories;
using DNCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DNCS.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
    }

    public void Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public async Task<IReadOnlyList<T>> ListAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public void Update(T entity)
    {
        // FIX: this used to call _context.Remove(entity) -- "Update" was deleting rows!
        _context.Set<T>().Update(entity);
    }
}
