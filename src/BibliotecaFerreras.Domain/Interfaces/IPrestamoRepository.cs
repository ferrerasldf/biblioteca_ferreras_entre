using BibliotecaFerreras.Domain.Dtos;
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
