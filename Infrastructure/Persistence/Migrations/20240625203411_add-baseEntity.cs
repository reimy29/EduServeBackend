using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addbaseEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "tipo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "tipo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "tipo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "tipo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "tipo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "tipo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "tipo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "registroActividad",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "registroActividad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "registroActividad",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "registroActividad",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "registroActividad",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "registroActividad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "registroActividad",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "registro",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "registro",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "registro",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "registro",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "registro",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "registro",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "registro",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "ProgramaMateria",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "ProgramaMateria",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "ProgramaMateria",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "ProgramaMateria",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "ProgramaMateria",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "ProgramaMateria",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "ProgramaMateria",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "programa",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "programa",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "programa",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "programa",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "programa",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "programa",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "programa",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "personalApoyo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "personalApoyo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "personalApoyo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "personalApoyo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "personalApoyo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "personalApoyo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "personalApoyo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "persona",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "persona",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "persona",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "persona",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "persona",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "persona",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "persona",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "pago",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "pago",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "pago",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "pago",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "pago",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "pago",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "pago",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "modulo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "modulo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "modulo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "modulo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "modulo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "modulo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "modulo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "matricula",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "matricula",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "matricula",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "matricula",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "matricula",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "matricula",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "matricula",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "materia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "materia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "materia",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "materia",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "materia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "materia",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "materia",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "grupo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "grupo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "grupo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "grupo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "grupo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "grupo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "grupo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "estudiante",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "estudiante",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "estudiante",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "estudiante",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "estudiante",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "estudiante",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "estudiante",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "docenteMateria",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "docenteMateria",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "docenteMateria",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "docenteMateria",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "docenteMateria",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "docenteMateria",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "docenteMateria",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "docente",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "docente",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "docente",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "docente",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "docente",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "docente",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "docente",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "detallePago",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "detallePago",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "detallePago",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "detallePago",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "detallePago",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "detallePago",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "detallePago",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "categoria",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "categoria",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "categoria",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "categoria",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "categoria",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "categoria",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "categoria",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "asistenciaEstudiante",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "asistenciaEstudiante",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "asistenciaEstudiante",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "asistenciaEstudiante",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "asistenciaEstudiante",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "asistenciaEstudiante",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "asistenciaEstudiante",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualizadoEn",
                table: "actividad",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "actividad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreadoEn",
                table: "actividad",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "actividad",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EliminadoEn",
                table: "actividad",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EliminadoPor",
                table: "actividad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "actividad",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "tipo");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "tipo");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "tipo");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "tipo");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "tipo");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "tipo");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "tipo");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "registroActividad");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "registroActividad");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "registroActividad");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "registroActividad");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "registroActividad");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "registroActividad");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "registroActividad");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "registro");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "ProgramaMateria");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "ProgramaMateria");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "ProgramaMateria");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "ProgramaMateria");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "ProgramaMateria");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "ProgramaMateria");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "ProgramaMateria");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "programa");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "programa");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "programa");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "programa");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "programa");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "programa");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "programa");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "personalApoyo");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "personalApoyo");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "personalApoyo");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "personalApoyo");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "personalApoyo");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "personalApoyo");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "personalApoyo");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "pago");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "pago");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "pago");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "pago");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "pago");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "pago");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "pago");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "modulo");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "matricula");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "matricula");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "matricula");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "matricula");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "matricula");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "matricula");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "matricula");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "materia");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "grupo");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "estudiante");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "docenteMateria");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "docenteMateria");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "docenteMateria");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "docenteMateria");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "docenteMateria");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "docenteMateria");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "docenteMateria");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "docente");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "docente");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "docente");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "docente");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "docente");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "docente");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "docente");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "detallePago");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "detallePago");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "detallePago");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "detallePago");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "detallePago");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "detallePago");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "detallePago");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "categoria");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "categoria");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "categoria");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "categoria");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "categoria");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "categoria");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "categoria");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "asistenciaEstudiante");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "asistenciaEstudiante");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "asistenciaEstudiante");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "asistenciaEstudiante");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "asistenciaEstudiante");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "asistenciaEstudiante");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "asistenciaEstudiante");

            migrationBuilder.DropColumn(
                name: "ActualizadoEn",
                table: "actividad");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "actividad");

            migrationBuilder.DropColumn(
                name: "CreadoEn",
                table: "actividad");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "actividad");

            migrationBuilder.DropColumn(
                name: "EliminadoEn",
                table: "actividad");

            migrationBuilder.DropColumn(
                name: "EliminadoPor",
                table: "actividad");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "actividad");
        }
    }
}
