using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Configuration.Dapper;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Categoria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteMateria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.EstudianteMateria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Fecha;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Materia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Pago;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia;
using EduServer_Plataform.Infrastructure.Helpers.Middleware;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.Contrato;
using EduServer_Plataform.Infrastructure.Security.TokenJwt;
using EduServer_Plataform.Infrastructure.Security.TokenSecurity;
using EduServer_Plataform.Infrastructure.Security.Xss;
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
using Minio;
using Minio.AspNetCore;
using System.Net;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;



var resultado = configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.Development.json")
    .Build();

//configuracion extra para ejecutar ef core
string? connection = resultado.GetConnectionString("Default");
connection +=";trust server certificate=true";

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(Program));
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
builder.Services.Configure<ConectionConfiguration>(configuration.GetSection("ConnectionStrings"));


builder.Services.AddTransient<IFactoryConnection, FactoryConnection>();
builder.Services.AddScoped<ICategoria, CategoriaRepository>();
builder.Services.AddScoped<IDocente, DocenteRepository>();
builder.Services.AddScoped<IPersona, PersonaRepository>();
builder.Services.AddScoped<IMateria, MateriaRepository>();
builder.Services.AddScoped<IEstudiante, EstudianteRepository>();
builder.Services.AddScoped<ITipo, TipoRepository>();
builder.Services.AddScoped<IPrograma, ProgramaRepository>();
builder.Services.AddScoped<IPaginacion, PaginacionRepository>();
builder.Services.AddScoped<IDocenteMateria, DocenteMateriaRepository>();
builder.Services.AddScoped<IFecha, FechaRepository>();
builder.Services.AddScoped<IEstudianteMateria, EstudianteMateriaRepository>();
builder.Services.AddScoped<IPago, PagoRepository>();


//MediaTR                                                             typeof(consulta.Manejador).Assembly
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
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequiredUniqueChars = 6;


    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 3;

    //options.SignIn.RequireConfirmedAccount = true;

    //options.User.RequireUniqueEmail = true;
});

//inyeccion de identity core
var user = builder.Services.AddIdentityCore<IdentityUser>();
var identityBuilder = new IdentityBuilder(user.UserType, user.Services);
//IDENTITY ROLES
identityBuilder.AddRoles<IdentityRole>();
identityBuilder
        .AddClaimsPrincipalFactory<UserClaimsPrincipalFactory<IdentityUser, IdentityRole>>();


identityBuilder.AddEntityFrameworkStores<eduserverContext>();
identityBuilder.AddSignInManager<SignInManager<IdentityUser>>();


builder.Services.TryAddSingleton<ISystemClock, SystemClock>();

builder.Services.AddScoped<IUserSesion, UsuarioSesion>();

//inyectar token
builder.Services.AddScoped<IJWTGenerator, JwtGenerator>();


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
                ValidateIssuer = false
            };
        });



//SERVICIO DE MINIO
//////var endpoint = "play.min.io";
//////var accessKey = "Sk8BDUyD7jGPNnhSHpXx";
//////var secretKey = "v2vkB9H0JvxfmcvcK8mwrMB8WBSsiVakJ2XDoqU5";
//////var secure = false;
//////// Initialize the client with access credentials.
//////MinioClient minio = new MinioClient()
//////                              .WithEndpoint(endpoint, 9000)
//////                              .WithCredentials(accessKey, secretKey)
//////                              .WithSSL(secure)
//////                              .Build();

//////// Create an async task for listing buckets.
//////var getListBucketsTask = await minio.ListBucketsAsync().ConfigureAwait(false);

//////// Iterate over the list of buckets.
//////foreach (var bucket in getListBucketsTask.Buckets)
//////{
//////    Console.WriteLine(bucket.Name + " " + bucket.CreationDateDateTime);
//////}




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
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("corsApp");
    //app.UseForwardedHeaders();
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
