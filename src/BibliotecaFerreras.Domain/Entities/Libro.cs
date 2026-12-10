namespace BibliotecaFerreras.Domain.Entities;

/// <summary>
/// Libro de la biblioteca. Tabla "Libros" en la base de datos.
/// </summary>
public class Libro
{
    public int LibroId { get; set; }
    public string Titulo { get; set; } = string.Empty;

    // FK → Autores.autor_id
    public int AutorId { get; set; }
    public Autor? Autor { get; set; }

    // Se llama AnioPublicacion (sin ñ) para evitar problemas de encoding en C#,
    // pero la columna en BD es "año_publicacion" (mapeado en el DbContext).
    public int AnioPublicacion { get; set; }

    // Único campo nullable de la tabla según el documento
    public string? Genero { get; set; }

    // Relación 1-N con Préstamos
    public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
