using BibliotecaFerreras.Domain.Interfaces;
using BibliotecaFerreras.Infrastructure.Persistence;
using BibliotecaFerreras.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BibliotecaFerreras.Infrastructure;

/// <summary>
/// Registro de la capa de infraestructura en el contenedor de DI.
/// La API solo conoce esta extensión, no las clases concretas.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Biblioteca");

        services.AddDbContext<BibliotecaContext>(options =>
            options.UseNpgsql(connectionString));

        // Registro por transitorios: cada request recibe su propio contexto.
        services.AddScoped<IBaseRepository<Domain.Entities.Autor>, AutorRepository>();
        services.AddScoped<IAutorRepository, AutorRepository>();
        services.AddScoped<ILibroRepository, LibroRepository>();
        services.AddScoped<IPrestamoRepository, PrestamoRepository>();

        return services;
    }
}
