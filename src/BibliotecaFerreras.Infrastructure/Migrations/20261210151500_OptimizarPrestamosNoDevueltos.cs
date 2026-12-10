using BibliotecaFerreras.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BibliotecaFerreras.Infrastructure.Migrations;

/// <summary>
/// Indice para GET /prestamos/no-devueltos.
///
/// Por que un indice parcial (filtrado):
///   * La consulta solo pide los prestamos con fecha_devolucion IS NULL, que en
///     este conjunto son el 25% de las filas. Un indice normal obligaria a
///     recorrer todas las claves y comprobar despues si la fila cumple.
///   * Al incluir la condicion en el propio indice, el indice solo contiene las
///     filas que interesan y es mucho mas pequeno.
///   * Ademas se usa INCLUDE para que el filtro se resuelva solo leyendo el
///     indice (Index-Only Scan) sin volver a la tabla.
///
/// El analisis antes/despues esta en docs/diagnostico/.
/// </summary>
[DbContext(typeof(BibliotecaContext))]
[Migration("20261210151500_OptimizarPrestamosNoDevueltos")]
public partial class OptimizarPrestamosNoDevueltos : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE INDEX "IX_Prestamos_no_devueltos"
                ON "Prestamos" (fecha_devolucion, libro_id)
                INCLUDE (fecha_prestamo)
                WHERE fecha_devolucion IS NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP INDEX IF EXISTS "IX_Prestamos_no_devueltos";""");
    }
}
