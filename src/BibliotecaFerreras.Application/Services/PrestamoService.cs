using BibliotecaFerreras.Application.Common;
using BibliotecaFerreras.Application.Dtos;
using BibliotecaFerreras.Domain.Dtos;
using BibliotecaFerreras.Domain.Interfaces;

namespace BibliotecaFerreras.Application.Services;

public class PrestamoService : IPrestamoService
{
    private readonly IPrestamoRepository _prestamos;

    public PrestamoService(IPrestamoRepository prestamos)
    {
        _prestamos = prestamos;
    }

    /// <summary>GET /prestamos/no-devueltos</summary>
    public async Task<IReadOnlyList<PrestamoNoDevueltoDto>> GetNoDevueltosAsync() =>
        await _prestamos.GetNoDevueltosAsync();

    /// <summary>
    /// PUT /prestamos/{id}
    /// 404 si el préstamo no existe; 400 si la fecha es anterior al préstamo
    /// (una devolución no puede ser anterior a la salida del libro).
    /// </summary>
    public async Task<Resultado<PrestamoDto>> ActualizarDevolucionAsync(
        int id, PrestamoActualizarDto dto)
    {
        if (id <= 0)
            return Resultado<PrestamoDto>.Fallo("El prestamo_id debe ser un entero positivo", 400);

        var prestamo = await _prestamos.GetByIdAsync(id);
        if (prestamo is null)
            return Resultado<PrestamoDto>.Fallo($"No existe ningún préstamo con prestamo_id = {id}", 404);

        if (dto.FechaDevolucion < prestamo.FechaPrestamo)
            return Resultado<PrestamoDto>.Fallo(
                "La fecha_devolucion no puede ser anterior a la fecha_prestamo", 400);

        // Npgsql solo admite DateTime UTC en columnas timestamptz. Si el cliente
        // manda solo la fecha ("2026-12-10"), System.Text.Json la entrega con
        // Kind=Unspecified y la escritura reventaria con un 500.
        var devolucion = dto.FechaDevolucion.Kind switch
        {
            DateTimeKind.Utc => dto.FechaDevolucion,
            DateTimeKind.Local => dto.FechaDevolucion.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dto.FechaDevolucion, DateTimeKind.Utc)
        };

        prestamo.FechaDevolucion = devolucion;

        await _prestamos.UpdateAsync(prestamo);
        await _prestamos.SaveChangesAsync();

        return Resultado<PrestamoDto>.Ok(new PrestamoDto(
            prestamo.PrestamoId, prestamo.LibroId, prestamo.FechaPrestamo, prestamo.FechaDevolucion));
    }

    /// <summary>DELETE /prestamos/{id}</summary>
    public async Task<Resultado> EliminarAsync(int id)
    {
        if (id <= 0)
            return Resultado.Fallo("El prestamo_id debe ser un entero positivo", 400);

        var prestamo = await _prestamos.GetByIdAsync(id);
        if (prestamo is null)
            return Resultado.Fallo($"No existe ningún préstamo con prestamo_id = {id}", 404);

        await _prestamos.DeleteAsync(prestamo);
        await _prestamos.SaveChangesAsync();

        return Resultado.Ok();
    }

    /// <summary>Estadística extra: total de préstamos agrupados por género.</summary>
    public async Task<IReadOnlyList<ConteoPorGeneroDto>> GetEstadisticasPorGeneroAsync() =>
        await _prestamos.GetConteoPorGeneroAsync();
}
