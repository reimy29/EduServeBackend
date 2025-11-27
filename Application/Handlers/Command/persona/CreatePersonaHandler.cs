using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Helpers.Usuario;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System.Net;


namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    public class CreatePersonaHandler : IRequestHandler<CreatePersona, PersonaUserResponseDTO>
    {

        private readonly IPersona _personarepository;
        private readonly eduserverContext _context;
        private readonly UserManager<UserValidate> _userManager;
        private readonly IJWTGenerator _jwtGenerator;
        private readonly GeneradorUsername _generatorUsername;
        private readonly ILogger<CreatePersonaHandler> _logger;

        public CreatePersonaHandler(IPersona personarepository, eduserverContext context, UserManager<UserValidate> userManager, IJWTGenerator jwtGenerator, GeneradorUsername generatorUsername, ILogger<CreatePersonaHandler> logger)
        {
            _personarepository = personarepository;
            _context = context;
            _userManager = userManager;
            _jwtGenerator = jwtGenerator;
            _generatorUsername = generatorUsername;   
            _logger = logger;
        }

        public class ValidaPersona : AbstractValidator<CreatePersona>
        {
            public ValidaPersona()
            {             
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío");
                RuleFor(x => x.Apellido).NotEmpty().WithMessage("Ingrese el apellido, no se puede enviar un campo vacío");
                RuleFor(x => x.Celular).NotEmpty().WithMessage("El ingreso del número telefónico es obligatorio");
                RuleFor(x => x.Sexo).NotEmpty().WithMessage("Ingrese el dato de género, no se puede enviar un campo vacío");
                RuleFor(x => x.IdDepartamento).NotEmpty().WithMessage("Ingrese el departamento, no puede estar un campo vacío");
            }
        }

        public async Task<PersonaUserResponseDTO> Handle(CreatePersona request, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // --- 0. Normalizar valores (trim)
                var nombreNormalized = request.Nombre?.Trim();
                var apellidoNormalized = request.Apellido?.Trim();
                var celularNormalized = request.Celular?.Trim();

                if (!string.IsNullOrEmpty(celularNormalized))
                {
                    var existePorCelular = await _context.Persona
                        .AnyAsync(p => p.Celular != null && p.Celular == celularNormalized, cancellationToken);

                    if (existePorCelular)
                        throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Ya existe una persona con el mismo número de celular." });
                }

                // --- 3. (OPCIONAL) Validación adicional: Nombre + Apellido sin fecha
                // Si quieres ser más estricto, puedes agregar esta validación adicional
                if (!string.IsNullOrEmpty(nombreNormalized) && !string.IsNullOrEmpty(apellidoNormalized))
                {
                    var existeNombreApellido = await _context.Persona.AnyAsync(p =>
                        p.Nombre.Trim().ToLower() == nombreNormalized.ToLower() &&
                        p.Apellido.Trim().ToLower() == apellidoNormalized.ToLower(),
                        cancellationToken);

                    if (existeNombreApellido)
                    {
                        // Puedes manejarlo como warning o error según tu negocio
                        // throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Ya existe una persona con el mismo nombre y apellido." });

                        // O solo loggear para tracking
                        _logger.LogWarning($"Posible duplicado: Persona con nombre '{nombreNormalized}' y apellido '{apellidoNormalized}' ya existe");
                    }
                }

                // --- 4. Resto del código para crear usuario y persona...
                var connection = _context.Database.GetDbConnection();
                var username = await _generatorUsername.GenerateUniqueUsernameAsync("EDU", transaction);

                var usuario = new UserValidate
                {
                    UserName = username,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(9)
                };

                var usuarioCreado = await _userManager.CreateAsync(usuario, request.Celular);

                if (!usuarioCreado.Succeeded)
                {
                    throw new Exception("Error al crear el usuario con identity");
                }

                // ... resto del código sin cambios
                var departamento = await _context.Departamento
                    .Include(d => d.IdPaisNavigation)
                    .FirstOrDefaultAsync(d => d.IdDepartamento == request.IdDepartamento, cancellationToken);

                string codigoRegion = "+000";
                if (departamento?.IdPaisNavigation != null)
                {
                    var nombrePais = departamento.IdPaisNavigation.Nombre;
                    codigoRegion = ObtenerCodigoRegion.ObtenerCodigoRegionPorPais(nombrePais);
                }

                var personaDto = new PersonaDTO
                {
                    Nombre = nombreNormalized,
                    Apellido = apellidoNormalized,
                    Ci = request.Ci?.Trim(),
                    Correo = request.Correo?.Trim(),
                    Celular = celularNormalized,
                    Sexo = request.Sexo,
                    AnioAdmision = request.AnioAdmision,
                    FechaNacimiento = request.FechaNacimiento,
                    Usuarioid = usuario.Id,
                    IdDepartamento = request.IdDepartamento,
                    IdProvincia = request.IdProvincia,
                    CodigoRegion = codigoRegion
                };

                var personaCreada = await _personarepository.RegisterPersona(personaDto, connection, transaction.GetDbTransaction(), cancellationToken);

                if (personaCreada == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la persona" });
                }

                var usuarioResponse = new UsuarioDto
                {
                    Token = _jwtGenerator.Creartoken(usuario, null),
                    Username = usuario.UserName,
                    Response = true,
                    EndDate = usuario.EndDate,
                    Id = usuario.Id
                };

                await transaction.CommitAsync(cancellationToken);

                return new PersonaUserResponseDTO
                {
                    Usuario = usuarioResponse,
                    Persona = personaCreada
                };
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
