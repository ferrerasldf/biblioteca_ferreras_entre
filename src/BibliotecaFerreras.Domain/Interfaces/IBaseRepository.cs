namespace BibliotecaFerreras.Domain.Interfaces;

/// <summary>
/// Repositorio genérico. Centraliza el CRUD para cualquier entidad con clave
/// entera, de modo que los repositorios concretos solo añaden consultas propias.
/// Es la pieza que permite testear los servicios sin tocar la base de datos real.
/// </summary>
public interface IBaseRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> ExistsAsync(int id);

    /// <summary>
    /// Guarda los cambios pendientes del contexto. Los servicios lo llaman al final
    /// de cada operación para que el repositorio no decida cuándo se persiste.
    /// </summary>
    Task SaveChangesAsync();
}
