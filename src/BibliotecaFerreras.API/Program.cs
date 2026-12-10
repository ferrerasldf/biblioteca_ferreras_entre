using BibliotecaFerreras.Infrastructure;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// ---------------- Servicios ----------------
builder.Services.AddControllers();

// Swagger (el documento lo pide explícitamente con códigos de error)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(cfg =>
{
    cfg.SwaggerDoc("v1", new()
    {
        Title = "Biblioteca Ferreras API",
        Version = "v1",
        Description = "API CRUD sobre Autores, Libros y Préstamos."
    });
    cfg.EnableAnnotations();
});

// Capas de la aplicación
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

// ---------------- Pipeline ----------------

// Las excepciones no controladas se convierten en 500 con JSON, sin volcar stack trace.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(cfg =>
    {
        cfg.SwaggerEndpoint("/swagger/v1/swagger.json", "Biblioteca Ferreras API v1");
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Se expone la clase Program para que WebApplicationFactory (tests) pueda arrancar la API.
public partial class Program { }
