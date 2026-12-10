using BibliotecaFerreras.Domain.Entities;

namespace BibliotecaFerreras.Domain.Interfaces;

public interface ILibroRepository : IBaseRepository<Libro>
{
    /// <summary>GET /libros/antes-de-2000 → libros publicados antes del año dado.</summary>
    Task<IReadOnlyList<Libro>> GetAntesDeAnioAsync(int anio);

    /// <summary>
    /// GET /libros/populares → libros con más préstamos en los últimos N meses.
    /// </summary>
    Task<IReadOnlyList<LibroPopularDto>> GetPopularesAsync(int meses = 6);

    /// <summary>
    /// Consulta combinada (extra): filtros por género, año y autor.
    /// Se aplica solo lo que venga informado.
    /// </summary>
    Task<IReadOnlyList<Libro>> BuscarAsync(int? anioDesde, int? anioHasta, string? genero, int? autorId);
}

/// <summary>
/// DTO ligero de dominio para no traer entidades completas cuando solo se
/// necesitan título y contador de préstamos.
/// </summary>
public record LibroPopularDto(int LibroId, string Titulo, int TotalPrestamos);
