using BibliotecaFerreras.API.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BibliotecaFerreras.API.Controllers;

/// <summary>
/// POST /auth/login → emite el JWT usado por los endpoints protegidos.
/// </summary>
[ApiController]
[Tags("Auth")]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IGeneradorJwt _generadorJwt;
    private readonly JwtConfig _config;

    public AuthController(IGeneradorJwt generadorJwt, IOptions<JwtConfig> config)
    {
        _generadorJwt = generadorJwt;
        _config = config.Value;
    }

    public record LoginDto(string Usuario, string Clave);

    /// <summary>
    /// Devuelve un token JWT valido durante Jwt:DuracionMinutos.
    /// 400 si faltan datos, 401 si las credenciales no son validas.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Usuario) || string.IsNullOrWhiteSpace(dto.Clave))
            return Problem(
                title: "Datos invalidos",
                detail: "Usuario y clave son obligatorios",
                statusCode: StatusCodes.Status400BadRequest);

        var usuario = UsuariosSeed.Buscar(dto.Usuario, dto.Clave);
        if (usuario is null)
            return Problem(
                title: "No autorizado",
                detail: "Credenciales no validas",
                statusCode: StatusCodes.Status401Unauthorized);

        var token = _generadorJwt.Generar(usuario.Usuario, usuario.Rol);

        return Ok(new
        {
            token,
            rol = usuario.Rol,
            expira_en_minutos = _config.DuracionMinutos,
            endpoints_protegidos = new[] { "POST /libros", "PUT /prestamos/{id}", "DELETE /prestamos/{id}" }
        });
    }
}
