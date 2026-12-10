using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BibliotecaFerreras.API.Swagger;

/// <summary>
/// Marca en Swagger los endpoints que exigen JWT y les anade los codigos
/// 401/403 si no los han declarado a mano. Sin esto, el candado no aparece
/// y no se distingue que esta protegido y que no.
///
/// Ojo con Microsoft.OpenApi 3.x (Swashbuckle 11): los tipos estan en el
/// namespace raiz "Microsoft.OpenApi" (no existe "Microsoft.OpenApi.Models"),
/// las referencias se hacen con OpenApiSecuritySchemeReference en vez de
/// OpenApiReference, y tanto Document como Responses son nullable.
/// </summary>
public class FiltroAutorizacion : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var autoriza = context.MethodInfo
            .GetCustomAttributes(true)
            .OfType<IAuthorizeData>()
            .FirstOrDefault();

        if (autoriza is null)
            return;

        // Document es nullable en Microsoft.OpenApi 3.x: en la practica Swashbuckle
        // siempre lo inyecta, por eso el operador de supresion.
        var documento = context.Document!;

        operation.Security = new List<OpenApiSecurityRequirement>
        {
            new()
            {
                [new OpenApiSecuritySchemeReference("Bearer", documento)] = new List<string>()
            }
        };

        // Responses es nullable en Microsoft.OpenApi 3.x
        operation.Responses ??= [];

        if (!operation.Responses.ContainsKey("401"))
            operation.Responses["401"] = new OpenApiResponse
            {
                Description = "Falta el token o el token no es valido"
            };

        if (!operation.Responses.ContainsKey("403"))
            operation.Responses["403"] = new OpenApiResponse
            {
                Description = "El rol no tiene permisos para esta operacion"
            };

        if (!string.IsNullOrWhiteSpace(autoriza.Roles))
        {
            operation.Description = string.IsNullOrWhiteSpace(operation.Description)
                ? $"Requiere el rol: {autoriza.Roles}."
                : operation.Description.Trim() + $" Requiere el rol: {autoriza.Roles}.";
        }
    }
}
