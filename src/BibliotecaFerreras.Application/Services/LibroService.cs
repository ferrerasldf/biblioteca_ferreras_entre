using BibliotecaFerreras.Application.Common;
using BibliotecaFerreras.Application.Dtos;
using BibliotecaFerreras.Domain.Dtos;
using BibliotecaFerreras.Domain.Entities;
using BibliotecaFerreras.Domain.Interfaces;

namespace BibliotecaFerreras.Application.Services;

public class LibroService : ILibroService
{
    private readonly ILibroRepository _libros;
    private readonly IAutorRepository _autores;

    public LibroService(ILibroRepository libros, IAutorRepository autores)
    {
        _libros = libros;
        _autores = autores;
    }

    /// <summary>GET /libros/antes-de-2000</summary>
    public async Task<IReadOnlyList<LibroResumenDto>> GetAntesDe2000Async(int anio = 2000)
    {
        var libros = await _libros.GetAntesDeAnioAsync(anio);
        return libros
            .Select(l => new LibroResumenDto(l.LibroId, l.Titulo, l.AnioPublicacion))
            .ToList();
    }

    /// <summary>
    /// POST /libros
    /// Antes de insertar comprueba que el autor exista: si no, devuelve 404 con
    /// mensaje descriptivo en lugar de una violación de FK en la base.
    /// </summary>
    public async Task<Resultado<LibroDto>> CrearAsync(LibroCrearDto dto)
    {
        var autorExiste = await _autores.ExistsAsync(dto.AutorId);
        if (!autorExiste)
        {
            return Resultado<LibroDto>.Fallo(
                $"No existe ningún autor con autor_id = {dto.AutorId}", 404);
        }

        var libro = new Libro
        {
            Titulo = dto.Titulo.Trim(),
            AutorId = dto.AutorId,
            AnioPublicacion = dto.AnioPublicacion,
            Genero = string.IsNullOrWhiteSpace(dto.Genero) ? null : dto.Genero.Trim()
        };

        await _libros.AddAsync(libro);
        await _libros.SaveChangesAsync();

        var autor = await _autores.GetByIdAsync(dto.AutorId);
        return Resultado<LibroDto>.Creado(Mapear(libro) with { Autor = autor?.Nombre });
    }

    /// <summary>GET /libros/populares (extra)</summary>
    public async Task<IReadOnlyList<LibroPopularDto>> GetPopularesAsync(int meses) =>
        await _libros.GetPopularesAsync(meses);

    /// <summary>Consulta combinada por año, género y autor (extra)</summary>
    public async Task<IReadOnlyList<LibroDto>> BuscarAsync(
        int? anioDesde, int? anioHasta, string? genero, int? autorId)
    {
        var libros = await _libros.BuscarAsync(anioDesde, anioHasta, genero, autorId);
        return libros.Select(Mapear).ToList();
    }

    // Proyección de entidad a DTO
    private static LibroDto Mapear(Libro l) =>
        new(l.LibroId, l.Titulo, l.AutorId, l.Autor?.Nombre, l.AnioPublicacion, l.Genero);
}
