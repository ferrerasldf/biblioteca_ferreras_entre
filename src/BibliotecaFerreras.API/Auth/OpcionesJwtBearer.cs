using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BibliotecaFerreras.API.Auth;

/// <summary>
/// Configura la validacion del JWT.
///
/// Importante: NO se lee la configuracion aqui (en el arranque), sino cuando
/// ASP.NET resuelve las opciones de JwtBearer, que es en la primera peticion.
/// El motivo es que WebApplicationFactory (tests) anade sus propias claves
/// despues de construir el host: si leyéramos antes, el generador y el
/// validador usarían claves distintas y todos los tokens darían 401.
/// </summary>
public sealed class OpcionesJwtBearer : IConfigureNamedOptions<JwtBearerOptions>
{
    private readonly JwtConfig _config;

    public OpcionesJwtBearer(IOptionsJwtConfig config)
    {
        _config = config.Valor;
        Validar();
    }

    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name == JwtBearerDefaults.AuthenticationScheme)
            Configure(options);
    }

    public void Configure(JwtBearerOptions options)
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _config.Issuer,
            ValidateAudience = true,
            ValidAudience = _config.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.Clave))
        };
    }

    private void Validar()
    {
        if (string.IsNullOrWhiteSpace(_config.Clave) || _config.Clave.Length < 32)
            throw new InvalidOperationException(
                "Jwt:Clave debe tener al menos 32 caracteres. Ejecuta: " +
                "dotnet user-secrets set \"Jwt:Clave\" \"...\" --project src/BibliotecaFerreras.API");
    }
}
