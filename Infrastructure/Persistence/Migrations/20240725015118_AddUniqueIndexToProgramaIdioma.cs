using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexToProgramaIdioma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_programaidioma_idprograma",
                table: "programaidioma");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramaIdioma_IdPrograma_IdIdioma",
                table: "programaidioma",
                columns: new[] { "idprograma", "ididioma" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProgramaIdioma_IdPrograma_IdIdioma",
                table: "programaidioma");

            migrationBuilder.CreateIndex(
                name: "IX_programaidioma_idprograma",
                table: "programaidioma",
                column: "idprograma");
        }
    }
}
