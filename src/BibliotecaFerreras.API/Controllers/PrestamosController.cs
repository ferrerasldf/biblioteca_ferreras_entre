using BibliotecaFerreras.API.Auth;
using BibliotecaFerreras.Application.Dtos;
using BibliotecaFerreras.Application.Services;
using BibliotecaFerreras.Domain.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaFerreras.API.Controllers;

/// <summary>
/// Endpoints de préstamos. GET abiertos; PUT y DELETE con rol admin.
/// </summary>
[ApiController]
[Tags("Prestamos")]
[Route("prestamos")]
public class PrestamosController : ControllerBase
{
    private readonly IPrestamoService _prestamos;

    public PrestamosController(IPrestamoService prestamos)
    {
        _prestamos = prestamos;
    }

    /// <summary>
    /// Autores y libros prestados que aún no se han devuelto (fecha_devolucion null).
    /// </summary>
    [HttpGet("no-devueltos")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<PrestamoNoDevueltoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetNoDevueltos()
    {
        var datos = await _prestamos.GetNoDevueltosAsync();
        return Ok(datos);
    }

    /// <summary>Estadística: préstamos agrupados por género (extra).</summary>
    [HttpGet("estadisticas/genero")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ConteoPorGeneroDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEstadisticasPorGenero() =>
        Ok(await _prestamos.GetEstadisticasPorGeneroAsync());

    /// <summary>
    /// Actualiza la fecha_devolucion de un préstamo. Requiere rol admin.
    /// 404 no existe · 400 fecha anterior al préstamo.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = UsuariosSeed.RolAdmin)]
    [ProducesResponseType(typeof(PrestamoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] PrestamoActualizarDto dto)
    {
        var resultado = await _prestamos.ActualizarDevolucionAsync(id, dto);

        if (!resultado.Correcto)
        {
            return resultado.CodigoHttp == 404
                ? Problem(title: "No encontrado", detail: resultado.Error, statusCode: 404)
                : Problem(title: "Datos invalidos", detail: resultado.Error, statusCode: 400);
        }

        return Ok(resultado.Valor);
    }

    /// <summary>
    /// Elimina un préstamo. Requiere rol admin. 404 si no existe, 400 si el id no es positivo.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = UsuariosSeed.RolAdmin)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var resultado = await _prestamos.EliminarAsync(id);

        if (!resultado.Correcto)
        {
            return resultado.CodigoHttp == 404
                ? Problem(title: "No encontrado", detail: resultado.Error, statusCode: 404)
                : Problem(title: "Datos invalidos", detail: resultado.Error, statusCode: 400);
        }

        return Ok(new { mensaje = $"Prestamo {id} eliminado correctamente" });
    }
}
