using System.Net;
using System.Text.Json;
using Xunit;

namespace BibliotecaFerreras.Tests;

/// <summary>
/// PUT /prestamos/{id}
/// Caso de exito (fecha valida), 404 inexistente y 400 fecha anterior al prestamo.
/// </summary>
[Collection("api")]
public class PrestamosPutTests
{
    private readonly BibliotecaFixture _fx;

    public PrestamosPutTests(BibliotecaFixture fx) => _fx = fx;

    [Fact]
    public async Task Con_fecha_valida_devuelve_200_y_la_actualiza()
    {
        var token = await _fx.ObtenerTokenAsync("admin", "admin123");

        var respuesta = await _fx.ConTokenAsync(
            "PUT", "/prestamos/1", """{"fecha_devolucion":"2026-12-10"}""", token);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal(1, json.RootElement.GetProperty("prestamo_id").GetInt32());
        Assert.False(
            string.IsNullOrEmpty(json.RootElement.GetProperty("fecha_devolucion").GetString()));
    }

    [Fact]
    public async Task Con_fecha_anterior_al_prestamo_devuelve_400()
    {
        var token = await _fx.ObtenerTokenAsync("admin", "admin123");

        var respuesta = await _fx.ConTokenAsync(
            "PUT", "/prestamos/2", """{"fecha_devolucion":"2000-01-01"}""", token);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Prestamo_inexistente_devuelve_404()
    {
        var token = await _fx.ObtenerTokenAsync("admin", "admin123");

        var respuesta = await _fx.ConTokenAsync(
            "PUT", "/prestamos/999999", """{"fecha_devolucion":"2026-12-10"}""", token);

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }
}
