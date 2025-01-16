using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tipoAsistencia",
                columns: table => new
                {
                    idTipoAsistencia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    sigla = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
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
                    table.PrimaryKey("PK_tipoAsistencia", x => x.idTipoAsistencia);
                });

            migrationBuilder.CreateTable(
                name: "asistencia",
                columns: table => new
                {
                    idAsistencia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fechaasistencia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    idtipoasistencia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idregistro = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoAsistenciaIdTipoAsistencia = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_Asistencia", x => x.idAsistencia);
                    table.ForeignKey(
                        name: "FK_Asistencia_Registro",
                        column: x => x.idregistro,
                        principalTable: "registro",
                        principalColumn: "idregistro",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Asistencia_TipoAsistencia",
                        column: x => x.idtipoasistencia,
                        principalTable: "tipoAsistencia",
                        principalColumn: "idTipoAsistencia",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_asistencia_tipoAsistencia_TipoAsistenciaIdTipoAsistencia",
                        column: x => x.TipoAsistenciaIdTipoAsistencia,
                        principalTable: "tipoAsistencia",
                        principalColumn: "idTipoAsistencia");
                });

            migrationBuilder.CreateIndex(
                name: "IX_asistencia_idregistro",
                table: "asistencia",
                column: "idregistro");

            migrationBuilder.CreateIndex(
                name: "IX_asistencia_idtipoasistencia",
                table: "asistencia",
                column: "idtipoasistencia");

            migrationBuilder.CreateIndex(
                name: "IX_asistencia_TipoAsistenciaIdTipoAsistencia",
                table: "asistencia",
                column: "TipoAsistenciaIdTipoAsistencia");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asistencia");

            migrationBuilder.DropTable(
                name: "tipoAsistencia");
        }
    }
}
