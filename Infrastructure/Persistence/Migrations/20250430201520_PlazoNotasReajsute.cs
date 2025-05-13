using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class PlazoNotasReajsute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_grupo_modulo",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "fechafin",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "fechainicio",
                table: "modulo");

            migrationBuilder.AddColumn<DateTime>(
                name: "fechafin",
                table: "grupo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "fechainicio",
                table: "grupo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_grupo_modulo",
                table: "grupo",
                column: "idModulo",
                principalTable: "modulo",
                principalColumn: "idModulo",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_grupo_modulo",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "fechafin",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "fechainicio",
                table: "grupo");

            migrationBuilder.AddColumn<DateTime>(
                name: "fechafin",
                table: "modulo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "fechainicio",
                table: "modulo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_grupo_modulo",
                table: "grupo",
                column: "idModulo",
                principalTable: "modulo",
                principalColumn: "idModulo",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
