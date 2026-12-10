namespace BibliotecaFerreras.Domain.Entities;

/// <summary>
/// Préstamo de un libro a un usuario. Tabla "Préstamos" en la base de datos.
/// fecha_devolucion null = aún no devuelto.
/// </summary>
public class Prestamo
{
    public int PrestamoId { get; set; }

    // FK → Libros.libro_id
    public int LibroId { get; set; }
    public Libro? Libro { get; set; }

    public DateTime FechaPrestamo { get; set; }

    // Nullable a propósito: identifica los préstamos no devueltos
    public DateTime? FechaDevolucion { get; set; }
}
