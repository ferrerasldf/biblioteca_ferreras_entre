using BibliotecaFerreras.Application.Dtos;

namespace BibliotecaFerreras.Application.Dtos;

/// <summary>
/// Forma exacta que pide el documento para GET /libros/antes-de-2000:
/// libro_id, titulo y anio_publicacion. No se mandan campos de mas.
/// El snake_case global deja anio_publicacion tal cual.
/// </summary>
public record LibroResumenDto(int LibroId, string Titulo, int AnioPublicacion);
