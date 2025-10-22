using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class CodigoRegion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "codigoregion",
                table: "persona",
                type: "varchar(30)",
                unicode: false,
                maxLength: 30,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "codigoregion",
                table: "persona");
        }
    }
}
