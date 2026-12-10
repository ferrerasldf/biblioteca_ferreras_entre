using BibliotecaFerreras.API.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

public static class AuthDependencyInjection
{
    /// <summary>
    /// Configura la autentificacion por JWT.
    ///
    /// La configuracion NO se lee aqui: IOptions<JwtConfig> se enlaza de forma
    /// perezosa y OpcionesJwtBearer se construye en la primera peticion. Asi el
    /// generador y el validador siempre ven la misma clave, aunque se añadan
    /// fuentes de configuracion al construir el host (caso de los tests).
    /// </summary>
    public static IServiceCollection AddJwtAuth(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtConfig>(configuration.GetSection(JwtConfig.Seccion));
        services.AddSingleton<IOptionsJwtConfig, OptionsJwtConfig>();
        services.AddSingleton<IGeneradorJwt, GeneradorJwt>();

        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, OpcionesJwtBearer>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddAuthorization();

        return services;
    }
}
