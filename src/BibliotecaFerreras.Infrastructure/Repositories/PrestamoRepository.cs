using BibliotecaFerreras.Domain.Dtos;
using BibliotecaFerreras.Domain.Entities;
using BibliotecaFerreras.Domain.Interfaces;
using BibliotecaFerreras.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFerreras.Infrastructure.Repositories;

public class PrestamoRepository : BaseRepository<Prestamo>, IPrestamoRepository
{
    public PrestamoRepository(BibliotecaContext context) : base(context)
    {
    }

    /// <summary>
    /// GET /prestamos/no-devueltos
    /// JOIN Préstamos → Libros → Autores resuelto en un único SELECT con
    /// proyección a DTO: la base devuelve solo las 4 columnas pedidas y no hay
    /// consultas por fila (N+1).
    /// </summary>
    public async Task<IReadOnlyList<PrestamoNoDevueltoDto>> GetNoDevueltosAsync() =>
        await _context.Set<Prestamo>()
            .AsNoTracking()
            .Where(p => p.FechaDevolucion == null)
            .Select(p => new PrestamoNoDevueltoDto(
                p.Libro!.Autor!.AutorId,
                p.Libro.Autor.Nombre,
                p.Libro.LibroId,
                p.Libro.Titulo))
            .ToListAsync();

    /// <summary>
    /// Estadística extra: total de préstamos agrupados por género.
    /// Igual que en LibroRepository, se agrupa por la clave foránea y se resuelven
    /// los géneros en una segunda consulta, porque el GroupBy sobre la navegación
    /// no es traducible a SQL por EF Core.
    /// </summary>
    public async Task<IReadOnlyList<ConteoPorGeneroDto>> GetConteoPorGeneroAsync()
    {
        var conteo = await _dbSet
            .AsNoTracking()
            .GroupBy(p => p.LibroId)
            .Select(g => new { LibroId = g.Key, Total = g.Count() })
            .ToListAsync();

        if (conteo.Count == 0)
            return Array.Empty<ConteoPorGeneroDto>();

        var ids = conteo.Select(c => c.LibroId).ToList();
        var generos = await _context.Set<Libro>().AsNoTracking()
            .Where(l => ids.Contains(l.LibroId))
            .ToDictionaryAsync(l => l.LibroId, l => l.Genero);

        return conteo
            .GroupBy(c => generos.GetValueOrDefault(c.LibroId))
            .Select(g => new ConteoPorGeneroDto(g.Key, g.Sum(x => x.Total)))
            .OrderByDescending(x => x.TotalPrestamos)
            .ToList();
    }
}
