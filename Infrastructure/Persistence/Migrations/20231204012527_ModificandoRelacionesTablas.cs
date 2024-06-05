using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ModificandoRelacionesTablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "codDoc",
                startValue: 100L);

            migrationBuilder.CreateSequence<int>(
                name: "idCodMateria");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "categoria",
                columns: table => new
                {
                    idCategoria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    descripcion = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    precioMensualidad = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoria", x => x.idCategoria);
                });

            migrationBuilder.CreateTable(
                name: "grupo",
                columns: table => new
                {
                    idGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    descripcion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    turno = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    aula = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupo", x => x.idGrupo);
                });

            migrationBuilder.CreateTable(
                name: "modulo",
                columns: table => new
                {
                    idFecha = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    mes = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    semestre = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    anio = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fecha", x => x.idFecha);
                });

            migrationBuilder.CreateTable(
                name: "pago",
                columns: table => new
                {
                    idPago = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    inscripcion = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    metodoPago = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    fechaPago = table.Column<DateTime>(type: "datetime2", nullable: false),
                    monto = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pago", x => x.idPago);
                });

            migrationBuilder.CreateTable(
                name: "persona",
                columns: table => new
                {
                    idPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    nombreCompleto = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    celular = table.Column<long>(type: "bigint", nullable: false),
                    correo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    ci = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    fechaNacimiento = table.Column<DateTime>(type: "date", nullable: false),
                    departamento = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    sexo = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    anioAdmision = table.Column<DateTime>(type: "date", nullable: true),
                    usuarioid = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona", x => x.idPersona);
                });

            migrationBuilder.CreateTable(
                name: "personalApoyo",
                columns: table => new
                {
                    idpersonalApoyo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    numero = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_personalApoyo", x => x.idpersonalApoyo);
                });

            migrationBuilder.CreateTable(
                name: "tipo",
                columns: table => new
                {
                    idTipo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    descripcion = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipo_1", x => x.idTipo);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "materia",
                columns: table => new
                {
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    codigo = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    idModulo = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdGrupoNavigationIdGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materia", x => x.idMateria);
                    table.ForeignKey(
                        name: "FK_materia_grupo_IdGrupoNavigationIdGrupo",
                        column: x => x.IdGrupoNavigationIdGrupo,
                        principalTable: "grupo",
                        principalColumn: "idGrupo");
                    table.ForeignKey(
                        name: "FK_materia_modulo",
                        column: x => x.idModulo,
                        principalTable: "modulo",
                        principalColumn: "idFecha");
                });

            migrationBuilder.CreateTable(
                name: "docente",
                columns: table => new
                {
                    codDocente = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    cv = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    idPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_docente", x => x.codDocente);
                    table.ForeignKey(
                        name: "FK_docente_persona",
                        column: x => x.idPersona,
                        principalTable: "persona",
                        principalColumn: "idPersona");
                });

            migrationBuilder.CreateTable(
                name: "actividad",
                columns: table => new
                {
                    idActividad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    descripcion = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    nota = table.Column<int>(type: "int", nullable: false),
                    ponderacion = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_actividad", x => x.idActividad);
                    table.ForeignKey(
                        name: "FK_actividad_materia",
                        column: x => x.idActividad,
                        principalTable: "materia",
                        principalColumn: "idMateria",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "programa",
                columns: table => new
                {
                    idPrograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idCategoria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    duracion = table.Column<int>(type: "int", nullable: true),
                    totalPrecio = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_programa", x => x.idPrograma);
                    table.ForeignKey(
                        name: "FK_programa_categoria",
                        column: x => x.idCategoria,
                        principalTable: "categoria",
                        principalColumn: "idCategoria");
                    table.ForeignKey(
                        name: "FK_programa_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria");
                });

            migrationBuilder.CreateTable(
                name: "docenteMateria",
                columns: table => new
                {
                    idDocenteMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    codDocente = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    cuentaPlataforma = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    contrasenia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    horaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    horaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    idGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idPersonalApoyo = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_docenteMateria", x => x.idDocenteMateria);
                    table.ForeignKey(
                        name: "FK_docenteMateria_docente",
                        column: x => x.codDocente,
                        principalTable: "docente",
                        principalColumn: "codDocente",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_docenteMateria_grupo",
                        column: x => x.idGrupo,
                        principalTable: "grupo",
                        principalColumn: "idGrupo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_docenteMateria_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_docenteMateria_personalApoyo",
                        column: x => x.idPersonalApoyo,
                        principalTable: "personalApoyo",
                        principalColumn: "idpersonalApoyo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "estudiante",
                columns: table => new
                {
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    idPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idPrograma = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estudiante", x => x.codEstudiante);
                    table.ForeignKey(
                        name: "FK_estudiante_persona",
                        column: x => x.idPersona,
                        principalTable: "persona",
                        principalColumn: "idPersona");
                    table.ForeignKey(
                        name: "FK_estudiante_programa",
                        column: x => x.idPrograma,
                        principalTable: "programa",
                        principalColumn: "idPrograma");
                });

            migrationBuilder.CreateTable(
                name: "asistenciaEstudiante",
                columns: table => new
                {
                    idAsistencia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idTipo = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    codDocente = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asistenciaEstudiante", x => x.idAsistencia);
                    table.ForeignKey(
                        name: "FK_asistenciaEstudiante_docente",
                        column: x => x.codDocente,
                        principalTable: "docente",
                        principalColumn: "codDocente");
                    table.ForeignKey(
                        name: "FK_asistenciaEstudiante_estudiante",
                        column: x => x.codEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "codEstudiante");
                    table.ForeignKey(
                        name: "FK_asistenciaEstudiante_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria");
                    table.ForeignKey(
                        name: "FK_asistenciaEstudiante_tipo",
                        column: x => x.idTipo,
                        principalTable: "tipo",
                        principalColumn: "idTipo");
                });

            migrationBuilder.CreateTable(
                name: "calificacion",
                columns: table => new
                {
                    idCalificacion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    codDocente = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    descripcion = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    inscrito = table.Column<bool>(type: "bit", nullable: true),
                    nota = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calificacion", x => x.idCalificacion);
                    table.ForeignKey(
                        name: "FK_calificacion_docente",
                        column: x => x.codDocente,
                        principalTable: "docente",
                        principalColumn: "codDocente");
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
                name: "detallePago",
                columns: table => new
                {
                    idDetallePago = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idPago = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    saldoFaltanteMensualidad = table.Column<int>(type: "int", nullable: true),
                    saldoFaltantePrograma = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detallePago", x => x.idDetallePago);
                    table.ForeignKey(
                        name: "FK_detallePago_estudiante",
                        column: x => x.codEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "codEstudiante");
                    table.ForeignKey(
                        name: "FK_detallePago_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria");
                    table.ForeignKey(
                        name: "FK_detallePago_pago",
                        column: x => x.idPago,
                        principalTable: "pago",
                        principalColumn: "idPago");
                });

            migrationBuilder.CreateTable(
                name: "matricula",
                columns: table => new
                {
                    idMatricula = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idPrograma = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    fechaPago = table.Column<DateTime>(type: "date", nullable: true),
                    codEstudiante = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    metodoPago = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    monto = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_matricula", x => x.idMatricula);
                    table.ForeignKey(
                        name: "FK_matricula_estudiante",
                        column: x => x.codEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "codEstudiante");
                    table.ForeignKey(
                        name: "FK_matricula_programa",
                        column: x => x.idPrograma,
                        principalTable: "programa",
                        principalColumn: "idPrograma");
                });

            migrationBuilder.CreateIndex(
                name: "IX_actividad_materia",
                table: "actividad",
                column: "idMateria");

            migrationBuilder.CreateIndex(
                name: "IX_asistenciaEstudiante_codDocente",
                table: "asistenciaEstudiante",
                column: "codDocente");

            migrationBuilder.CreateIndex(
                name: "IX_asistenciaEstudiante_codEstudiante",
                table: "asistenciaEstudiante",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_asistenciaEstudiante_idMateria",
                table: "asistenciaEstudiante",
                column: "idMateria");

            migrationBuilder.CreateIndex(
                name: "IX_asistenciaEstudiante_idTipo",
                table: "asistenciaEstudiante",
                column: "idTipo");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_calificacion_codDocente",
                table: "calificacion",
                column: "codDocente");

            migrationBuilder.CreateIndex(
                name: "IX_calificacion_codEstudiante",
                table: "calificacion",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_calificacion_idMateria",
                table: "calificacion",
                column: "idMateria");

            migrationBuilder.CreateIndex(
                name: "IX_detallePago_codEstudiante",
                table: "detallePago",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_detallePago_idMateria",
                table: "detallePago",
                column: "idMateria");

            migrationBuilder.CreateIndex(
                name: "IX_detallePago_idPago",
                table: "detallePago",
                column: "idPago");

            migrationBuilder.CreateIndex(
                name: "IX_docente_idPersona",
                table: "docente",
                column: "idPersona");

            migrationBuilder.CreateIndex(
                name: "IX_docenteMateria_codDocente",
                table: "docenteMateria",
                column: "codDocente");

            migrationBuilder.CreateIndex(
                name: "IX_docenteMateria_idGrupo",
                table: "docenteMateria",
                column: "idGrupo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_docenteMateria_idGrupo1",
                table: "docenteMateria",
                column: "idGrupo");

            migrationBuilder.CreateIndex(
                name: "IX_docenteMateria_idMateria",
                table: "docenteMateria",
                column: "idMateria");

            migrationBuilder.CreateIndex(
                name: "IX_docenteMateria_idPersonalApoyo",
                table: "docenteMateria",
                column: "idPersonalApoyo");

            migrationBuilder.CreateIndex(
                name: "IX_estudiante_idPersona",
                table: "estudiante",
                column: "idPersona");

            migrationBuilder.CreateIndex(
                name: "IX_estudiante_idPrograma",
                table: "estudiante",
                column: "idPrograma");

            migrationBuilder.CreateIndex(
                name: "IX_materia_IdGrupoNavigationIdGrupo",
                table: "materia",
                column: "IdGrupoNavigationIdGrupo");

            migrationBuilder.CreateIndex(
                name: "IX_materia_idModulo",
                table: "materia",
                column: "idModulo");

            migrationBuilder.CreateIndex(
                name: "IX_matricula_codEstudiante",
                table: "matricula",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_matricula_idPrograma",
                table: "matricula",
                column: "idPrograma");

            migrationBuilder.CreateIndex(
                name: "IX_persona_usuarioid",
                table: "persona",
                column: "usuarioid",
                unique: true,
                filter: "([usuarioid] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "UQ_persona",
                table: "persona",
                column: "ci",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_programa_idCategoria",
                table: "programa",
                column: "idCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_programa_idMateria",
                table: "programa",
                column: "idMateria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "actividad");

            migrationBuilder.DropTable(
                name: "asistenciaEstudiante");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "calificacion");

            migrationBuilder.DropTable(
                name: "detallePago");

            migrationBuilder.DropTable(
                name: "docenteMateria");

            migrationBuilder.DropTable(
                name: "matricula");

            migrationBuilder.DropTable(
                name: "tipo");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "pago");

            migrationBuilder.DropTable(
                name: "docente");

            migrationBuilder.DropTable(
                name: "personalApoyo");

            migrationBuilder.DropTable(
                name: "estudiante");

            migrationBuilder.DropTable(
                name: "persona");

            migrationBuilder.DropTable(
                name: "programa");

            migrationBuilder.DropTable(
                name: "categoria");

            migrationBuilder.DropTable(
                name: "materia");

            migrationBuilder.DropTable(
                name: "grupo");

            migrationBuilder.DropTable(
                name: "modulo");

            migrationBuilder.DropSequence(
                name: "codDoc");

            migrationBuilder.DropSequence(
                name: "idCodMateria");
        }
    }
}
