using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class RegistroFechaEstado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "fechacongelado",
                table: "registro",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "fechareprobado",
                table: "registro",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fechacongelado",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "fechareprobado",
                table: "registro");
        }
    }
}
