namespace BibliotecaFerreras.Domain.Entities;

/// <summary>
/// Autor de los libros. Tabla "Autores" en la base de datos.
/// </summary>
public class Autor
{
    public int AutorId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Nacionalidad { get; set; } = string.Empty;

    // Relación 1-N con Libros
    public ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
