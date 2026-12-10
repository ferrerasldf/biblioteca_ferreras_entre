using System.Net;
using System.Text.Json;
using Xunit;

namespace BibliotecaFerreras.Tests;

/// <summary>
/// GET /libros/antes-de-2000
/// Casos de exito, validacion de datos y situacion sin resultados.
/// </summary>
[Collection("api")]
public class LibrosAntesDe2000Tests
{
    private readonly BibliotecaFixture _fx;

    public LibrosAntesDe2000Tests(BibliotecaFixture fx) => _fx = fx;

    [Fact]
    public async Task Devuelve_200_con_los_libros_anteriores_al_ano()
    {
        var respuesta = await _fx.Cliente.GetAsync("/libros/antes-de-2000");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal(JsonValueKind.Array, json.RootElement.ValueKind);
        Assert.True(json.RootElement.GetArrayLength() > 0, "Deberia haber libros anteriores a 2000");
    }

    [Fact]
    public async Task Ningun_libro_supera_el_ano_indicado()
    {
        var respuesta = await _fx.Cliente.GetAsync("/libros/antes-de-2000?anio=1900");

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        foreach (var libro in json.RootElement.EnumerateArray())
        {
            var anio = libro.GetProperty("anio_publicacion").GetInt32();
            Assert.True(anio < 1900, $"El libro {libro.GetProperty("titulo")} es de {anio}");
        }
    }

    [Fact]
    public async Task La_respuesta_solo_contiene_libro_id_titulo_y_anio()
    {
        var respuesta = await _fx.Cliente.GetAsync("/libros/antes-de-2000");

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var primero = json.RootElement.EnumerateArray().First();

        var campos = primero.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToArray();
        Assert.Equal(new[] { "anio_publicacion", "libro_id", "titulo" }, campos);
    }

    [Fact]
    public async Task Respuesta_vacia_si_ningun_libro_es_anterior_al_ano()
    {
        var respuesta = await _fx.Cliente.GetAsync("/libros/antes-de-2000?anio=1400");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal(0, json.RootElement.GetArrayLength());
    }

    [Fact]
    public async Task Anio_no_numerico_devuelve_400()
    {
        var respuesta = await _fx.Cliente.GetAsync("/libros/antes-de-2000?anio=no-es-un-ano");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Los_libros_vienen_ordenados_por_ano()
    {
        var respuesta = await _fx.Cliente.GetAsync("/libros/antes-de-2000");

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var anios = json.RootElement.EnumerateArray()
            .Select(l => l.GetProperty("anio_publicacion").GetInt32())
            .ToList();

        Assert.Equal(anios.OrderBy(a => a), anios);
    }
}
