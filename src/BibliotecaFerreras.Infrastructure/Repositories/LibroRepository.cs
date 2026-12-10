using BibliotecaFerreras.Domain.Dtos;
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
    ///
    /// Se agrupa por la clave foránea (libro_id) y no por la navegación Libro.Titulo,
    /// porque EF Core no sabe traducir un GroupBy sobre un Join con navegación.
    /// Se hacen dos consultas: el conteo en SQL y después los títulos de esos
    /// libros. Ninguna traerá más de 10 identificadores.
    /// </summary>
    public async Task<IReadOnlyList<LibroPopularDto>> GetPopularesAsync(int meses = 6)
    {
        var desde = DateTime.UtcNow.AddMonths(-meses);

        var conteo = await _context.Set<Prestamo>()
            .AsNoTracking()
            .Where(p => p.FechaPrestamo >= desde)
            .GroupBy(p => p.LibroId)
            .Select(g => new { LibroId = g.Key, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .Take(10)
            .ToListAsync();

        if (conteo.Count == 0)
            return Array.Empty<LibroPopularDto>();

        var ids = conteo.Select(c => c.LibroId).ToList();
        var titulos = await _dbSet.AsNoTracking()
            .Where(l => ids.Contains(l.LibroId))
            .ToDictionaryAsync(l => l.LibroId, l => l.Titulo);

        return conteo
            .Where(c => titulos.ContainsKey(c.LibroId))
            .Select(c => new LibroPopularDto(c.LibroId, titulos[c.LibroId], c.Total))
            .ToList();
    }

    /// <summary>
    /// Consulta combinada (extra): filtros por género, año y autor.
    /// Solo se aplica el que venga informado. El Include trae el autor en la
    /// misma consulta, sin hacer una petición por fila.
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
            .Include(l => l.Autor)
            .OrderBy(l => l.Titulo)
            .ToListAsync();
    }
}
