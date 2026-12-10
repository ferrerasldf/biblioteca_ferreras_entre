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

    /// <summary>Estadística extra: total de préstamos agrupados por género.</summary>
    public async Task<IReadOnlyList<ConteoPorGeneroDto>> GetConteoPorGeneroAsync() =>
        await _context.Set<Prestamo>()
            .AsNoTracking()
            .GroupBy(p => p.Libro!.Genero)
            .Select(g => new ConteoPorGeneroDto(g.Key, g.Count()))
            .OrderByDescending(x => x.TotalPrestamos)
            .ToListAsync();
}
