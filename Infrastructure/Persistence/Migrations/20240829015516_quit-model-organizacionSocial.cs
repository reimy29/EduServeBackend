using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    public partial class quitmodelorganizacionSocial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop foreign keys and indexes
            migrationBuilder.DropForeignKey(
                name: "FK_modulo_eleccionIdioma",
                table: "eleccionIdioma");

            migrationBuilder.DropForeignKey(
                name: "FK_Estudiante_OrganizacionSocial",
                table: "estudiante");

            migrationBuilder.DropIndex(
                name: "IX_persona_usuarioid",
                table: "persona");

            // Drop the organizacionSocial table
            migrationBuilder.DropTable(
                name: "organizacionSocial");

            // Drop column idOrganizacionSocial from estudiante
            migrationBuilder.DropIndex(
                name: "IX_estudiante_idOrganizacionSocial",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "idOrganizacionSocial",
                table: "estudiante");

            // Alter the usuarioid column in persona table
            migrationBuilder.AlterColumn<string>(
                name: "usuarioid",
                table: "persona",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            // Add a new column in estudiante table
            migrationBuilder.AddColumn<string>(
                name: "OrganizacionSocial",
                table: "estudiante",
                type: "nvarchar(max)",
                nullable: true);

            // Recreate the foreign key for eleccionIdioma
            migrationBuilder.AddForeignKey(
                name: "FK_modulo_eleccionIdioma",
                table: "eleccionIdioma",
                column: "idModulo",
                principalTable: "modulo",
                principalColumn: "idModulo",
                onDelete: ReferentialAction.Cascade);

            // Recreate the index on persona table
            migrationBuilder.CreateIndex(
                name: "IX_persona_usuarioid",
                table: "persona",
                column: "usuarioid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert the changes made in the Up method

            migrationBuilder.DropForeignKey(
                name: "FK_modulo_eleccionIdioma",
                table: "eleccionIdioma");

            migrationBuilder.DropColumn(
                name: "OrganizacionSocial",
                table: "estudiante");

            migrationBuilder.AlterColumn<string>(
                name: "usuarioid",
                table: "persona",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "idOrganizacionSocial",
                table: "estudiante",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "organizacionSocial",
                columns: table => new
                {
                    idOrganizacionSocial = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organizacionSocial", x => x.idOrganizacionSocial);
                });

            migrationBuilder.CreateIndex(
                name: "IX_estudiante_idOrganizacionSocial",
                table: "estudiante",
                column: "idOrganizacionSocial");

            migrationBuilder.CreateIndex(
                name: "IX_persona_usuarioid",
                table: "persona",
                column: "usuarioid");

            migrationBuilder.AddForeignKey(
                name: "FK_modulo_eleccionIdioma",
                table: "eleccionIdioma",
                column: "idModulo",
                principalTable: "modulo",
                principalColumn: "idModulo",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiante_OrganizacionSocial",
                table: "estudiante",
                column: "idOrganizacionSocial",
                principalTable: "organizacionSocial",
                principalColumn: "idOrganizacionSocial",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
