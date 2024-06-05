using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregandoActividadMateria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_actividad_materia",
                table: "actividad");

            migrationBuilder.DropIndex(
                name: "IX_actividad_materia",
                table: "actividad");

            migrationBuilder.DropColumn(
                name: "idMateria",
                table: "actividad");

            migrationBuilder.AddColumn<DateTime>(
                name: "fechaInscripcion",
                table: "calificacion",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "materiaActividad",
                columns: table => new
                {
                    idMateriaActividad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idActividad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materiaActividad", x => x.idMateriaActividad);
                    table.ForeignKey(
                        name: "FK_materiaActividad_actividad",
                        column: x => x.idActividad,
                        principalTable: "actividad",
                        principalColumn: "idActividad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_materiaActividad_estudiante",
                        column: x => x.codEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "codEstudiante",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_materiaActividad_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_actividad_materiaActividad",
                table: "materiaActividad",
                column: "idActividad");

            migrationBuilder.CreateIndex(
                name: "IX_estudiante_materiaActividad",
                table: "materiaActividad",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_materia_materiaActividad",
                table: "materiaActividad",
                column: "idMateria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "materiaActividad");

            migrationBuilder.DropColumn(
                name: "fechaInscripcion",
                table: "calificacion");

            migrationBuilder.AddColumn<Guid>(
                name: "idMateria",
                table: "actividad",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_actividad_materia",
                table: "actividad",
                column: "idMateria");

            migrationBuilder.AddForeignKey(
                name: "FK_actividad_materia",
                table: "actividad",
                column: "idActividad",
                principalTable: "materia",
                principalColumn: "idMateria",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
