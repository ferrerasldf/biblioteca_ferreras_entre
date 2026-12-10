namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registro de la capa de aplicación (servicios) en el contenedor de DI.
/// </summary>
public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Los servicios se registran aquí en el bloque 2 (IlibroService, IPrestamoService...)
        return services;
    }
}
