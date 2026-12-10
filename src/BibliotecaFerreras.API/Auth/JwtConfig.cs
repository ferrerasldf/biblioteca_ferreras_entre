namespace BibliotecaFerreras.API.Auth;

/// <summary>
/// Configuración de JWT. Los valores sensibles (la clave) no están aquí:
/// viven en User Secrets / variables de entorno.
/// </summary>
public class JwtConfig
{
    public const string Seccion = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public int DuracionMinutos { get; set; } = 60;
}
