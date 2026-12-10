namespace BibliotecaFerreras.API.Auth;

/// <summary>
/// Punto de lectura diferida de la sección Jwt.
/// Se resuelve en la primera petición, cuando la configuración ya está completa.
/// </summary>
public interface IOptionsJwtConfig
{
    JwtConfig Valor { get; }
}

public class OptionsJwtConfig : IOptionsJwtConfig
{
    private readonly Microsoft.Extensions.Options.IOptions<JwtConfig> _opciones;

    public OptionsJwtConfig(Microsoft.Extensions.Options.IOptions<JwtConfig> opciones)
    {
        _opciones = opciones;
    }

    public JwtConfig Valor => _opciones.Value;
}
