using System.Text;
using BibliotecaFerreras.API.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Extensions.DependencyInjection;

public static class AuthDependencyInjection
{
    /// <summary>
    /// Configura la autenticación por JWT. La clave se lee de configuración
    /// (User Secrets en desarrollo) y nunca se guarda en el repositorio.
    /// </summary>
    public static IServiceCollection AddJwtAuth(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtConfig>(configuration.GetSection(JwtConfig.Seccion));
        services.AddSingleton<IGeneradorJwt, GeneradorJwt>();

        var config = configuration.GetSection(JwtConfig.Seccion).Get<JwtConfig>()
            ?? throw new InvalidOperationException(
                "Falta la sección 'Jwt' en la configuración (user-secrets o appsettings).");

        if (string.IsNullOrWhiteSpace(config.Clave) || config.Clave.Length < 32)
            throw new InvalidOperationException(
                "Jwt:Clave debe tener al menos 32 caracteres. Ejecuta: " +
                "dotnet user-secrets set \"Jwt:Clave\" \"...\" --project src/BibliotecaFerreras.API");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = config.Issuer,
                    ValidateAudience = true,
                    ValidAudience = config.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(config.Clave))
                };
            });

        services.AddAuthorization();

        return services;
    }
}
