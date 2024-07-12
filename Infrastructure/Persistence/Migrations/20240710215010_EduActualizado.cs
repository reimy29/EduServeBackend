using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class EduActualizado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CursoExtra",
                columns: table => new
                {
                    IdCursoExtra = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    horainicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    horafin = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CursoExtra", x => x.IdCursoExtra);
                });

            migrationBuilder.CreateTable(
                name: "dia",
                columns: table => new
                {
                    idDia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombreDia = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dia", x => x.idDia);
                });

            migrationBuilder.CreateTable(
                name: "idioma",
                columns: table => new
                {
                    idIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_idioma", x => x.idIdioma);
                });

            migrationBuilder.CreateTable(
                name: "modalidad",
                columns: table => new
                {
                    idmodalidad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modalidad", x => x.idmodalidad);
                });

            migrationBuilder.CreateTable(
                name: "nivel",
                columns: table => new
                {
                    idNivel = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nivel", x => x.idNivel);
                });

            migrationBuilder.CreateTable(
                name: "Programa",
                columns: table => new
                {
                    IdPrograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    duracion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    totalprecio = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programa", x => x.IdPrograma);
                });

            migrationBuilder.CreateTable(
                name: "turno",
                columns: table => new
                {
                    idTurno = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_turno", x => x.idTurno);
                });

            migrationBuilder.CreateTable(
                name: "docenteidioma",
                columns: table => new
                {
                    iddocenteidioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idpersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ididioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_docenteidioma", x => x.iddocenteidioma);
                    table.ForeignKey(
                        name: "FK_docenteidioma_docente",
                        column: x => x.idpersona,
                        principalTable: "docente",
                        principalColumn: "idPersona",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_docenteidioma_idioma",
                        column: x => x.ididioma,
                        principalTable: "idioma",
                        principalColumn: "idIdioma",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "modulo",
                columns: table => new
                {
                    idModulo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    fechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    fechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    estado = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    idIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idNivel = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modulo", x => x.idModulo);
                    table.ForeignKey(
                        name: "FK_modulo_idioma",
                        column: x => x.idIdioma,
                        principalTable: "idioma",
                        principalColumn: "idIdioma",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_nivel_modulo",
                        column: x => x.idNivel,
                        principalTable: "nivel",
                        principalColumn: "idNivel",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cursoextraprograma",
                columns: table => new
                {
                    idcursoextraprograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idcursoextra = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idprograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cursoextraprograma", x => x.idcursoextraprograma);
                    table.ForeignKey(
                        name: "FK_cursoextraprograma_cursoextra",
                        column: x => x.idcursoextra,
                        principalTable: "CursoExtra",
                        principalColumn: "IdCursoExtra",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cursoextraprograma_programa",
                        column: x => x.idprograma,
                        principalTable: "Programa",
                        principalColumn: "IdPrograma",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Inscripcion",
                columns: table => new
                {
                    IdInscripcion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fechainscripcion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    metodopago = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    descripcion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    idprograma = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idpersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idcursoextra = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscripcion", x => x.IdInscripcion);
                    table.ForeignKey(
                        name: "FK_cursoextra_inscripcion",
                        column: x => x.idcursoextra,
                        principalTable: "CursoExtra",
                        principalColumn: "IdCursoExtra",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inscripcion_estudiante",
                        column: x => x.idpersona,
                        principalTable: "estudiante",
                        principalColumn: "idPersona",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_programa_inscripcion",
                        column: x => x.idprograma,
                        principalTable: "Programa",
                        principalColumn: "IdPrograma",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "programaidioma",
                columns: table => new
                {
                    idprogramaidioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idprograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ididioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_programaidioma", x => x.idprogramaidioma);
                    table.ForeignKey(
                        name: "FK_programaidioma_idioma",
                        column: x => x.ididioma,
                        principalTable: "idioma",
                        principalColumn: "idIdioma",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_programaidioma_programa",
                        column: x => x.idprograma,
                        principalTable: "Programa",
                        principalColumn: "IdPrograma",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Grupo",
                columns: table => new
                {
                    IdGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    gruponombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    cupos = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    cuentazoom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    contraseña = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    nombreauxiliar = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    celularauxiliar = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    idmodulo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idpersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idmodalidad = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupo", x => x.IdGrupo);
                    table.ForeignKey(
                        name: "FK_grupo_docente",
                        column: x => x.idpersona,
                        principalTable: "docente",
                        principalColumn: "idPersona",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_grupo_modulo",
                        column: x => x.idmodulo,
                        principalTable: "modulo",
                        principalColumn: "idModulo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_modalidad_grupo",
                        column: x => x.idmodalidad,
                        principalTable: "modalidad",
                        principalColumn: "idmodalidad",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "unidad",
                columns: table => new
                {
                    idunidad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nrounidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    documento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    idmodulo = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unidad", x => x.idunidad);
                    table.ForeignKey(
                        name: "FK_unidad_modulo",
                        column: x => x.idmodulo,
                        principalTable: "modulo",
                        principalColumn: "idModulo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "eleccionIdioma",
                columns: table => new
                {
                    idEleccionIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idInscripcion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idModulo = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eleccionIdioma", x => x.idEleccionIdioma);
                    table.ForeignKey(
                        name: "FK_eleccionIdioma_idioma",
                        column: x => x.idIdioma,
                        principalTable: "idioma",
                        principalColumn: "idIdioma",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eleccionIdioma_inscripcion",
                        column: x => x.idInscripcion,
                        principalTable: "Inscripcion",
                        principalColumn: "IdInscripcion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_modulo_eleccionIdioma",
                        column: x => x.idModulo,
                        principalTable: "modulo",
                        principalColumn: "idModulo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "grupoturno",
                columns: table => new
                {
                    idGrupoTurno = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idTurno = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupoturno", x => x.idGrupoTurno);
                    table.ForeignKey(
                        name: "FK_grupoturno_grupo",
                        column: x => x.idGrupo,
                        principalTable: "Grupo",
                        principalColumn: "IdGrupo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_grupoturno_turno",
                        column: x => x.idTurno,
                        principalTable: "turno",
                        principalColumn: "idTurno",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "horario",
                columns: table => new
                {
                    idHorario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    horaInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    horaFin = table.Column<TimeSpan>(type: "time", nullable: false),
                    nroAula = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    idGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idDia = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_horario", x => x.idHorario);
                    table.ForeignKey(
                        name: "FK_dia_horario",
                        column: x => x.idDia,
                        principalTable: "dia",
                        principalColumn: "idDia",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_horario_grupo",
                        column: x => x.idGrupo,
                        principalTable: "Grupo",
                        principalColumn: "IdGrupo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "registro",
                columns: table => new
                {
                    idregistro = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fecharegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    estado = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    notafinal = table.Column<float>(type: "real", nullable: false),
                    totalprecio = table.Column<float>(type: "real", nullable: false),
                    idgrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idpersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registro", x => x.idregistro);
                    table.ForeignKey(
                        name: "FK_registro_estudiante",
                        column: x => x.idpersona,
                        principalTable: "estudiante",
                        principalColumn: "idPersona",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registro_grupo",
                        column: x => x.idgrupo,
                        principalTable: "Grupo",
                        principalColumn: "IdGrupo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cursoextraprograma_idcursoextra",
                table: "cursoextraprograma",
                column: "idcursoextra");

            migrationBuilder.CreateIndex(
                name: "IX_cursoextraprograma_idprograma",
                table: "cursoextraprograma",
                column: "idprograma");

            migrationBuilder.CreateIndex(
                name: "IX_dia_idDia",
                table: "dia",
                column: "idDia");

            migrationBuilder.CreateIndex(
                name: "IX_docenteidioma_ididioma",
                table: "docenteidioma",
                column: "ididioma");

            migrationBuilder.CreateIndex(
                name: "IX_docenteidioma_idpersona",
                table: "docenteidioma",
                column: "idpersona");

            migrationBuilder.CreateIndex(
                name: "IX_eleccionIdioma_idEleccionIdioma",
                table: "eleccionIdioma",
                column: "idEleccionIdioma");

            migrationBuilder.CreateIndex(
                name: "IX_eleccionIdioma_idIdioma",
                table: "eleccionIdioma",
                column: "idIdioma");

            migrationBuilder.CreateIndex(
                name: "IX_eleccionIdioma_idInscripcion",
                table: "eleccionIdioma",
                column: "idInscripcion");

            migrationBuilder.CreateIndex(
                name: "IX_eleccionIdioma_idModulo",
                table: "eleccionIdioma",
                column: "idModulo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Grupo_idmodalidad",
                table: "Grupo",
                column: "idmodalidad");

            migrationBuilder.CreateIndex(
                name: "IX_Grupo_idmodulo",
                table: "Grupo",
                column: "idmodulo");

            migrationBuilder.CreateIndex(
                name: "IX_Grupo_idpersona",
                table: "Grupo",
                column: "idpersona");

            migrationBuilder.CreateIndex(
                name: "IX_grupoturno_idGrupo",
                table: "grupoturno",
                column: "idGrupo");

            migrationBuilder.CreateIndex(
                name: "IX_grupoturno_idGrupoTurno",
                table: "grupoturno",
                column: "idGrupoTurno");

            migrationBuilder.CreateIndex(
                name: "IX_grupoturno_idTurno",
                table: "grupoturno",
                column: "idTurno");

            migrationBuilder.CreateIndex(
                name: "IX_horario_idDia",
                table: "horario",
                column: "idDia");

            migrationBuilder.CreateIndex(
                name: "IX_horario_idGrupo",
                table: "horario",
                column: "idGrupo");

            migrationBuilder.CreateIndex(
                name: "IX_horario_idHorario",
                table: "horario",
                column: "idHorario");

            migrationBuilder.CreateIndex(
                name: "IX_idioma_idIdioma",
                table: "idioma",
                column: "idIdioma");

            migrationBuilder.CreateIndex(
                name: "IX_Inscripcion_idcursoextra",
                table: "Inscripcion",
                column: "idcursoextra");

            migrationBuilder.CreateIndex(
                name: "IX_Inscripcion_idpersona",
                table: "Inscripcion",
                column: "idpersona");

            migrationBuilder.CreateIndex(
                name: "IX_Inscripcion_idprograma",
                table: "Inscripcion",
                column: "idprograma");

            migrationBuilder.CreateIndex(
                name: "IX_modulo_idIdioma",
                table: "modulo",
                column: "idIdioma");

            migrationBuilder.CreateIndex(
                name: "IX_modulo_idModulo",
                table: "modulo",
                column: "idModulo");

            migrationBuilder.CreateIndex(
                name: "IX_modulo_idNivel",
                table: "modulo",
                column: "idNivel");

            migrationBuilder.CreateIndex(
                name: "IX_nivel_idNivel",
                table: "nivel",
                column: "idNivel");

            migrationBuilder.CreateIndex(
                name: "IX_programaidioma_ididioma",
                table: "programaidioma",
                column: "ididioma");

            migrationBuilder.CreateIndex(
                name: "IX_programaidioma_idprograma",
                table: "programaidioma",
                column: "idprograma");

            migrationBuilder.CreateIndex(
                name: "IX_registro_idgrupo",
                table: "registro",
                column: "idgrupo");

            migrationBuilder.CreateIndex(
                name: "IX_registro_idpersona",
                table: "registro",
                column: "idpersona");

            migrationBuilder.CreateIndex(
                name: "IX_turno_idTurno",
                table: "turno",
                column: "idTurno");

            migrationBuilder.CreateIndex(
                name: "IX_unidad_idmodulo",
                table: "unidad",
                column: "idmodulo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cursoextraprograma");

            migrationBuilder.DropTable(
                name: "docenteidioma");

            migrationBuilder.DropTable(
                name: "eleccionIdioma");

            migrationBuilder.DropTable(
                name: "grupoturno");

            migrationBuilder.DropTable(
                name: "horario");

            migrationBuilder.DropTable(
                name: "programaidioma");

            migrationBuilder.DropTable(
                name: "registro");

            migrationBuilder.DropTable(
                name: "unidad");

            migrationBuilder.DropTable(
                name: "Inscripcion");

            migrationBuilder.DropTable(
                name: "turno");

            migrationBuilder.DropTable(
                name: "dia");

            migrationBuilder.DropTable(
                name: "Grupo");

            migrationBuilder.DropTable(
                name: "CursoExtra");

            migrationBuilder.DropTable(
                name: "Programa");

            migrationBuilder.DropTable(
                name: "modulo");

            migrationBuilder.DropTable(
                name: "modalidad");

            migrationBuilder.DropTable(
                name: "idioma");

            migrationBuilder.DropTable(
                name: "nivel");
        }
    }
}
