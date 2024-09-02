using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class quitforeingskeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cursoextraprograma_cursoextra",
                table: "cursoextraprograma");

            migrationBuilder.DropForeignKey(
                name: "FK_cursoextraprograma_programa",
                table: "cursoextraprograma");

            migrationBuilder.DropForeignKey(
                name: "FK_departamento_pais",
                table: "departamento");

            migrationBuilder.DropForeignKey(
                name: "FK_docente_persona",
                table: "docente");

            migrationBuilder.DropForeignKey(
                name: "FK_eleccionIdioma_idioma",
                table: "eleccionIdioma");

            migrationBuilder.DropForeignKey(
                name: "FK_eleccionIdioma_inscripcion",
                table: "eleccionIdioma");

            migrationBuilder.DropForeignKey(
                name: "FK_Estudiante_IdTipoAdmision",
                table: "estudiante");

            migrationBuilder.DropForeignKey(
                name: "FK_grupo_docente",
                table: "grupo");

            migrationBuilder.DropForeignKey(
                name: "FK_grupo_modulo",
                table: "grupo");

            migrationBuilder.DropForeignKey(
                name: "FK_horario_hia",
                table: "horario");

            migrationBuilder.DropForeignKey(
                name: "FK_inscripcion_cursoExtra",
                table: "inscripcion");

            migrationBuilder.DropForeignKey(
                name: "FK_programa_inscripcion",
                table: "inscripcion");

            migrationBuilder.DropForeignKey(
                name: "FK_persona_usuario",
                table: "persona");

            migrationBuilder.DropForeignKey(
                name: "FK_programaidioma_idioma",
                table: "programaidioma");

            migrationBuilder.DropForeignKey(
                name: "FK_programaidioma_programa",
                table: "programaidioma");

            migrationBuilder.DropForeignKey(
                name: "FK_registro_Grupo",
                table: "registro");

            migrationBuilder.DropForeignKey(
                name: "FK_registro_estudiante",
                table: "registro");

            migrationBuilder.DropForeignKey(
                name: "FK_unidad_modulo",
                table: "unidad");

            migrationBuilder.AddForeignKey(
                name: "FK_cursoextraprograma_cursoextra",
                table: "cursoextraprograma",
                column: "idcursoextra",
                principalTable: "CursoExtra",
                principalColumn: "IdCursoExtra",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cursoextraprograma_programa",
                table: "cursoextraprograma",
                column: "idprograma",
                principalTable: "Programa",
                principalColumn: "IdPrograma",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_departamento_pais",
                table: "departamento",
                column: "idpais",
                principalTable: "pais",
                principalColumn: "idpais",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_docente_persona",
                table: "docente",
                column: "idPersona",
                principalTable: "persona",
                principalColumn: "idPersona",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_eleccionIdioma_idioma",
                table: "eleccionIdioma",
                column: "idIdioma",
                principalTable: "idioma",
                principalColumn: "idIdioma",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_eleccionIdioma_inscripcion",
                table: "eleccionIdioma",
                column: "idInscripcion",
                principalTable: "inscripcion",
                principalColumn: "idInscripcion",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiante_IdTipoAdmision",
                table: "estudiante",
                column: "IdTipoAdmision",
                principalTable: "tipoAdmision",
                principalColumn: "idTipoAdmision",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_grupo_docente",
                table: "grupo",
                column: "idDocente",
                principalTable: "docente",
                principalColumn: "idDocente",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_grupo_modulo",
                table: "grupo",
                column: "idModulo",
                principalTable: "modulo",
                principalColumn: "idModulo",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_horario_dia",
                table: "horario",
                column: "idDia",
                principalTable: "dia",
                principalColumn: "idDia",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_inscripcion_cursoExtra",
                table: "inscripcion",
                column: "idCursoExtra",
                principalTable: "CursoExtra",
                principalColumn: "IdCursoExtra");

            migrationBuilder.AddForeignKey(
                name: "FK_programa_inscripcion",
                table: "inscripcion",
                column: "idPrograma",
                principalTable: "Programa",
                principalColumn: "IdPrograma");

            migrationBuilder.AddForeignKey(
                name: "FK_persona_usuario",
                table: "persona",
                column: "usuarioid",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_programaidioma_idioma",
                table: "programaidioma",
                column: "ididioma",
                principalTable: "idioma",
                principalColumn: "idIdioma",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_programaidioma_programa",
                table: "programaidioma",
                column: "idprograma",
                principalTable: "Programa",
                principalColumn: "IdPrograma",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_registro_Grupo",
                table: "registro",
                column: "idgrupo",
                principalTable: "grupo",
                principalColumn: "idGrupo",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_registro_estudiante",
                table: "registro",
                column: "idEstudiante",
                principalTable: "estudiante",
                principalColumn: "idEstudiante");

            migrationBuilder.AddForeignKey(
                name: "FK_unidad_modulo",
                table: "unidad",
                column: "idmodulo",
                principalTable: "modulo",
                principalColumn: "idModulo",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cursoextraprograma_cursoextra",
                table: "cursoextraprograma");

            migrationBuilder.DropForeignKey(
                name: "FK_cursoextraprograma_programa",
                table: "cursoextraprograma");

            migrationBuilder.DropForeignKey(
                name: "FK_departamento_pais",
                table: "departamento");

            migrationBuilder.DropForeignKey(
                name: "FK_docente_persona",
                table: "docente");

            migrationBuilder.DropForeignKey(
                name: "FK_eleccionIdioma_idioma",
                table: "eleccionIdioma");

            migrationBuilder.DropForeignKey(
                name: "FK_eleccionIdioma_inscripcion",
                table: "eleccionIdioma");

            migrationBuilder.DropForeignKey(
                name: "FK_Estudiante_IdTipoAdmision",
                table: "estudiante");

            migrationBuilder.DropForeignKey(
                name: "FK_grupo_docente",
                table: "grupo");

            migrationBuilder.DropForeignKey(
                name: "FK_grupo_modulo",
                table: "grupo");

            migrationBuilder.DropForeignKey(
                name: "FK_horario_dia",
                table: "horario");

            migrationBuilder.DropForeignKey(
                name: "FK_inscripcion_cursoExtra",
                table: "inscripcion");

            migrationBuilder.DropForeignKey(
                name: "FK_programa_inscripcion",
                table: "inscripcion");

            migrationBuilder.DropForeignKey(
                name: "FK_persona_usuario",
                table: "persona");

            migrationBuilder.DropForeignKey(
                name: "FK_programaidioma_idioma",
                table: "programaidioma");

            migrationBuilder.DropForeignKey(
                name: "FK_programaidioma_programa",
                table: "programaidioma");

            migrationBuilder.DropForeignKey(
                name: "FK_registro_Grupo",
                table: "registro");

            migrationBuilder.DropForeignKey(
                name: "FK_registro_estudiante",
                table: "registro");

            migrationBuilder.DropForeignKey(
                name: "FK_unidad_modulo",
                table: "unidad");

            migrationBuilder.AddForeignKey(
                name: "FK_cursoextraprograma_cursoextra",
                table: "cursoextraprograma",
                column: "idcursoextra",
                principalTable: "CursoExtra",
                principalColumn: "IdCursoExtra",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cursoextraprograma_programa",
                table: "cursoextraprograma",
                column: "idprograma",
                principalTable: "Programa",
                principalColumn: "IdPrograma",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_departamento_pais",
                table: "departamento",
                column: "idpais",
                principalTable: "pais",
                principalColumn: "idpais",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_docente_persona",
                table: "docente",
                column: "idPersona",
                principalTable: "persona",
                principalColumn: "idPersona");

            migrationBuilder.AddForeignKey(
                name: "FK_eleccionIdioma_idioma",
                table: "eleccionIdioma",
                column: "idIdioma",
                principalTable: "idioma",
                principalColumn: "idIdioma",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_eleccionIdioma_inscripcion",
                table: "eleccionIdioma",
                column: "idInscripcion",
                principalTable: "inscripcion",
                principalColumn: "idInscripcion",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Estudiante_IdTipoAdmision",
                table: "estudiante",
                column: "IdTipoAdmision",
                principalTable: "tipoAdmision",
                principalColumn: "idTipoAdmision",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_grupo_docente",
                table: "grupo",
                column: "idDocente",
                principalTable: "docente",
                principalColumn: "idDocente",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_grupo_modulo",
                table: "grupo",
                column: "idModulo",
                principalTable: "modulo",
                principalColumn: "idModulo",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_horario_hia",
                table: "horario",
                column: "idDia",
                principalTable: "dia",
                principalColumn: "idDia",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_inscripcion_cursoExtra",
                table: "inscripcion",
                column: "idCursoExtra",
                principalTable: "CursoExtra",
                principalColumn: "IdCursoExtra",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_programa_inscripcion",
                table: "inscripcion",
                column: "idPrograma",
                principalTable: "Programa",
                principalColumn: "IdPrograma",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_persona_usuario",
                table: "persona",
                column: "usuarioid",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_programaidioma_idioma",
                table: "programaidioma",
                column: "ididioma",
                principalTable: "idioma",
                principalColumn: "idIdioma",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_programaidioma_programa",
                table: "programaidioma",
                column: "idprograma",
                principalTable: "Programa",
                principalColumn: "IdPrograma",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_registro_Grupo",
                table: "registro",
                column: "idgrupo",
                principalTable: "grupo",
                principalColumn: "idGrupo",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_registro_estudiante",
                table: "registro",
                column: "idEstudiante",
                principalTable: "estudiante",
                principalColumn: "idEstudiante",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_unidad_modulo",
                table: "unidad",
                column: "idmodulo",
                principalTable: "modulo",
                principalColumn: "idModulo",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
