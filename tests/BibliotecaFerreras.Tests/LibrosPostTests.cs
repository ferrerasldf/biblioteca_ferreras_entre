using System.Net;
using System.Text.Json;
using Xunit;

namespace BibliotecaFerreras.Tests;

/// <summary>
/// POST /libros
/// Casos de exito, fallos de negocio y validacion de datos, con y sin JWT.
/// </summary>
[Collection("api")]
public class LibrosPostTests
{
    private readonly BibliotecaFixture _fx;

    public LibrosPostTests(BibliotecaFixture fx) => _fx = fx;

    private const string LibroValido =
        """{"titulo":"Libro creado por el test","autor_id":1,"anio_publicacion":1997,"genero":"Novela"}""";

    // ---------- Caso de exito ----------

    [Fact]
    public async Task Con_token_de_admin_devuelve_201_y_el_libro_creado()
    {
        var token = await _fx.ObtenerTokenAsync("admin", "admin123");

        var respuesta = await _fx.ConTokenAsync("POST", "/libros", LibroValido, token);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("libro_id").GetInt32() > 0);
        Assert.Equal("Libro creado por el test", json.RootElement.GetProperty("titulo").GetString());
        Assert.Equal(1997, json.RootElement.GetProperty("anio_publicacion").GetInt32());
    }

    [Fact]
    public async Task El_libro_creado_se_puede_leer_despues()
    {
        var token = await _fx.ObtenerTokenAsync("admin", "admin123");
        await _fx.ConTokenAsync("POST", "/libros", LibroValido, token);

        var lectura = await _fx.Cliente.GetAsync("/libros/antes-de-2000?anio=1998");

        using var json = JsonDocument.Parse(await lectura.Content.ReadAsStringAsync());
        var encontrado = json.RootElement.EnumerateArray()
            .Any(l => l.GetProperty("titulo").GetString() == "Libro creado por el test");

        Assert.True(encontrado, "El libro creado no aparece en el listado");
    }

    // ---------- Fallos de negocio ----------

    [Fact]
    public async Task Autor_inexistente_devuelve_404()
    {
        var token = await _fx.ObtenerTokenAsync("admin", "admin123");
        var cuerpo = """{"titulo":"Sin autor","autor_id":999999,"anio_publicacion":1990}""";

        var respuesta = await _fx.ConTokenAsync("POST", "/libros", cuerpo, token);

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Contains("999999", json.RootElement.GetProperty("mensaje").GetString());
    }

    // ---------- Validacion de datos ----------

    [Theory]
    [InlineData("""{"titulo":"","autor_id":1,"anio_publicacion":1990}""", "titulo")]
    [InlineData("""{"titulo":"Sin anio","autor_id":1,"anio_publicacion":1200}""", "anio_publicacion")]
    [InlineData("""{"titulo":"Sin autor","autor_id":0,"anio_publicacion":1990}""", "autor_id")]
    public async Task Datos_invalidos_devuelven_400_con_el_campo_que_falla(string cuerpo, string campo)
    {
        var token = await _fx.ObtenerTokenAsync("admin", "admin123");

        var respuesta = await _fx.ConTokenAsync("POST", "/libros", cuerpo, token);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.True(
            json.RootElement.TryGetProperty("errors", out var errores),
            "Se esperaba un ProblemDetails con el detalle de errores");
        Assert.True(
            errores.TryGetProperty(campo, out _),
            $"El error deberia señalar el campo '{campo}'");
    }

    // ---------- Autorizacion ----------

    [Fact]
    public async Task Sin_token_devuelve_401()
    {
        var respuesta = await _fx.Cliente.PostAsync(
            "/libros",
            new StringContent(LibroValido, System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task Con_rol_de_usuario_regular_devuelve_403()
    {
        var token = await _fx.ObtenerTokenAsync("usuario", "usuario123");

        var respuesta = await _fx.ConTokenAsync("POST", "/libros", LibroValido, token);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Fact]
    public async Task Token_falso_devuelve_401()
    {
        var respuesta = await _fx.ConTokenAsync(
            "POST", "/libros", LibroValido, "token-no-valido-del-todo");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }
}
