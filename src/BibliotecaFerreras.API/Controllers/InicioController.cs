using Microsoft.AspNetCore.Mvc;

namespace BibliotecaFerreras.API.Controllers;

/// <summary>
/// GET / → portada de la API. Sirve para que al abrir la raíz sin /swagger
/// se vea de un vistazo qué es y qué versión está implementada.
/// No aparece en Swagger: es una página HTML, no un endpoint de datos.
/// </summary>
[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
[Route("/")]
public class InicioController : ControllerBase
{
    private const string Html = """
<!DOCTYPE html>
<html lang="es">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Biblioteca Ferreras API - v1</title>
<style>
  :root { color-scheme: dark; }
  * { box-sizing: border-box; }
  body {
    margin: 0; min-height: 100vh; display: grid; place-items: center;
    background: #0d1117; color: #e6edf3;
    font-family: ui-sans-serif, system-ui, "Segoe UI", Roboto, sans-serif;
  }
  main {
    text-align: center; padding: 48px 56px; border: 1px solid #30363d;
    border-radius: 16px; background: #161b22; max-width: 640px;
  }
  .version {
    display: inline-block; padding: 6px 16px; border-radius: 999px;
    background: #1f6feb33; border: 1px solid #1f6feb; color: #58a6ff;
    font-size: 14px; font-weight: 600; letter-spacing: .08em;
  }
  h1 { margin: 20px 0 8px; font-size: 34px; }
  p { margin: 6px 0; color: #9198a1; line-height: 1.6; }
  .estado { color: #3fb950; font-weight: 600; }
  footer { margin-top: 26px; font-size: 13px; color: #6e7681; }
  code { background: #21262d; padding: 2px 7px; border-radius: 6px; color: #e6edf3; }
</style>
</head>
<body>
  <main>
    <span class="version">API v1</span>
    <h1>Biblioteca Ferreras</h1>
    <p class="estado">Versión 1 implementada</p>
    <p>Autores, Libros y Préstamos &middot; .NET 10 &middot; PostgreSQL</p>
    <footer>Documentación en <code>/swagger</code></footer>
  </main>
</body>
</html>
""";

    /// <summary>Portada con el estado de la versión implementada.</summary>
    [HttpGet]
    [Produces("text/html")]
    public IActionResult Index() => Content(Html, "text/html; charset=utf-8");
}
