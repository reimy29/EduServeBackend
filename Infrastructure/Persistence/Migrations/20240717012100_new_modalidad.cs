using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class new_modalidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "modalidad",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "modalidad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "modalidad",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "modalidad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "modalidad",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "modalidad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "modalidad",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "modalidad");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "modalidad");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "modalidad");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "modalidad");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "modalidad");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "modalidad");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "modalidad");
        }
    }
}
