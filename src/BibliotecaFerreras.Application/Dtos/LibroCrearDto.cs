using System.ComponentModel.DataAnnotations;

namespace BibliotecaFerreras.Application.Dtos;

/// <summary>
/// Cuerpo de POST /libros. Las validaciones van aqui con DataAnnotations:
/// si algo falla, el modelo llega invalido al controller y se responde 400
/// sin tocar la base de datos.
/// </summary>
public class LibroCrearDto
{
    [Required(ErrorMessage = "El titulo es obligatorio")]
    [StringLength(250, MinimumLength = 1, ErrorMessage = "El titulo debe tener entre 1 y 250 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El autor_id es obligatorio")]
    [Range(1, int.MaxValue, ErrorMessage = "El autor_id debe ser un entero positivo")]
    public int AutorId { get; set; }

    [Required(ErrorMessage = "El anio_publicacion es obligatorio")]
    [Range(1400, 2100, ErrorMessage = "El anio_publicacion debe estar entre 1400 y 2100")]
    public int AnioPublicacion { get; set; }

    [StringLength(100, ErrorMessage = "El genero no puede superar 100 caracteres")]
    public string? Genero { get; set; }
}
