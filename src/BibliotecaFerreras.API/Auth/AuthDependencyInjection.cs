using System.Text;
using BibliotecaFerreras.API.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Extensions.DependencyInjection;

public static class AuthDependencyInjection
{
    /// <summary>
    /// Configura la autenticacion por JWT.
    ///
    /// La configuracion NO se lee aqui, dentro del lambda: se lee cuando ASP.NET
    /// crea las opciones de JwtBearer, que es en la primera peticion. El motivo es
    /// que WebApplicationFactory (tests) anade sus propias claves al construir el
    /// host, es decir, DESPUES de que este metodo se ejecuta. Si leyera aqui, el
    /// generador y el validador usarian claves distintas y todos los tokens
    /// darian 401 "signature key was not found".
    ///
    /// Se usa el sobrecargado con nombre para que solo se aplique al esquema
    /// "Bearer"; sin el nombre, OptionsFactory lo ignora.
    /// </summary>
    public static IServiceCollection AddJwtAuth(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtConfig>(configuration.GetSection(JwtConfig.Seccion));
        services.AddSingleton<IGeneradorJwt, GeneradorJwt>();

        services.Configure<JwtBearerOptions>(
            JwtBearerDefaults.AuthenticationScheme,
            opciones =>
            {
                var cfg = configuration.GetSection(JwtConfig.Seccion).Get<JwtConfig>()
                    ?? new JwtConfig();

                if (string.IsNullOrWhiteSpace(cfg.Clave) || cfg.Clave.Length < 32)
                    throw new InvalidOperationException(
                        "Jwt:Clave debe tener al menos 32 caracteres. Ejecuta: " +
                        "dotnet user-secrets set \"Jwt:Clave\" \"...\" --project src/BibliotecaFerreras.API");

                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = cfg.Issuer,
                    ValidateAudience = true,
                    ValidAudience = cfg.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg.Clave))
                };
            });

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddAuthorization();

        return services;
    }
}
