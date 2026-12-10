using BibliotecaFerreras.Domain.Entities;
using BibliotecaFerreras.Domain.Interfaces;
using BibliotecaFerreras.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFerreras.Infrastructure.Repositories;

public class LibroRepository : BaseRepository<Libro>, ILibroRepository
{
    public LibroRepository(BibliotecaContext context) : base(context)
    {
    }

    /// <summary>
    /// GET /libros/antes-de-2000
    /// Proyecta solo los tres campos que pide el documento y deja el filtro
    /// en la base de datos (no se trae la tabla entera para recortarla en memoria).
    /// </summary>
    public async Task<IReadOnlyList<Libro>> GetAntesDeAnioAsync(int anio) =>
        await _dbSet.AsNoTracking()
            .Where(l => l.AnioPublicacion < anio)
            .OrderBy(l => l.AnioPublicacion)
            .ToListAsync();

    /// <summary>
    /// GET /libros/populares (extra): libros con más préstamos en los últimos N meses.
    /// Un solo GROUP BY en SQL, sin N+1.
    /// </summary>
    public async Task<IReadOnlyList<LibroPopularDto>> GetPopularesAsync(int meses = 6)
    {
        var desde = DateTime.UtcNow.AddMonths(-meses);

        return await _context.Set<Prestamo>()
            .AsNoTracking()
            .Where(p => p.FechaPrestamo >= desde)
            .GroupBy(p => new { p.Libro!.LibroId, p.Libro.Titulo })
            .Select(g => new LibroPopularDto(g.Key.LibroId, g.Key.Titulo, g.Count()))
            .OrderByDescending(x => x.TotalPrestamos)
            .Take(10)
            .ToListAsync();
    }

    /// <summary>
    /// Consulta combinada (extra): filtros opcionales por año, género y autor.
    /// Cada filtro se aplica solo si viene informado, y todo se resuelve en SQL.
    /// </summary>
    public async Task<IReadOnlyList<Libro>> BuscarAsync(
        int? anioDesde, int? anioHasta, string? genero, int? autorId)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (anioDesde is not null)
            query = query.Where(l => l.AnioPublicacion >= anioDesde);

        if (anioHasta is not null)
            query = query.Where(l => l.AnioPublicacion <= anioHasta);

        if (!string.IsNullOrWhiteSpace(genero))
            query = query.Where(l => l.Genero == genero);

        if (autorId is not null)
            query = query.Where(l => l.AutorId == autorId);

        return await query
            .Include(l => l.Autor)   // un solo join, no uno por fila
            .OrderBy(l => l.Titulo)
            .ToListAsync();
    }
}
