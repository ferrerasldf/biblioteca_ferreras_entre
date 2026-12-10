using BibliotecaFerreras.API.Auth;
using BibliotecaFerreras.API.Swagger;
using BibliotecaFerreras.Infrastructure;
using BibliotecaFerreras.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------------- Servicios ----------------
builder.Services.AddControllers();

// Los nombres de campo del JSON salen en snake_case para coincidir con el
// documento: titulo, autor_id, anio_publicacion, fecha_devolucion...
// Ojo: los controllers leen Microsoft.AspNetCore.Mvc.JsonOptions (no el de
// Http.Json, que solo vale para minimal APIs).
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(op =>
{
    op.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower;
    op.JsonSerializerOptions.DictionaryKeyPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower;
});

builder.Services.AddProblemDetails();   // respuestas ProblemDetails en errores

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

    // Candado de JWT en Swagger: la definicion y el filtro que aplica solo a
    // los endpoints con [Authorize].
    cfg.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token devuelto por POST /auth/login. Pegarlo tal cual, sin 'Bearer '."
    });
    cfg.OperationFilter<FiltroAutorizacion>();
});

// Capas de la aplicación
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddJwtAuth(builder.Configuration);

var app = builder.Build();

// ---------------- Pipeline ----------------

// Las excepciones no controladas se convierten en 500 con ProblemDetails,
// sin volcar el stack trace al cliente.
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

// Migraciones pendientes + datos de prueba (idempotente).
// EF.IsDesignTime evita que las herramientas de diseño (dotnet ef migrations add,
// database update) ejecuten este tramo: ellos ya se encargan de aplicar el esquema.
if (!EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    var contexto = scope.ServiceProvider.GetRequiredService<BibliotecaContext>();
    await contexto.Database.MigrateAsync();
    await SeedDatos.SembrarAsync(contexto);
}

app.Run();

// Se expone la clase Program para que WebApplicationFactory (tests) pueda arrancar la API.
public partial class Program { }
