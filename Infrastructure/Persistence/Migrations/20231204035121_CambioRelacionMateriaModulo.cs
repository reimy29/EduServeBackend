using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CambioRelacionMateriaModulo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_materia_modulo",
                table: "materia");

            migrationBuilder.DropPrimaryKey(
                name: "PK_fecha",
                table: "modulo");

            migrationBuilder.DropIndex(
                name: "IX_materia_idModulo",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "idModulo",
                table: "materia");

            migrationBuilder.RenameColumn(
                name: "idFecha",
                table: "modulo",
                newName: "idModulo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_modulo",
                table: "modulo",
                column: "idModulo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_modulo",
                table: "modulo");

            migrationBuilder.RenameColumn(
                name: "idModulo",
                table: "modulo",
                newName: "idFecha");

            migrationBuilder.AddColumn<Guid>(
                name: "idModulo",
                table: "materia",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_fecha",
                table: "modulo",
                column: "idFecha");

            migrationBuilder.CreateIndex(
                name: "IX_materia_idModulo",
                table: "materia",
                column: "idModulo");

            migrationBuilder.AddForeignKey(
                name: "FK_materia_modulo",
                table: "materia",
                column: "idModulo",
                principalTable: "modulo",
                principalColumn: "idFecha");
        }
    }
}
