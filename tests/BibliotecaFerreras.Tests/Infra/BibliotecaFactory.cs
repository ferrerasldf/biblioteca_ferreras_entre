using BibliotecaFerreras.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BibliotecaFerreras.Tests.Infra;

/// <summary>
/// Arranca la API real (controllers, JWT, EF Core) apuntando a una base de
/// datos aparte, para no tocar los datos de la demo.
/// </summary>
public class BibliotecaFactory : WebApplicationFactory<Program>
{
    public const string BaseTest = "biblioteca_ferreras_test";

    public const string CadenaTest =
        "Host=localhost;Port=5432;Database=" + BaseTest +
        ";Username=postgres;Password=admin";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        // Se añade al final, asi que pisa appsettings.json y los user-secrets.
        builder.ConfigureAppConfiguration((_, cfg) =>
        {
            cfg.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Biblioteca"] = CadenaTest,
                ["Jwt:Issuer"] = "BibliotecaFerreras",
                ["Jwt:Audience"] = "BibliotecaFerrerasClientes",
                ["Jwt:Clave"] = "clave-de-pruebas-para-jwt-biblioteca-ferreras-0123456789",
                ["Jwt:DuracionMinutos"] = "60"
            });
        });
    }
}

/// <summary>
/// Crea la base de test desde cero con el modelo (EnsureCreated) y la rellena
/// con el seed. Se hace ANTES de arrancar la factory porque el Program aplica
/// el seed al construirse.
/// </summary>
public static class BaseDeDatosTest
{
    public static async Task PrepararAsync()
    {
        var opciones = new DbContextOptionsBuilder<BibliotecaContext>()
            .UseNpgsql(BibliotecaFactory.CadenaTest)
            .Options;

        await using var contexto = new BibliotecaContext(opciones);
        await contexto.Database.EnsureDeletedAsync();
        await contexto.Database.EnsureCreatedAsync();
        await SeedDatos.SembrarAsync(contexto);
    }
}
