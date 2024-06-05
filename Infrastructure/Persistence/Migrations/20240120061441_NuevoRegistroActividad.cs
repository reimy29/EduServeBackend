using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NuevoRegistroActividad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "calificacion");

            migrationBuilder.DropTable(
                name: "materiaActividad");

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "materia",
                type: "nvarchar(15)",
                unicode: false,
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "registro",
                columns: table => new
                {
                    idRegistro = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    fechaInscripcion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    descripcion = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    inscrito = table.Column<bool>(type: "bit", nullable: true),
                    nota = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registro", x => x.idRegistro);
                    table.ForeignKey(
                        name: "FK_registro_estudiante",
                        column: x => x.codEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "codEstudiante");
                    table.ForeignKey(
                        name: "FK_registro_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria");
                });

            migrationBuilder.CreateTable(
                name: "registroActividad",
                columns: table => new
                {
                    idRegistroActividad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idActividad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idRegistro = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registroActividad", x => x.idRegistroActividad);
                    table.ForeignKey(
                        name: "FK_registroActividad_actividad",
                        column: x => x.idActividad,
                        principalTable: "actividad",
                        principalColumn: "idActividad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_registroActividad_registro",
                        column: x => x.idRegistro,
                        principalTable: "registro",
                        principalColumn: "idRegistro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_registro_codEstudiante",
                table: "registro",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_registro_idMateria",
                table: "registro",
                column: "idMateria");

            migrationBuilder.CreateIndex(
                name: "IX_actividad_registroActividad",
                table: "registroActividad",
                column: "idActividad");

            migrationBuilder.CreateIndex(
                name: "IX_registro_registroActividad",
                table: "registroActividad",
                column: "idRegistro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "registroActividad");

            migrationBuilder.DropTable(
                name: "registro");

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "materia",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldUnicode: false,
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "calificacion",
                columns: table => new
                {
                    idCalificacion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    descripcion = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    fechaInscripcion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    inscrito = table.Column<bool>(type: "bit", nullable: true),
                    nota = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calificacion", x => x.idCalificacion);
                    table.ForeignKey(
                        name: "FK_calificacion_estudiante",
                        column: x => x.codEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "codEstudiante");
                    table.ForeignKey(
                        name: "FK_calificacion_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria");
                });

            migrationBuilder.CreateTable(
                name: "materiaActividad",
                columns: table => new
                {
                    idMateriaActividad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    idActividad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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
                name: "IX_calificacion_codEstudiante",
                table: "calificacion",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_calificacion_idMateria",
                table: "calificacion",
                column: "idMateria");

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
    }
}
