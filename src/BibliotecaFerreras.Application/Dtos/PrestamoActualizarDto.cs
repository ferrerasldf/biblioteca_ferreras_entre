using System.ComponentModel.DataAnnotations;

namespace BibliotecaFerreras.Application.Dtos;

public record AutorDto(int AutorId, string Nombre, string Nacionalidad);

/// <summary>Cuerpo de PUT /prestamos/{id}: solo se actualiza la fecha de devolución.</summary>
public class PrestamoActualizarDto
{
    [Required(ErrorMessage = "La fecha_devolucion es obligatoria")]
    public DateTime FechaDevolucion { get; set; }
}
