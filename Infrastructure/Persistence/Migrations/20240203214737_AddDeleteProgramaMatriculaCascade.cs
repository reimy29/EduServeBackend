using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDeleteProgramaMatriculaCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_matricula_programa",
                table: "matricula");

            migrationBuilder.AddForeignKey(
                name: "FK_matricula_programa",
                table: "matricula",
                column: "idPrograma",
                principalTable: "programa",
                principalColumn: "idPrograma",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_matricula_programa",
                table: "matricula");

            migrationBuilder.AddForeignKey(
                name: "FK_matricula_programa",
                table: "matricula",
                column: "idPrograma",
                principalTable: "programa",
                principalColumn: "idPrograma");
        }
    }
}
