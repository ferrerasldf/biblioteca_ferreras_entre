using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BibliotecaFerreras.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Autores",
                columns: table => new
                {
                    autor_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    nacionalidad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autores", x => x.autor_id);
                });

            migrationBuilder.CreateTable(
                name: "Libros",
                columns: table => new
                {
                    libro_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    titulo = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    autor_id = table.Column<int>(type: "integer", nullable: false),
                    anio_publicacion = table.Column<int>(type: "integer", nullable: false),
                    genero = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Libros", x => x.libro_id);
                    table.ForeignKey(
                        name: "fk_libros_autores",
                        column: x => x.autor_id,
                        principalTable: "Autores",
                        principalColumn: "autor_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prestamos",
                columns: table => new
                {
                    prestamo_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    libro_id = table.Column<int>(type: "integer", nullable: false),
                    fecha_prestamo = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_devolucion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestamos", x => x.prestamo_id);
                    table.ForeignKey(
                        name: "fk_prestamos_libros",
                        column: x => x.libro_id,
                        principalTable: "Libros",
                        principalColumn: "libro_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Autores_nombre",
                table: "Autores",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Libros_autor_id",
                table: "Libros",
                column: "autor_id");

            migrationBuilder.CreateIndex(
                name: "IX_Libros_genero_anio_publicacion",
                table: "Libros",
                columns: new[] { "genero", "anio_publicacion" });

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_fecha_devolucion",
                table: "Prestamos",
                column: "fecha_devolucion");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_libro_id",
                table: "Prestamos",
                column: "libro_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Prestamos");

            migrationBuilder.DropTable(
                name: "Libros");

            migrationBuilder.DropTable(
                name: "Autores");
        }
    }
}
