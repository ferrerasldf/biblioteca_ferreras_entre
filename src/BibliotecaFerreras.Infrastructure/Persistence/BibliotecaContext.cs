using BibliotecaFerreras.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaFerreras.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core. Aquí vive el mapeo de las tablas: los nombres de columna
/// coinciden con los del documento (autor_id, año_publicacion, fecha_devolucion...)
/// aunque en C# se usen identificadores sin ñ ni tildes por comodidad.
/// </summary>
public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
    {
    }

    public DbSet<Autor> Autores => Set<Autor>();
    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Autores ----------
        modelBuilder.Entity<Autor>(e =>
        {
            e.ToTable("Autores");
            e.HasKey(a => a.AutorId);
            e.Property(a => a.AutorId).HasColumnName("autor_id").ValueGeneratedOnAdd();
            e.Property(a => a.Nombre).HasColumnName("nombre").IsRequired().HasMaxLength(150);
            e.Property(a => a.Nacionalidad).HasColumnName("nacionalidad").IsRequired().HasMaxLength(100);

            // Nombre sin duplicados: evita autores repetidos por error
            e.HasIndex(a => a.Nombre).IsUnique();
        });

        // ---------- Libros ----------
        modelBuilder.Entity<Libro>(e =>
        {
            e.ToTable("Libros");
            e.HasKey(l => l.LibroId);
            e.Property(l => l.LibroId).HasColumnName("libro_id").ValueGeneratedOnAdd();
            e.Property(l => l.Titulo).HasColumnName("titulo").IsRequired().HasMaxLength(250);
            e.Property(l => l.AutorId).HasColumnName("autor_id").IsRequired();
            e.Property(l => l.AnioPublicacion).HasColumnName("año_publicacion").IsRequired();
            e.Property(l => l.Genero).HasColumnName("genero").HasMaxLength(100);

            // Índice para el extra "consulta combinada por género/año/autor"
            e.HasIndex(l => new { l.Genero, l.AnioPublicacion });

            e.HasOne(l => l.Autor)
             .WithMany(a => a.Libros)
             .HasForeignKey(l => l.AutorId)
             .OnDelete(DeleteBehavior.Restrict)   // no borra en cascada: el examen pide control manual
             .HasConstraintName("fk_libros_autores");
        });

        // ---------- Prestamos ----------
        modelBuilder.Entity<Prestamo>(e =>
        {
            e.ToTable("Prestamos");
            e.HasKey(p => p.PrestamoId);
            e.Property(p => p.PrestamoId).HasColumnName("prestamo_id").ValueGeneratedOnAdd();
            e.Property(p => p.LibroId).HasColumnName("libro_id").IsRequired();
            e.Property(p => p.FechaPrestamo).HasColumnName("fecha_prestamo").IsRequired();
            e.Property(p => p.FechaDevolucion).HasColumnName("fecha_devolucion");

            // Índice parcial (filtrado) para GET /prestamos/no-devueltos.
            // Se define aquí para que lo genere la migración; el análisis antes/después
            // está en docs/optimizacion.md.
            e.HasIndex(p => p.FechaDevolucion)
             .HasDatabaseName("IX_Prestamos_fecha_devolucion");

            e.HasOne(p => p.Libro)
             .WithMany(l => l.Prestamos)
             .HasForeignKey(p => p.LibroId)
             .OnDelete(DeleteBehavior.Restrict)
             .HasConstraintName("fk_prestamos_libros");
        });
    }
}
