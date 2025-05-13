using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class CorregirRelacionNotificacionEstudiante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "IdEstudiante",
                table: "Notificacion",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notificacion_IdEstudiante",
                table: "Notificacion",
                column: "IdEstudiante");

            migrationBuilder.AddForeignKey(
                name: "FK_Notificacion_estudiante_IdEstudiante",
                table: "Notificacion",
                column: "IdEstudiante",
                principalTable: "estudiante",
                principalColumn: "idEstudiante");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notificacion_estudiante_IdEstudiante",
                table: "Notificacion");

            migrationBuilder.DropIndex(
                name: "IX_Notificacion_IdEstudiante",
                table: "Notificacion");

            migrationBuilder.DropColumn(
                name: "IdEstudiante",
                table: "Notificacion");
        }
    }
}
