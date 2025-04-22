using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class AddEstaCongeladoToRegistro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "congelado",
                table: "registro",
                newName: "tipoCongelacion");

            migrationBuilder.AddColumn<bool>(
                name: "estacongelado",
                table: "registro",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "estacongelado",
                table: "registro");

            migrationBuilder.RenameColumn(
                name: "tipoCongelacion",
                table: "registro",
                newName: "congelado");
        }
    }
}
