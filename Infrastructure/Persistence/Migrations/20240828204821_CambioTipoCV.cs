using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class CambioTipoCV : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estudiante_OrganizacionSocial",
                table: "estudiante");

            migrationBuilder.DropTable(
                name: "organizacionSocial");

            migrationBuilder.DropIndex(
                name: "IX_estudiante_idOrganizacionSocial",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "idOrganizacionSocial",
                table: "estudiante");

            migrationBuilder.RenameColumn(
                name: "nombreCompleto",
                table: "persona",
                newName: "nombre");

            migrationBuilder.AddColumn<string>(
                name: "apellido",
                table: "persona",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "organizacion_social",
                table: "estudiante",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<byte[]>(
               name: "cv_temp",
               table: "docente",
               type: "varbinary(max)",
               nullable: true);

            // Ejecuta SQL para convertir datos y renombrar la columna
            migrationBuilder.Sql(@"
                -- Convierte los datos existentes de varchar a varbinary(max)
                UPDATE docente
                SET cv_temp = CONVERT(varbinary(max), cv);

                -- Elimina la columna original
                ALTER TABLE docente
                DROP COLUMN cv;

                -- Renombra la columna temporal
                EXEC sp_rename 'docente.cv_temp', 'cv', 'COLUMN';
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "apellido",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "organizacion_social",
                table: "estudiante");

            migrationBuilder.RenameColumn(
                name: "nombre",
                table: "persona",
                newName: "nombreCompleto");

            migrationBuilder.AddColumn<Guid>(
                name: "idOrganizacionSocial",
                table: "estudiante",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "cv",
                table: "docente",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)",
                oldNullable: true);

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
