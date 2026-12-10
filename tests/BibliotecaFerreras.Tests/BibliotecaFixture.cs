using System.Net.Http.Headers;
using System.Text.Json;
using BibliotecaFerreras.Tests.Infra;

namespace BibliotecaFerreras.Tests;

/// <summary>
/// Fixture compartida: una sola instancia de la API y una base de test limpia
/// para toda la clase de pruebas.
/// </summary>
public sealed class BibliotecaFixture : IAsyncLifetime
{
    public BibliotecaFactory Factory { get; private set; } = null!;
    public HttpClient Cliente { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await BaseDeDatosTest.PrepararAsync();
        Factory = new BibliotecaFactory();
        Cliente = Factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        Cliente.Dispose();
        await Factory.DisposeAsync();
    }

    /// <summary>Devuelve un token JWT para el usuario indicado.</summary>
    public async Task<string> ObtenerTokenAsync(string usuario, string clave)
    {
        var respuesta = await Cliente.PostAsync(
            "/auth/login",
            new StringContent(
                $"{{\"usuario\":\"{usuario}\",\"clave\":\"{clave}\"}}",
                System.Text.Encoding.UTF8,
                "application/json"));

        respuesta.EnsureSuccessStatusCode();
        var json = await respuesta.Content.ReadAsStringAsync();
        using var documento = JsonDocument.Parse(json);
        return documento.RootElement.GetProperty("token").GetString()!;
    }

    /// <summary>Petición con Bearer ya montado.</summary>
    public async Task<HttpResponseMessage> ConTokenAsync(string metodo, string ruta, string? cuerpo, string token)
    {
        var peticion = new HttpRequestMessage(new HttpMethod(metodo), ruta);
        peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (cuerpo is not null)
        {
            peticion.Content = new StringContent(cuerpo, System.Text.Encoding.UTF8, "application/json");
        }
        return await Cliente.SendAsync(peticion);
    }
}

/// <summary>
/// Colección de prueba: todas las clases que usan la fixture comparten el mismo
/// servidor y evitan arrancar la API varias veces.
/// </summary>
[CollectionDefinition("api")]
public class ColeccionApi : ICollectionFixture<BibliotecaFixture>
{
}
