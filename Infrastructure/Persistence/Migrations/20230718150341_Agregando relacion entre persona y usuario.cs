using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Agregandorelacionentrepersonayusuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FullName",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "usuarioid",
                table: "persona",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_persona_usuarioid",
                table: "persona",
                column: "usuarioid",
                unique: true,
                filter: "[usuarioid] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_persona_AspNetUsers",
                table: "persona",
                column: "usuarioid",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_persona_AspNetUsers",
                table: "persona");

            migrationBuilder.DropIndex(
                name: "IX_persona_usuarioid",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "usuarioid",
                table: "persona");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
