using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class ModuloV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "plazonotas",
                columns: table => new
                {
                    idPlazoNotas = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idgrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idDocente = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsExtension = table.Column<bool>(type: "bit", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plazoNotas", x => x.idPlazoNotas);
                    table.ForeignKey(
                        name: "FK_plazonotas_docente_idDocente",
                        column: x => x.idDocente,
                        principalTable: "docente",
                        principalColumn: "idDocente",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_plazonotas_grupo_idgrupo",
                        column: x => x.idgrupo,
                        principalTable: "grupo",
                        principalColumn: "idGrupo");
                });

            migrationBuilder.CreateIndex(
                name: "IX_plazonotas_idDocente",
                table: "plazonotas",
                column: "idDocente");

            migrationBuilder.CreateIndex(
                name: "IX_plazonotas_idgrupo",
                table: "plazonotas",
                column: "idgrupo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "plazonotas");

            migrationBuilder.DropColumn(
                name: "fechafin",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "fechainicio",
                table: "modulo");
        }
    }
}
