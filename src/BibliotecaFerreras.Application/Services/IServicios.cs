using BibliotecaFerreras.Application.Common;
using BibliotecaFerreras.Application.Dtos;
using BibliotecaFerreras.Domain.Dtos;
using BibliotecaFerreras.Domain.Interfaces;

namespace BibliotecaFerreras.Application.Services;

public interface ILibroService
{
    Task<IReadOnlyList<LibroResumenDto>> GetAntesDe2000Async(int anio = 2000);
    Task<Resultado<LibroDto>> CrearAsync(LibroCrearDto dto);
    Task<IReadOnlyList<LibroPopularDto>> GetPopularesAsync(int meses);
    Task<IReadOnlyList<LibroDto>> BuscarAsync(int? anioDesde, int? anioHasta, string? genero, int? autorId);
}

public interface IPrestamoService
{
    Task<IReadOnlyList<PrestamoNoDevueltoDto>> GetNoDevueltosAsync();
    Task<Resultado<PrestamoDto>> ActualizarDevolucionAsync(int id, PrestamoActualizarDto dto);
    Task<Resultado> EliminarAsync(int id);
    Task<IReadOnlyList<ConteoPorGeneroDto>> GetEstadisticasPorGeneroAsync();
}
