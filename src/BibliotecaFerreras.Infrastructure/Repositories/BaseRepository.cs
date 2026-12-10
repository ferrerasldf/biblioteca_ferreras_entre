using BibliotecaFerreras.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFerreras.Infrastructure.Repositories;

/// <summary>
/// Implementación genérica de IBaseRepository sobre EF Core.
/// Todo pasa por el ORM: no hay concatenación de cadenas, así que no hay
/// por dónde colarse un SQL Injection.
/// </summary>
public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly DbContext _context;
    protected readonly DbSet<T> _dbSet;

    public BaseRepository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id) =>
        await _dbSet.FindAsync(id);

    public virtual async Task<IReadOnlyList<T>> GetAllAsync() =>
        await _dbSet.AsNoTracking().ToListAsync();

    public virtual async Task AddAsync(T entity) =>
        await _dbSet.AddAsync(entity);

    // Update solo marca la entidad como modificada; el guardado lo hace SaveChangesAsync.
    public virtual void Update(T entity) => _dbSet.Update(entity);

    Task IBaseRepository<T>.UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }

    public virtual void Delete(T entity) => _dbSet.Remove(entity);

    Task IBaseRepository<T>.DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    // Se resuelve con FindAsync para no depender del nombre de la clave en cada
    // entidad (AutorId, LibroId, PrestamoId...).
    public virtual async Task<bool> ExistsAsync(int id) =>
        await _dbSet.FindAsync(id) is not null;

    public virtual async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}
