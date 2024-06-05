using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EliminandoIndicesDocenteMateria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_docenteMateria_idGrupo1",
                table: "docenteMateria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_docenteMateria_idGrupo1",
                table: "docenteMateria",
                column: "idGrupo");
        }
    }
}
