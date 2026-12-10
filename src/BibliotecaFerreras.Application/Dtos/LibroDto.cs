namespace BibliotecaFerreras.Application.Dtos;

/// <summary>
/// Lo que se devuelve en GET /libros/*.
/// Los nombres en snake_case son los que ve el cliente, igual que en el documento.
/// </summary>
public record LibroDto(
    int LibroId,
    string Titulo,
    int AutorId,
    string? Autor,
    int AnioPublicacion,
    string? Genero);
