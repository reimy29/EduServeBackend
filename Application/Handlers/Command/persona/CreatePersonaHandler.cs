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

        public CreatePersonaHandler(IPersona personarepository, eduserverContext context, UserManager<UserValidate> userManager, IJWTGenerator jwtGenerator, GeneradorUsername generatorUsername)
        {
            _personarepository = personarepository;
            _context = context;
            _userManager = userManager;
            _jwtGenerator = jwtGenerator;
            _generatorUsername = generatorUsername;        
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

                var departamento = await _context.Departamento
                    .Include(d => d.IdPaisNavigation)
                    .FirstOrDefaultAsync(d => d.IdDepartamento == request.IdDepartamento, cancellationToken);

                string codigoRegion = "+000";

                if (departamento?.IdPaisNavigation != null)
                {
                    var nombrePais = departamento.IdPaisNavigation.Nombre;
                    codigoRegion = ObtenerCodigoRegion.ObtenerCodigoRegionPorPais(nombrePais);
                }


                var persona = new PersonaDTO
                {
                    Nombre = request.Nombre.Trim(),
                    Apellido = request.Apellido.Trim(),
                    Ci = request.Ci?.Trim(),  // ✅ Safe con null-conditional operator
                    Correo = request.Correo?.Trim(),  // ✅ Safe con null-conditional operator
                    Celular = request.Celular.Trim(),
                    Sexo = request.Sexo,
                    AnioAdmision = request.AnioAdmision,
                    FechaNacimiento = request.FechaNacimiento,
                    Usuarioid = usuario.Id,
                    IdDepartamento = request.IdDepartamento,
                    IdProvincia = request.IdProvincia,
                    CodigoRegion = codigoRegion
                };

                // Use the same connection and transaction for Dapper
                var personaCreada = await _personarepository.RegisterPersona(persona, connection, transaction.GetDbTransaction(), cancellationToken);

                if (personaCreada == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la persona, verifique que los datos enviados sean válidos" });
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
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
