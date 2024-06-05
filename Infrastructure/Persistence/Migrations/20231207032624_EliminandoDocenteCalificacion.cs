using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EliminandoDocenteCalificacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_calificacion_docente",
                table: "calificacion");

            migrationBuilder.DropIndex(
                name: "IX_calificacion_codDocente",
                table: "calificacion");

            migrationBuilder.DropColumn(
                name: "codDocente",
                table: "calificacion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "codDocente",
                table: "calificacion",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_calificacion_codDocente",
                table: "calificacion",
                column: "codDocente");

            migrationBuilder.AddForeignKey(
                name: "FK_calificacion_docente",
                table: "calificacion",
                column: "codDocente",
                principalTable: "docente",
                principalColumn: "codDocente");
        }
    }
}
