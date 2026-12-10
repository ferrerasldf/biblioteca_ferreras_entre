using BibliotecaFerreras.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFerreras.Infrastructure.Persistence;

/// <summary>
/// Datos de prueba. Se insertan solo si las tablas están vacías, para que
/// reiniciar la API no duplique registros.
/// </summary>
public static class SeedDatos
{
    public static async Task SembrarAsync(BibliotecaContext context)
    {
        if (await context.Autores.AnyAsync())
            return;

        var autores = new List<Autor>
        {
            new() { Nombre = "Gabriel García Márquez", Nacionalidad = "Colombiana" },
            new() { Nombre = "Miguel de Cervantes", Nacionalidad = "Española" },
            new() { Nombre = "Julio Cortázar", Nacionalidad = "Argentina" },
            new() { Nombre = "Isabel Allende", Nacionalidad = "Chilena" },
            new() { Nombre = "Mario Vargas Llosa", Nacionalidad = "Peruana" },
            new() { Nombre = "Laura Esquivel", Nacionalidad = "Mexicana" }
        };
        await context.Autores.AddRangeAsync(autores);
        await context.SaveChangesAsync();

        var libros = new List<Libro>
        {
            new() { Titulo = "Cien años de soledad", AutorId = autores[0].AutorId, AnioPublicacion = 1967, Genero = "Realismo mágico" },
            new() { Titulo = "El amor en los tiempos del cólera", AutorId = autores[0].AutorId, AnioPublicacion = 1985, Genero = "Novela" },
            new() { Titulo = "El túnel", AutorId = autores[0].AutorId, AnioPublicacion = 1948, Genero = "Novela" },
            new() { Titulo = "Don Quijote de la Mancha", AutorId = autores[1].AutorId, AnioPublicacion = 1605, Genero = "Novela" },
            new() { Titulo = "La casa de los espíritus", AutorId = autores[3].AutorId, AnioPublicacion = 1982, Genero = "Novela" },
            new() { Titulo = "Rayuela", AutorId = autores[2].AutorId, AnioPublicacion = 1963, Genero = "Novela" },
            new() { Titulo = "Ficciones", AutorId = autores[2].AutorId, AnioPublicacion = 1944, Genero = "Cuentos" },
            new() { Titulo = "La ciudad y los perros", AutorId = autores[4].AutorId, AnioPublicacion = 1963, Genero = "Novela" },
            new() { Titulo = "La fiesta del chivo", AutorId = autores[4].AutorId, AnioPublicacion = 2000, Genero = "Novela histórica" },
            new() { Titulo = "Como agua para chocolate", AutorId = autores[5].AutorId, AnioPublicacion = 1989, Genero = "Novela" },
            new() { Titulo = "Pedro Páramo", AutorId = autores[5].AutorId, AnioPublicacion = 1955, Genero = "Novela" },
            new() { Titulo = "El coronel no tiene quien le escriba", AutorId = autores[0].AutorId, AnioPublicacion = 1961, Genero = "Novela corta" },
            new() { Titulo = "Crónica de una muerte anunciada", AutorId = autores[0].AutorId, AnioPublicacion = 1981, Genero = "Novela" },
            new() { Titulo = "La tregua", AutorId = autores[3].AutorId, AnioPublicacion = 1960, Genero = "Novela" },
            new() { Titulo = "El Aleph", AutorId = autores[2].AutorId, AnioPublicacion = 1949, Genero = "Cuentos" }
        };
        await context.Libros.AddRangeAsync(libros);
        await context.SaveChangesAsync();

        var hoy = DateTime.UtcNow;
        var prestamos = new List<Prestamo>
        {
            // No devueltos (fecha_devolucion null) → los que devuelve el endpoint
            new() { LibroId = libros[0].LibroId,  FechaPrestamo = hoy.AddDays(-10) },
            new() { LibroId = libros[3].LibroId,  FechaPrestamo = hoy.AddDays(-25) },
            new() { LibroId = libros[5].LibroId,  FechaPrestamo = hoy.AddDays(-3)  },
            new() { LibroId = libros[0].LibroId,  FechaPrestamo = hoy.AddDays(-40) },
            new() { LibroId = libros[9].LibroId,  FechaPrestamo = hoy.AddDays(-70) },

            // Devueltos
            new() { LibroId = libros[1].LibroId,  FechaPrestamo = hoy.AddDays(-120), FechaDevolucion = hoy.AddDays(-110) },
            new() { LibroId = libros[2].LibroId,  FechaPrestamo = hoy.AddDays(-95),  FechaDevolucion = hoy.AddDays(-80)  },
            new() { LibroId = libros[4].LibroId,  FechaPrestamo = hoy.AddDays(-60),  FechaDevolucion = hoy.AddDays(-55)  },
            new() { LibroId = libros[6].LibroId,  FechaPrestamo = hoy.AddDays(-50),  FechaDevolucion = hoy.AddDays(-45)  },
            new() { LibroId = libros[7].LibroId,  FechaPrestamo = hoy.AddDays(-35),  FechaDevolucion = hoy.AddDays(-30)  },
            new() { LibroId = libros[8].LibroId,  FechaPrestamo = hoy.AddDays(-20),  FechaDevolucion = hoy.AddDays(-15)  },
            new() { LibroId = libros[10].LibroId, FechaPrestamo = hoy.AddDays(-15),  FechaDevolucion = hoy.AddDays(-12)  }
        };
        await context.Prestamos.AddRangeAsync(prestamos);

        await context.SaveChangesAsync();
    }
}
