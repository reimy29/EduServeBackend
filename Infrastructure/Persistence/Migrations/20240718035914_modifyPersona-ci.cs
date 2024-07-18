using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class modifyPersonaci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UQ_persona",
                table: "persona");

            migrationBuilder.RenameColumn(
                name: "Ci",
                table: "persona",
                newName: "ci");

            migrationBuilder.AlterColumn<string>(
                name: "ci",
                table: "persona",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ci",
                table: "persona",
                newName: "Ci");

            migrationBuilder.AlterColumn<string>(
                name: "Ci",
                table: "persona",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "UQ_persona",
                table: "persona",
                column: "Ci",
                unique: true,
                filter: "[Ci] IS NOT NULL");
        }
    }
}
