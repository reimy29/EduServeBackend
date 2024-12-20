using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class RegistroPlanillaNotas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "notafinal",
                table: "registro",
                type: "real",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldDefaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "examenbloque1",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "examenbloque2",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "participacionbloque1",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "participacionbloque2",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "promediobloque1",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "promediobloque2",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "puntosextras",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "speakingbloque1",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "speakingbloque2",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "tareasbloque1",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "tareasbloque2",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "writingbloque1",
                table: "registro",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "writingbloque2",
                table: "registro",
                type: "real",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "examenbloque1",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "examenbloque2",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "participacionbloque1",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "participacionbloque2",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "promediobloque1",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "promediobloque2",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "puntosextras",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "speakingbloque1",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "speakingbloque2",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "tareasbloque1",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "tareasbloque2",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "writingbloque1",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "writingbloque2",
                table: "registro");

            migrationBuilder.AlterColumn<int>(
                name: "notafinal",
                table: "registro",
                type: "int",
                nullable: true,
                defaultValue: 0,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);
        }
    }
}
