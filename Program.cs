using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtra;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Inscripcion;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Idioma;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.EleccionIdioma;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modulo;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Nivel;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Grupo;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Dia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Horario;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.HorarioGrupo;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modalidad;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Turno;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaIdioma;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Unidad;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteIdioma;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtraPrograma;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Departamento;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Provincia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAdmision;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Asistencia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.PlazoNotas;
using EduServer_Plataform.Infrastructure.Services;
using EduServer_Plataform.Infrastructure.Helpers.Middleware;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.TokenSecurity;
using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Infrastructure.Helpers.Usuario;
using EduServer_Plataform.Application.Services.Queries.Notificacion;
using EduServer_Plataform.Infrastructure.BackgroundServices;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.FileProviders;
using EduServer_Plataform.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
//original clone


/*var resultado = configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();*/
/*var resultado = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();
*/
//configuracion extra para ejecutar ef core
//string? connection = resultado.GetConnectionString("Default");
// Reemplaza con:
string? connection = builder.Configuration.GetConnectionString("Default");
connection += ";trust server certificate=true";

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddHostedService<CheckModuloFinalizadoService>();//Modulo Finalizado
builder.Services.AddScoped<ILookupService, LookupService>();
//Inyeccion context
builder.Services
    .AddDbContext<eduserverContext>
    (options => options.UseSqlServer(connection));


// Configure forwarded headers
//builder.Services.Configure<ForwardedHeadersOptions>(options =>
//{
//    options.KnownProxies.Add(IPAddress.Parse("127.0.0.100"));
//});


//conexion dapper
builder.Services.AddOptions();
builder.Services.Configure<ConnectionConfiguration>(options =>
    options.Default = configuration.GetConnectionString("Default"));
// Añade esta línea para asegurar que el logger esté disponible:
builder.Services.AddLogging(); //← Esto habilita la inyección de ILogger<T>
//builder.Services.Configure<ConnectionConfiguration>(configuration.GetSection("ConnectionStrings"));


//builder.Services.AddTransient<IFactoryConnection, FactoryConnection>();
builder.Services.AddScoped<IFactoryConnection>(provider =>
    new FactoryConnection(
        provider.GetRequiredService<IOptions<ConnectionConfiguration>>(),
        provider.GetRequiredService<ILogger<FactoryConnection>>()
    ));
builder.Services.AddScoped<IDocente, DocenteRepository>();
builder.Services.AddScoped<IPersona, PersonaRepository>();
builder.Services.AddScoped<IPais, PaisRepository>();
builder.Services.AddScoped<IDepartamento, DepartamentoRepository>();
builder.Services.AddScoped<IProvincia, ProvinciaRepository>();
builder.Services.AddScoped<ITipoAdmision, TipoAdmisionRepository>();
builder.Services.AddScoped<IGrupo, GrupoRepository>();
builder.Services.AddScoped<IHorario, HorarioRepository>();
builder.Services.AddScoped<IHorarioGrupo, HorarioGrupoRepository>();
builder.Services.AddScoped<IDia, DiaRepository>();
builder.Services.AddScoped<IModalidad, ModalidadRepository>();
builder.Services.AddScoped<ITurno, TurnoRepository>();
builder.Services.AddScoped<IEstudiante, EstudianteRepository>();
builder.Services.AddScoped<IPrograma, ProgramaRepository>();
builder.Services.AddScoped<ICursoExtra, CursoExtraRepository>();
builder.Services.AddScoped<IInscripcion, InscripcionRepository>();
builder.Services.AddScoped<IIdioma, IdiomaRepository>();
builder.Services.AddScoped<IEleccionIdioma, EleccionIdiomaRepository>();
builder.Services.AddScoped<IModulo, ModuloRepository>();
builder.Services.AddScoped<INivel, NivelRepository>();
builder.Services.AddScoped<IPaginacion, PaginacionRepository>();
builder.Services.AddScoped<IRegistro, RegistroRepository>();
builder.Services.AddScoped<IUnidad, UnidadRepository>();
builder.Services.AddScoped<IDocenteIdioma, DocenteIdiomaRepository>();
builder.Services.AddScoped<IProgramaIdioma, ProgramaIdiomaRepository>();
builder.Services.AddScoped<ICursoExtraPrograma, CursoExtraProgramaRepository>();
builder.Services.AddScoped<IAsistencia, AsistenciaRepository>();
builder.Services.AddScoped<ITipoAsistencia, TipoAsistenciaRepository>();
builder.Services.AddScoped<IPlazoNotas, PlazoNotasRepository>();

//Filtros
builder.Services.AddScoped(typeof(ValidarExisteEntidadById<>));
builder.Services.AddScoped(typeof(ValidarExisteEntidadByBodyId<>));
builder.Services.AddControllers();

//verificarcreditos
builder.Services.AddScoped<VerificarCreditosService>();
builder.Services.AddHostedService<VerificarCreditosBackgroundService>();

//NotificacionEliminar
builder.Services.AddHostedService<EliminarNotificacionesAntiguasService>();


//MediaTR typeof(consulta.Manejador).Assembly
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));

//inyeccion newtonsoftJson
builder.Services.AddControllers()
              .AddNewtonsoftJson(options =>
              {
                  options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                  options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
                  options.SerializerSettings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Local;
                  options.UseCamelCasing(false);
              });


//Seguridad generica
//builder.Services.AddControllers(opt =>
//{
//    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
//    opt.Filters.Add(new AuthorizeFilter(policy));
//});


//permisos cors
builder.Services.AddCors(o => o.AddPolicy("corsApp", builder =>
{
    builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
}));


//fluent validador
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<CreatePersona>();


//SECURITY HEADERS

//builder.Services.AddHsts(hsts =>
//{
//    hsts.MaxAge = TimeSpan.FromDays(365);
//    hsts.IncludeSubDomains = true;
//});






//SECURITY

//builder.Services.ConfigureApplicationCookie(options =>
//{
//    options.Cookie.HttpOnly = true;
//    options.Cookie.Expiration = TimeSpan.FromMinutes(30);
//    options.SlidingExpiration = false;
//    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
//});





//IDENTITY CORE

builder.Services.Configure<IdentityOptions>(options =>
{
    /* options.Password.RequireDigit = true;
     options.Password.RequiredLength = 8;
     options.Password.RequireNonAlphanumeric = true;
     options.Password.RequireUppercase = true;
     options.Password.RequireLowercase = true;
     options.Password.RequiredUniqueChars = 6;*/
    options.Password.RequireDigit = false; // No requiere d�gitos
    options.Password.RequiredLength = 6; // Longitud m�nima de 1 car�cter
    options.Password.RequireNonAlphanumeric = false; // No requiere caracteres no alfanum�ricos
    options.Password.RequireUppercase = false; // No requiere may�sculas
    options.Password.RequireLowercase = false; // No requiere min�sculas
    options.Password.RequiredUniqueChars = 1; // No requiere caracteres �nicos


    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 3;

    //options.SignIn.RequireConfirmedAccount = true;

    //options.User.RequireUniqueEmail = true;
});

//inyeccion de identity core
var user = builder.Services.AddIdentityCore<UserValidate>();
var identityBuilder = new IdentityBuilder(user.UserType, user.Services);
//IDENTITY ROLES
identityBuilder.AddRoles<IdentityRole>();
identityBuilder
        .AddClaimsPrincipalFactory<UserClaimsPrincipalFactory<UserValidate, IdentityRole>>();


identityBuilder.AddEntityFrameworkStores<eduserverContext>();
identityBuilder.AddSignInManager<SignInManager<UserValidate>>();


builder.Services.TryAddSingleton<ISystemClock, SystemClock>();

builder.Services.AddScoped<IUserSesion, UsuarioSesion>();

//inyectar token
builder.Services.AddScoped<IJWTGenerator, JwtGenerator>();
builder.Services.AddScoped<GeneradorUsername>();


/*SWAGGER*/
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Eduserver", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {{ new OpenApiSecurityScheme { Reference = new OpenApiReference{
                    Type = ReferenceType.SecurityScheme,
                     Id = "Bearer"}
                    },
                     new string[] { }
                  } });
});


//proteccion de controllers
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Mi palabra secreta"));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateLifetime = true, 
            ClockSkew = TimeSpan.Zero, 
            NameClaimType = ClaimTypes.NameIdentifier, 
            RoleClaimType = ClaimTypes.Role 
        };
    });

builder.Services.AddAuthorization(options =>
{
    
});



//SERVICIO DE MINIO
//var endpoint = "play.min.io";
//var accessKey = "Sk8BDUyD7jGPNnhSHpXx";
//var secretKey = "v2vkB9H0JvxfmcvcK8mwrMB8WBSsiVakJ2XDoqU5";
//var secure = false;
//// Initialize the client with access credentials.
//MinioClient minio = new MinioClient()
//                              .WithEndpoint(endpoint, 9000)
//                              .WithCredentials(accessKey, secretKey)
//                              .WithSSL(secure)
//                              .Build();

// Create an async task for listing buckets.
//var getListBucketsTask = await minio.ListBucketsAsync().ConfigureAwait(false);

//// Iterate over the list of buckets.
//foreach (var bucket in getListBucketsTask.Buckets)
//{
//    Console.WriteLine(bucket.Name + " " + bucket.CreationDateDateTime);
//}




var app = builder.Build();
//security header
//app.UseXContentTypeOptions();
//app.UseReferrerPolicy(opts => opts.NoReferrer());
//app.UseXXssProtection(options => options.EnabledWithBlockMode());
//app.UseXfo(options => options.Deny());

//app.UseCsp(opts => opts
//     .BlockAllMixedContent()
//     .StyleSources(s => s.Self())
//     .StyleSources(s => s.UnsafeInline())
//     .FontSources(s => s.Self())
//     .FormActions(s => s.Self())
//     .FrameAncestors(s => s.Self())
//     .ImageSources(s => s.Self())
//     .ScriptSources(s => s.Self())
// );

// Crear directorios necesarios si no existen
var webRootPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
var imagesPath = Path.Combine(webRootPath, "images", "perfil");

if (!Directory.Exists(imagesPath))
{
    Directory.CreateDirectory(imagesPath);
}

//app.UseForwardedHeaders(new ForwardedHeadersOptions
//{
//    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
//});

//cargar migraciones a la base de datos
//using (var scope = app.Services.CreateScope())
//{
//    var applicationDbContext = scope.ServiceProvider.GetRequiredService<eduserverContext>();
//    applicationDbContext.Database.Migrate();
//}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMiddleware<HandlerErrorMiddleware>();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("corsApp");
    //app.UseForwardedHeaders();
    //app.UseStaticFiles(); // sirve archivos de wwwroot
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot")),
        RequestPath = ""
    });
    app.UseAuthentication();
    app.UseAuthorization();

}

//app.UseForwardedHeaders();
app.UseCors("corsApp");
app.UseMiddleware<HandlerErrorMiddleware>();
//app.UseMiddleware<AntiXssMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
