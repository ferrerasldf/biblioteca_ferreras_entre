namespace BibliotecaFerreras.Domain.Dtos;

/// <summary>
/// DTOs de consulta que devuelve la capa de repositorio.
/// Viven en Domain (y no en Application) porque los repositorios los usan y
/// Domain no puede depender de Application: sería una dependencia circular.
/// </summary>

/// <summary>Resultado de GET /prestamos/no-devueltos (shape exacto del documento).</summary>
public record PrestamoNoDevueltoDto(int AutorId, string Nombre, int LibroId, string Titulo);

/// <summary>Resultado de la estadística extra de préstamos por género.</summary>
public record ConteoPorGeneroDto(string? Genero, int TotalPrestamos);

/// <summary>Resultado de GET /libros/populares: título y número de préstamos.</summary>
public record LibroPopularDto(int LibroId, string Titulo, int TotalPrestamos);
