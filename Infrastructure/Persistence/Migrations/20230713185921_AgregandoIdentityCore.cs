using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregandoIdentityCore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "codDoc",
                startValue: 100L);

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
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_categoria_1", x => x.idCategoria);
                });

            migrationBuilder.CreateTable(
                name: "fecha",
                columns: table => new
                {
                    idFecha = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    modulo = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    semestre = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    anio = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fecha_1", x => x.idFecha);
                });

            migrationBuilder.CreateTable(
                name: "materia",
                columns: table => new
                {
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    codigo = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materia_1", x => x.idMateria);
                });

            migrationBuilder.CreateTable(
                name: "nota",
                columns: table => new
                {
                    idNota = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    examenFinal = table.Column<int>(type: "int", nullable: true),
                    primerExamen = table.Column<int>(type: "int", nullable: true),
                    total = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nota_1", x => x.idNota);
                });

            migrationBuilder.CreateTable(
                name: "pago",
                columns: table => new
                {
                    idPago = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    inscripcion = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    metodoPago = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    fechaPago = table.Column<DateTime>(type: "datetime2", fixedLength: true, maxLength: 10, nullable: false),
                    monto = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pago_1", x => x.idPago);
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
                    anioAdmision = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona_1", x => x.idPersona);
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
                    table.PrimaryKey("PK_programa_1", x => x.idPrograma);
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
                name: "docente",
                columns: table => new
                {
                    codDocente = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    cv = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    idPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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
                name: "estudiante",
                columns: table => new
                {
                    codEstudiante = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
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
                name: "regDocenteMateria",
                columns: table => new
                {
                    idRegDocenteMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    codDocente = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    idFecha = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regDocenteMateria_1", x => x.idRegDocenteMateria);
                    table.ForeignKey(
                        name: "FK_regDocenteMateria_docente",
                        column: x => x.codDocente,
                        principalTable: "docente",
                        principalColumn: "codDocente");
                    table.ForeignKey(
                        name: "FK_regDocenteMateria_fecha",
                        column: x => x.idFecha,
                        principalTable: "fecha",
                        principalColumn: "idFecha");
                    table.ForeignKey(
                        name: "FK_regDocenteMateria_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria");
                });

            migrationBuilder.CreateTable(
                name: "asistenciaEstudiante",
                columns: table => new
                {
                    idAsistencia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idTipo = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    codDocente = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    codEstudiante = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asistenciaEstudiante_1", x => x.idAsistencia);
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
                    idNota = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    codEstudiante = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    codDocente = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    descripcion = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    inscrito = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calificacion_1", x => x.idCalificacion);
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
                    table.ForeignKey(
                        name: "FK_calificacion_nota",
                        column: x => x.idNota,
                        principalTable: "nota",
                        principalColumn: "idNota");
                });

            migrationBuilder.CreateTable(
                name: "detallePago",
                columns: table => new
                {
                    idDetallePago = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idPago = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    codEstudiante = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    saldoFaltanteMensualidad = table.Column<int>(type: "int", nullable: true),
                    saldoFaltantePrograma = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detallePago_1", x => x.idDetallePago);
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
                    codEstudiante = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    metodoPago = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    monto = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_matricula_1", x => x.idMatricula);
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

            migrationBuilder.CreateTable(
                name: "regEstudianteMateria",
                columns: table => new
                {
                    idRegEstMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    codEstudiante = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    idMateria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idRegDocMat = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regEstudianteMateria_1", x => x.idRegEstMateria);
                    table.ForeignKey(
                        name: "FK_regEstudianteMateria_estudiante",
                        column: x => x.codEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "codEstudiante",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_regEstudianteMateria_materia",
                        column: x => x.idMateria,
                        principalTable: "materia",
                        principalColumn: "idMateria");
                    table.ForeignKey(
                        name: "FK_regEstudianteMateria_regDocMat",
                        column: x => x.idRegDocMat,
                        principalTable: "regDocenteMateria",
                        principalColumn: "idRegDocenteMateria");
                });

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
                name: "IX_calificacion_idNota",
                table: "calificacion",
                column: "idNota");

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
                name: "IX_estudiante_idPersona",
                table: "estudiante",
                column: "idPersona");

            migrationBuilder.CreateIndex(
                name: "IX_estudiante_idPrograma",
                table: "estudiante",
                column: "idPrograma");

            migrationBuilder.CreateIndex(
                name: "IX_matricula_codEstudiante",
                table: "matricula",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_matricula_idPrograma",
                table: "matricula",
                column: "idPrograma");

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

            migrationBuilder.CreateIndex(
                name: "IX_regDocenteMateria_codDocente",
                table: "regDocenteMateria",
                column: "codDocente");

            migrationBuilder.CreateIndex(
                name: "IX_regDocenteMateria_idFecha",
                table: "regDocenteMateria",
                column: "idFecha");

            migrationBuilder.CreateIndex(
                name: "IX_regDocenteMateria_idMateria",
                table: "regDocenteMateria",
                column: "idMateria");

            migrationBuilder.CreateIndex(
                name: "IX_regEstudianteMateria_codEstudiante",
                table: "regEstudianteMateria",
                column: "codEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_regEstudianteMateria_idMateria",
                table: "regEstudianteMateria",
                column: "idMateria");

            migrationBuilder.CreateIndex(
                name: "IX_regEstudianteMateria_idRegDocMat",
                table: "regEstudianteMateria",
                column: "idRegDocMat");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "matricula");

            migrationBuilder.DropTable(
                name: "regEstudianteMateria");

            migrationBuilder.DropTable(
                name: "tipo");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "nota");

            migrationBuilder.DropTable(
                name: "pago");

            migrationBuilder.DropTable(
                name: "estudiante");

            migrationBuilder.DropTable(
                name: "regDocenteMateria");

            migrationBuilder.DropTable(
                name: "programa");

            migrationBuilder.DropTable(
                name: "docente");

            migrationBuilder.DropTable(
                name: "fecha");

            migrationBuilder.DropTable(
                name: "categoria");

            migrationBuilder.DropTable(
                name: "materia");

            migrationBuilder.DropTable(
                name: "persona");

            migrationBuilder.DropSequence(
                name: "codDoc");
        }
    }
}
