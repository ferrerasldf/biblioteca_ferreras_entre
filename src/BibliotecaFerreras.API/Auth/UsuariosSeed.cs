namespace BibliotecaFerreras.API.Auth;

/// <summary>
/// Usuarios de prueba. En un proyecto real esto vendría de una tabla con
/// contraseñas hasheadas; aquí el seed solo sirve para demostrar los roles.
/// </summary>
public record UsuarioSeed(string Usuario, string Clave, string Rol);

public static class UsuariosSeed
{
    public const string RolAdmin = "admin";
    public const string RolUsuario = "usuario";

    public static readonly IReadOnlyList<UsuarioSeed> Todos = new List<UsuarioSeed>
    {
        new("admin", "admin123", RolAdmin),
        new("usuario", "usuario123", RolUsuario)
    };

    public static UsuarioSeed? Buscar(string usuario, string clave) =>
        Todos.FirstOrDefault(u =>
            string.Equals(u.Usuario, usuario, StringComparison.OrdinalIgnoreCase) &&
            u.Clave == clave);
}
