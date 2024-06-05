using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RestableciendoMateriaModulo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "idModulo",
                table: "materia",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_materia_idModulo",
                table: "materia",
                column: "idModulo");

            migrationBuilder.AddForeignKey(
                name: "FK_materia_modulo",
                table: "materia",
                column: "idModulo",
                principalTable: "modulo",
                principalColumn: "idModulo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_materia_modulo",
                table: "materia");

            migrationBuilder.DropIndex(
                name: "IX_materia_idModulo",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "idModulo",
                table: "materia");
        }
    }
}
