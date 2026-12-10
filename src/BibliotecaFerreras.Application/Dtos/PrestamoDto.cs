namespace BibliotecaFerreras.Application.Dtos;

public record PrestamoDto(
    int PrestamoId,
    int LibroId,
    DateTime FechaPrestamo,
    DateTime? FechaDevolucion);
