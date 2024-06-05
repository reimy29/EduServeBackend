using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProgramaMateriaCascadeEstudiante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_estudiante_programa",
                table: "estudiante");

            migrationBuilder.AddForeignKey(
                name: "FK_estudiante_programa",
                table: "estudiante",
                column: "idPrograma",
                principalTable: "programa",
                principalColumn: "idPrograma");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_estudiante_programa",
                table: "estudiante");

            migrationBuilder.AddForeignKey(
                name: "FK_estudiante_programa",
                table: "estudiante",
                column: "idPrograma",
                principalTable: "programa",
                principalColumn: "idPrograma",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
