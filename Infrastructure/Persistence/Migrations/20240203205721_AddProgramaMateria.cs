using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProgramaMateria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_programa_materia",
                table: "programa");

            migrationBuilder.DropIndex(
                name: "IX_programa_idMateria",
                table: "programa");

            migrationBuilder.DropColumn(
                name: "idMateria",
                table: "programa");

            migrationBuilder.CreateTable(
                name: "ProgramaMateria",
                columns: table => new
                {
                    idPrograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramaMateria", x => new { x.idPrograma, x.idMateria });
                    table.ForeignKey(
                        name: "FK_ProgramaMateria_Materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProgramaMateria_Programa",
                        column: x => x.idPrograma,
                        principalTable: "programa",
                        principalColumn: "idPrograma",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProgramaMateria_idMateria",
                table: "ProgramaMateria",
                column: "idMateria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProgramaMateria");

            migrationBuilder.AddColumn<Guid>(
                name: "idMateria",
                table: "programa",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_programa_idMateria",
                table: "programa",
                column: "idMateria");

            migrationBuilder.AddForeignKey(
                name: "FK_programa_materia",
                table: "programa",
                column: "idMateria",
                principalTable: "materia",
                principalColumn: "idMateria");
        }
    }
}
