using BibliotecaFerreras.Domain.Entities;

namespace BibliotecaFerreras.Domain.Interfaces;

public interface IPrestamoRepository : IBaseRepository<Prestamo>
{
    /// <summary>
    /// GET /prestamos/no-devueltos → préstamos con fecha_devolucion null.
    /// Devuelve los campos ya proyectados para no montar el join en memoria.
    /// </summary>
    Task<IReadOnlyList<PrestamoNoDevueltoDto>> GetNoDevueltosAsync();

    /// <summary>Estadística extra: préstamos agrupados por género del libro.</summary>
    Task<IReadOnlyList<ConteoPorGeneroDto>> GetConteoPorGeneroAsync();
}

/// <summary>Resultado de GET /prestamos/no-devueltos (shape exacto del documento).</summary>
public record PrestamoNoDevueltoDto(int AutorId, string Nombre, int LibroId, string Titulo);

/// <summary>Resultado de la estadística extra por género.</summary>
public record ConteoPorGeneroDto(string? Genero, int TotalPrestamos);
