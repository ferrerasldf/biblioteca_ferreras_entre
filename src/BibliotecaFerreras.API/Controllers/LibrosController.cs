using BibliotecaFerreras.API.Auth;
using BibliotecaFerreras.Application.Dtos;
using BibliotecaFerreras.Application.Services;
using BibliotecaFerreras.Domain.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaFerreras.API.Controllers;

/// <summary>
/// Endpoints de libros. GET abiertos; POST protegido con rol admin.
/// </summary>
[ApiController]
[Tags("Libros")]
[Route("libros")]
public class LibrosController : ControllerBase
{
    private readonly ILibroService _libros;

    public LibrosController(ILibroService libros)
    {
        _libros = libros;
    }

    /// <summary>
    /// Libros publicados antes del año indicado (2000 por defecto).
    /// 400 si el parámetro anio no es un número.
    /// </summary>
    [HttpGet("antes-de-2000")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<LibroResumenDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAntesDe2000([FromQuery] int anio = 2000)
    {
        var libros = await _libros.GetAntesDe2000Async(anio);
        return Ok(libros);
    }

    /// <summary>
    /// Inserta un libro. Requiere JWT con rol admin.
    /// 400 modelo inválido · 404 el autor no existe · 401/403 sin token o rol insuficiente.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = UsuariosSeed.RolAdmin)]
    [ProducesResponseType(typeof(LibroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Crear([FromBody] LibroCrearDto dto)
    {
        var resultado = await _libros.CrearAsync(dto);

        if (!resultado.Correcto)
        {
            return resultado.CodigoHttp == 404
                ? Problem(title: "No encontrado", detail: resultado.Error, statusCode: 404)
                : Problem(title: "Datos invalidos", detail: resultado.Error, statusCode: 400);
        }

        return CreatedAtAction(nameof(GetAntesDe2000), new { anio = 2000 }, resultado.Valor);
    }

    /// <summary>
    /// Libros con más préstamos en los últimos N meses (extra).
    /// 400 si meses está fuera del rango 1-120.
    /// </summary>
    [HttpGet("populares")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<LibroPopularDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPopulares([FromQuery] int meses = 6)
    {
        if (meses <= 0 || meses > 120)
            return Problem(
                title: "Datos invalidos",
                detail: "El parametro meses debe estar entre 1 y 120",
                statusCode: 400);

        return Ok(await _libros.GetPopularesAsync(meses));
    }

    /// <summary>
    /// Consulta combinada por año, género y autor (extra).
    /// 400 si anioDesde es mayor que anioHasta.
    /// </summary>
    [HttpGet("buscar")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<LibroDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Buscar(
        [FromQuery] int? anioDesde,
        [FromQuery] int? anioHasta,
        [FromQuery] string? genero,
        [FromQuery] int? autorId)
    {
        if (anioDesde is not null && anioHasta is not null && anioDesde > anioHasta)
            return Problem(
                title: "Datos invalidos",
                detail: "anioDesde no puede ser mayor que anioHasta",
                statusCode: 400);

        return Ok(await _libros.BuscarAsync(anioDesde, anioHasta, genero, autorId));
    }
}
