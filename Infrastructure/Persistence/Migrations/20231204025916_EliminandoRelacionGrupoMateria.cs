using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EliminandoRelacionGrupoMateria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_materia_grupo_IdGrupoNavigationIdGrupo",
                table: "materia");

            migrationBuilder.DropIndex(
                name: "IX_materia_IdGrupoNavigationIdGrupo",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "IdGrupo",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "IdGrupoNavigationIdGrupo",
                table: "materia");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "IdGrupo",
                table: "materia",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "IdGrupoNavigationIdGrupo",
                table: "materia",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_materia_IdGrupoNavigationIdGrupo",
                table: "materia",
                column: "IdGrupoNavigationIdGrupo");

            migrationBuilder.AddForeignKey(
                name: "FK_materia_grupo_IdGrupoNavigationIdGrupo",
                table: "materia",
                column: "IdGrupoNavigationIdGrupo",
                principalTable: "grupo",
                principalColumn: "idGrupo");
        }
    }
}
