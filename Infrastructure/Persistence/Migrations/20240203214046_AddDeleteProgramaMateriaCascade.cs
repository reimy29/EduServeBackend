using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDeleteProgramaMateriaCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asistenciaEstudiante_materia",
                table: "asistenciaEstudiante");

            migrationBuilder.DropForeignKey(
                name: "FK_detallePago_materia",
                table: "detallePago");

            migrationBuilder.DropForeignKey(
                name: "FK_estudiante_programa",
                table: "estudiante");

            migrationBuilder.DropForeignKey(
                name: "FK_registro_materia",
                table: "registro");

            migrationBuilder.AddForeignKey(
                name: "FK_asistenciaEstudiante_materia",
                table: "asistenciaEstudiante",
                column: "idMateria",
                principalTable: "materia",
                principalColumn: "idMateria",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_detallePago_materia",
                table: "detallePago",
                column: "idMateria",
                principalTable: "materia",
                principalColumn: "idMateria",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_estudiante_programa",
                table: "estudiante",
                column: "idPrograma",
                principalTable: "programa",
                principalColumn: "idPrograma",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_registro_materia",
                table: "registro",
                column: "idMateria",
                principalTable: "materia",
                principalColumn: "idMateria",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_asistenciaEstudiante_materia",
                table: "asistenciaEstudiante");

            migrationBuilder.DropForeignKey(
                name: "FK_detallePago_materia",
                table: "detallePago");

            migrationBuilder.DropForeignKey(
                name: "FK_estudiante_programa",
                table: "estudiante");

            migrationBuilder.DropForeignKey(
                name: "FK_registro_materia",
                table: "registro");

            migrationBuilder.AddForeignKey(
                name: "FK_asistenciaEstudiante_materia",
                table: "asistenciaEstudiante",
                column: "idMateria",
                principalTable: "materia",
                principalColumn: "idMateria");

            migrationBuilder.AddForeignKey(
                name: "FK_detallePago_materia",
                table: "detallePago",
                column: "idMateria",
                principalTable: "materia",
                principalColumn: "idMateria");

            migrationBuilder.AddForeignKey(
                name: "FK_estudiante_programa",
                table: "estudiante",
                column: "idPrograma",
                principalTable: "programa",
                principalColumn: "idPrograma");

            migrationBuilder.AddForeignKey(
                name: "FK_registro_materia",
                table: "registro",
                column: "idMateria",
                principalTable: "materia",
                principalColumn: "idMateria");
        }
    }
}
