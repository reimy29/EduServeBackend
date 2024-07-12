using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class addnewmodelSnapshop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "CursoExtra",
                columns: table => new
                {
                    IdCursoExtra = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    horainicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    horafin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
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
                    nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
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
                    sigla = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    nombre = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_idioma", x => x.idIdioma);
                });

            migrationBuilder.CreateTable(
                name: "modalidad",
                columns: table => new
                {
                    idModalidad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modalidad", x => x.idModalidad);
                });

            migrationBuilder.CreateTable(
                name: "nivel",
                columns: table => new
                {
                    idNivel = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nivel", x => x.idNivel);
                });

            migrationBuilder.CreateTable(
                name: "organizacionSocial",
                columns: table => new
                {
                    idOrganizacionSocial = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organizacionSocial", x => x.idOrganizacionSocial);
                });

            migrationBuilder.CreateTable(
                name: "pais",
                columns: table => new
                {
                    idpais = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pais", x => x.idpais);
                });

            migrationBuilder.CreateTable(
                name: "Programa",
                columns: table => new
                {
                    IdPrograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    duracion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    totalprecio = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programa", x => x.IdPrograma);
                });

            migrationBuilder.CreateTable(
                name: "tipoAdmision",
                columns: table => new
                {
                    idTipoAdmision = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipoAdmision", x => x.idTipoAdmision);
                });

            migrationBuilder.CreateTable(
                name: "turno",
                columns: table => new
                {
                    idTurno = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_turno", x => x.idTurno);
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
                name: "horario",
                columns: table => new
                {
                    idHorario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    horaInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    horaFin = table.Column<TimeSpan>(type: "time", nullable: false),
                    idDia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_horario", x => x.idHorario);
                    table.ForeignKey(
                        name: "FK_horario_hia",
                        column: x => x.idDia,
                        principalTable: "dia",
                        principalColumn: "idDia",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "modulo",
                columns: table => new
                {
                    idModulo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    sigla = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    estado = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Vigente"),
                    idIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idNivel = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_modulo", x => x.idModulo);
                    table.ForeignKey(
                        name: "FK_modulo_mdioma",
                        column: x => x.idIdioma,
                        principalTable: "idioma",
                        principalColumn: "idIdioma");
                    table.ForeignKey(
                        name: "FK_modulo_nivel",
                        column: x => x.idNivel,
                        principalTable: "nivel",
                        principalColumn: "idNivel");
                });

            migrationBuilder.CreateTable(
                name: "departamento",
                columns: table => new
                {
                    idDepartamento = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    idpais = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departamento", x => x.idDepartamento);
                    table.ForeignKey(
                        name: "FK_departamento_pais",
                        column: x => x.idpais,
                        principalTable: "pais",
                        principalColumn: "idpais",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cursoextraprograma",
                columns: table => new
                {
                    idcursoextraprograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idcursoextra = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idprograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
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
                name: "programaidioma",
                columns: table => new
                {
                    idprogramaidioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idprograma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ididioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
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
                name: "unidad",
                columns: table => new
                {
                    idunidad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nrounidad = table.Column<int>(type: "int", nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    documento = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    idmodulo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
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
                name: "provincia",
                columns: table => new
                {
                    idProvincia = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    idDepartamento = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_provincia", x => x.idProvincia);
                    table.ForeignKey(
                        name: "FK_provincia_departamento",
                        column: x => x.idDepartamento,
                        principalTable: "departamento",
                        principalColumn: "idDepartamento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "persona",
                columns: table => new
                {
                    idPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    nombreCompleto = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    celular = table.Column<long>(type: "bigint", nullable: false),
                    correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Ci = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    fechaNacimiento = table.Column<DateTime>(type: "date", nullable: true),
                    anioAdmision = table.Column<DateTime>(type: "date", nullable: true),
                    idDepartamento = table.Column<Guid>(type: "uniqueidentifier", unicode: false, nullable: false),
                    idProvincia = table.Column<Guid>(type: "uniqueidentifier", unicode: false, nullable: true),
                    sexo = table.Column<int>(type: "int", unicode: false, maxLength: 10, nullable: false),
                    usuarioid = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona", x => x.idPersona);
                    table.ForeignKey(
                        name: "FK_persona_departamento",
                        column: x => x.idDepartamento,
                        principalTable: "departamento",
                        principalColumn: "idDepartamento",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_persona_provincia",
                        column: x => x.idProvincia,
                        principalTable: "provincia",
                        principalColumn: "idProvincia");
                });

            migrationBuilder.CreateTable(
                name: "docente",
                columns: table => new
                {
                    idDocente = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cv = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_docente", x => x.idDocente);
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
                    idEstudiante = table.Column<Guid>(type: "uniqueidentifier", unicode: false, nullable: false),
                    idPersona = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idOrganizacionSocial = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdTipoAdmision = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estudiante", x => x.idEstudiante);
                    table.ForeignKey(
                        name: "FK_Estudiante_IdTipoAdmision",
                        column: x => x.IdTipoAdmision,
                        principalTable: "tipoAdmision",
                        principalColumn: "idTipoAdmision",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Estudiante_OrganizacionSocial",
                        column: x => x.idOrganizacionSocial,
                        principalTable: "organizacionSocial",
                        principalColumn: "idOrganizacionSocial",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_estudiante_persona",
                        column: x => x.idPersona,
                        principalTable: "persona",
                        principalColumn: "idPersona",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "docenteIdioma",
                columns: table => new
                {
                    idDocenteIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idDocente = table.Column<Guid>(type: "uniqueidentifier", unicode: false, maxLength: 40, nullable: false),
                    idIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_docenteIdioma", x => x.idDocenteIdioma);
                    table.ForeignKey(
                        name: "FK_docenteIdioma_docente",
                        column: x => x.idDocente,
                        principalTable: "docente",
                        principalColumn: "idDocente",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_docenteIdioma_idioma",
                        column: x => x.idIdioma,
                        principalTable: "idioma",
                        principalColumn: "idIdioma",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "grupo",
                columns: table => new
                {
                    idGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    cupos = table.Column<int>(type: "int", nullable: false),
                    cuentaZoom = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    contrasenaZoom = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    nombreAuxiliar = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    celularAuxiliar = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    idTurno = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idDocente = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idModulo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idModalidad = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupo", x => x.idGrupo);
                    table.ForeignKey(
                        name: "FK_grupo_Modalidad",
                        column: x => x.idModalidad,
                        principalTable: "modalidad",
                        principalColumn: "idModalidad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_grupo_Turno",
                        column: x => x.idTurno,
                        principalTable: "turno",
                        principalColumn: "idTurno",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_grupo_docente",
                        column: x => x.idDocente,
                        principalTable: "docente",
                        principalColumn: "idDocente",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_grupo_modulo",
                        column: x => x.idModulo,
                        principalTable: "modulo",
                        principalColumn: "idModulo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inscripcion",
                columns: table => new
                {
                    idInscripcion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    idPrograma = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    idEstudiante = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idCursoExtra = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inscripcion", x => x.idInscripcion);
                    table.ForeignKey(
                        name: "FK_inscripcion_cursoExtra",
                        column: x => x.idCursoExtra,
                        principalTable: "CursoExtra",
                        principalColumn: "IdCursoExtra",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inscripcion_estudiante",
                        column: x => x.idEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "idEstudiante",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_programa_inscripcion",
                        column: x => x.idPrograma,
                        principalTable: "Programa",
                        principalColumn: "IdPrograma",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "horarioGrupo",
                columns: table => new
                {
                    idHorarioGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nroAula = table.Column<int>(type: "int", nullable: true),
                    idHorario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idGrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_horarioGrupo", x => x.idHorarioGrupo);
                    table.ForeignKey(
                        name: "FK_horarioGrupo_Grupo",
                        column: x => x.idGrupo,
                        principalTable: "grupo",
                        principalColumn: "idGrupo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_horarioGrupo_horario",
                        column: x => x.idHorario,
                        principalTable: "horario",
                        principalColumn: "idHorario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "registro",
                columns: table => new
                {
                    idregistro = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fecharegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Progreso"),
                    notafinal = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    totalprecio = table.Column<float>(type: "real", nullable: false),
                    idgrupo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idEstudiante = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdiomaIdIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registro", x => x.idregistro);
                    table.ForeignKey(
                        name: "FK_registro_Grupo",
                        column: x => x.idgrupo,
                        principalTable: "grupo",
                        principalColumn: "idGrupo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registro_estudiante",
                        column: x => x.idEstudiante,
                        principalTable: "estudiante",
                        principalColumn: "idEstudiante",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registro_idioma_IdiomaIdIdioma",
                        column: x => x.IdiomaIdIdioma,
                        principalTable: "idioma",
                        principalColumn: "idIdioma");
                });

            migrationBuilder.CreateTable(
                name: "eleccionIdioma",
                columns: table => new
                {
                    idEleccionIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idIdioma = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idInscripcion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    idModulo = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoPor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualizadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EliminadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EliminadoEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false)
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
                        principalTable: "inscripcion",
                        principalColumn: "idInscripcion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_modulo_eleccionIdioma",
                        column: x => x.idModulo,
                        principalTable: "modulo",
                        principalColumn: "idModulo",
                        onDelete: ReferentialAction.Restrict);
                });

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
                name: "IX_cursoextraprograma_idcursoextra",
                table: "cursoextraprograma",
                column: "idcursoextra");

            migrationBuilder.CreateIndex(
                name: "IX_cursoextraprograma_idprograma",
                table: "cursoextraprograma",
                column: "idprograma");

            migrationBuilder.CreateIndex(
                name: "IX_departamento_idpais",
                table: "departamento",
                column: "idpais");

            migrationBuilder.CreateIndex(
                name: "IX_dia_idDia",
                table: "dia",
                column: "idDia");

            migrationBuilder.CreateIndex(
                name: "IX_docente_idPersona",
                table: "docente",
                column: "idPersona");

            migrationBuilder.CreateIndex(
                name: "IX_docenteIdioma_idDocente",
                table: "docenteIdioma",
                column: "idDocente");

            migrationBuilder.CreateIndex(
                name: "IX_docenteIdioma_idIdioma",
                table: "docenteIdioma",
                column: "idIdioma");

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
                column: "idModulo");

            migrationBuilder.CreateIndex(
                name: "IX_estudiante_idOrganizacionSocial",
                table: "estudiante",
                column: "idOrganizacionSocial");

            migrationBuilder.CreateIndex(
                name: "IX_estudiante_idPersona",
                table: "estudiante",
                column: "idPersona");

            migrationBuilder.CreateIndex(
                name: "IX_estudiante_IdTipoAdmision",
                table: "estudiante",
                column: "IdTipoAdmision");

            migrationBuilder.CreateIndex(
                name: "IX_grupo_idDocente",
                table: "grupo",
                column: "idDocente");

            migrationBuilder.CreateIndex(
                name: "IX_grupo_idModalidad",
                table: "grupo",
                column: "idModalidad");

            migrationBuilder.CreateIndex(
                name: "IX_grupo_idModulo",
                table: "grupo",
                column: "idModulo");

            migrationBuilder.CreateIndex(
                name: "IX_grupo_idTurno",
                table: "grupo",
                column: "idTurno");

            migrationBuilder.CreateIndex(
                name: "IX_horario_idDia",
                table: "horario",
                column: "idDia");

            migrationBuilder.CreateIndex(
                name: "IX_horarioGrupo_idGrupo",
                table: "horarioGrupo",
                column: "idGrupo");

            migrationBuilder.CreateIndex(
                name: "IX_horarioGrupo_idHorario",
                table: "horarioGrupo",
                column: "idHorario");

            migrationBuilder.CreateIndex(
                name: "IX_idioma_idIdioma",
                table: "idioma",
                column: "idIdioma");

            migrationBuilder.CreateIndex(
                name: "IX_inscripcion_idCursoExtra",
                table: "inscripcion",
                column: "idCursoExtra");

            migrationBuilder.CreateIndex(
                name: "IX_inscripcion_idEstudiante",
                table: "inscripcion",
                column: "idEstudiante",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inscripcion_idPrograma",
                table: "inscripcion",
                column: "idPrograma");

            migrationBuilder.CreateIndex(
                name: "IX_modulo_idIdioma",
                table: "modulo",
                column: "idIdioma");

            migrationBuilder.CreateIndex(
                name: "IX_modulo_idNivel",
                table: "modulo",
                column: "idNivel");

            migrationBuilder.CreateIndex(
                name: "IX_persona_idDepartamento",
                table: "persona",
                column: "idDepartamento");

            migrationBuilder.CreateIndex(
                name: "IX_persona_idProvincia",
                table: "persona",
                column: "idProvincia");

            migrationBuilder.CreateIndex(
                name: "IX_persona_usuarioid",
                table: "persona",
                column: "usuarioid",
                unique: true,
                filter: "([usuarioid] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "UQ_persona",
                table: "persona",
                column: "Ci",
                unique: true,
                filter: "[Ci] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_programaidioma_ididioma",
                table: "programaidioma",
                column: "ididioma");

            migrationBuilder.CreateIndex(
                name: "IX_programaidioma_idprograma",
                table: "programaidioma",
                column: "idprograma");

            migrationBuilder.CreateIndex(
                name: "IX_provincia_idDepartamento",
                table: "provincia",
                column: "idDepartamento");

            migrationBuilder.CreateIndex(
                name: "IX_registro_idEstudiante",
                table: "registro",
                column: "idEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_registro_idgrupo",
                table: "registro",
                column: "idgrupo");

            migrationBuilder.CreateIndex(
                name: "IX_registro_IdiomaIdIdioma",
                table: "registro",
                column: "IdiomaIdIdioma");

            migrationBuilder.CreateIndex(
                name: "IX_unidad_idmodulo",
                table: "unidad",
                column: "idmodulo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "cursoextraprograma");

            migrationBuilder.DropTable(
                name: "docenteIdioma");

            migrationBuilder.DropTable(
                name: "eleccionIdioma");

            migrationBuilder.DropTable(
                name: "horarioGrupo");

            migrationBuilder.DropTable(
                name: "programaidioma");

            migrationBuilder.DropTable(
                name: "registro");

            migrationBuilder.DropTable(
                name: "unidad");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "inscripcion");

            migrationBuilder.DropTable(
                name: "horario");

            migrationBuilder.DropTable(
                name: "grupo");

            migrationBuilder.DropTable(
                name: "CursoExtra");

            migrationBuilder.DropTable(
                name: "estudiante");

            migrationBuilder.DropTable(
                name: "Programa");

            migrationBuilder.DropTable(
                name: "dia");

            migrationBuilder.DropTable(
                name: "modalidad");

            migrationBuilder.DropTable(
                name: "turno");

            migrationBuilder.DropTable(
                name: "docente");

            migrationBuilder.DropTable(
                name: "modulo");

            migrationBuilder.DropTable(
                name: "tipoAdmision");

            migrationBuilder.DropTable(
                name: "organizacionSocial");

            migrationBuilder.DropTable(
                name: "persona");

            migrationBuilder.DropTable(
                name: "idioma");

            migrationBuilder.DropTable(
                name: "nivel");

            migrationBuilder.DropTable(
                name: "provincia");

            migrationBuilder.DropTable(
                name: "departamento");

            migrationBuilder.DropTable(
                name: "pais");
        }
    }
}
