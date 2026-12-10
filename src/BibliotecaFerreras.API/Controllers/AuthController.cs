using BibliotecaFerreras.API.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaFerreras.API.Controllers;

/// <summary>
/// POST /auth/login → emite el JWT usado por los endpoints protegidos.
/// </summary>
[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IGeneradorJwt _generadorJwt;

    public AuthController(IGeneradorJwt generadorJwt)
    {
        _generadorJwt = generadorJwt;
    }

    public record LoginDto(string Usuario, string Clave);

    /// <summary>
    /// Devuelve un token JWT válido durante Jwt:DuracionMinutos.
    /// 400 si faltan datos, 401 si las credenciales no son válidas.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Usuario) || string.IsNullOrWhiteSpace(dto.Clave))
            return BadRequest(new { mensaje = "Usuario y clave son obligatorios" });

        var usuario = UsuariosSeed.Buscar(dto.Usuario, dto.Clave);
        if (usuario is null)
            return Unauthorized(new { mensaje = "Credenciales no válidas" });

        var token = _generadorJwt.Generar(usuario.Usuario, usuario.Rol);

        return Ok(new
        {
            token,
            rol = usuario.Rol,
            expira_en_minutos = 60,
            endpoints_protegidos = new[] { "POST /libros", "PUT /prestamos/{id}", "DELETE /prestamos/{id}" }
        });
    }
}
