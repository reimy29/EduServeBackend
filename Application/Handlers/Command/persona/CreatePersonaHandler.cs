using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Helpers.Usuario;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    /*public class CreatePersonaHandler : IRequestHandler<CreatePersona, PersonaDTO>
    {
        private readonly IPersona _personarepository;
        private readonly UserManager<UserValidate> _userManager;
        private readonly GeneradorUsername _generatorUsername;
        private readonly IJWTGenerator _jwtGenerator;

        public CreatePersonaHandler(IPersona personarepository, UserManager<UserValidate> userManager, GeneradorUsername generatorUsername, IJWTGenerator jwtGenerator)
        {
            _personarepository = personarepository;
            _userManager = userManager;
            _generatorUsername = generatorUsername;
            _jwtGenerator = jwtGenerator;
        }

        public class ValidaPersona : AbstractValidator<CreatePersona>
        {
            public ValidaPersona()
            {
                RuleFor(x => x.NombreCompleto).NotEmpty().WithMessage("Ingrese el nombre completo, no se puede enviar un campo vacío");
                RuleFor(x => x.Celular).NotEmpty().WithMessage("El ingreso del número telefónico es obligatorio");
                RuleFor(x => x.Sexo).NotEmpty().WithMessage("Ingrese el dato de género, no se puede enviar un campo vacío");
                RuleFor(x => x.IdDepartamento).NotEmpty().WithMessage("Ingrese el departamento, no puede estar un campo vacío");
            }
        }

        public async Task<PersonaDTO> Handle(CreatePersona request, CancellationToken cancellationToken)
        {
            var username = await _generatorUsername.GenerateUniqueUsernameAsync("EDU");

            var usuario = new UserValidate
            {
                UserName = username,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(9)
            };

            var createResult = await _userManager.CreateAsync(usuario, request.Celular);

            if (!createResult.Succeeded)
            {
                throw new Exception("Error al crear el usuario con Identity");
            }

            var persona = new PersonaDTO
            {
                NombreCompleto = request.NombreCompleto,
                Ci = request.Ci,
                Correo = request.Correo,
                Celular = request.Celular,
                AnioAdmision = request.AnioAdmision,
                Sexo = request.Sexo,
                FechaNacimiento = request.FechaNacimiento,
                Usuarioid = usuario.Id,
                IdDepartamento = request.IdDepartamento,
                IdProvincia = request.IdProvincia
            };

            var nuevaPersona = await _personarepository.RegisterPersona(persona, cancellationToken);
            var token = _jwtGenerator.Creartoken(usuario, null);

            return new PersonaDTO
            {
                NombreCompleto = nuevaPersona.NombreCompleto,
                Ci = nuevaPersona.Ci,
                Correo = nuevaPersona.Correo,
                Celular = nuevaPersona.Celular,
                AnioAdmision = nuevaPersona.AnioAdmision,
                Sexo = nuevaPersona.Sexo,
                FechaNacimiento = nuevaPersona.FechaNacimiento,
                Usuarioid = nuevaPersona.Usuarioid,
                IdDepartamento = nuevaPersona.IdDepartamento,
                IdProvincia = nuevaPersona.IdProvincia,
                Token = token,
                Username = usuario.UserName,
                EndDate = usuario.EndDate
            };
        }
    }*/
    public class CreatePersonaHandler : IRequestHandler<CreatePersona, PersonaDTO>
    {

        private readonly IPersona _personarepository;

        public CreatePersonaHandler(IPersona personarepository)
        {
            _personarepository = personarepository;
        }

        public class ValidaPersona : AbstractValidator<CreatePersona>
        {
            public ValidaPersona()
            {
                RuleFor(x => x.NombreCompleto).NotEmpty().WithMessage("Ingrese el nombre completo, no se puede enviar un campo vacío");
                RuleFor(x => x.Celular).NotEmpty().WithMessage("El ingreso del número telefónico es obligatorio");
                RuleFor(x => x.Sexo).NotEmpty().WithMessage("Ingrese el dato de género, no se puede enviar un campo vacío");
                RuleFor(x => x.IdDepartamento).NotEmpty().WithMessage("Ingrese el departamento, no puede estar un campo vacío");
            }
        }



        public async Task<PersonaDTO> Handle(CreatePersona request, CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<PersonaSexo>(request.Sexo, out var sexoEnum))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El valor del sexo no es válido" });
            }
            var persona = new PersonaDTO
            {
                NombreCompleto = request.NombreCompleto,
                Ci = request.Ci,
                Correo = request.Correo,
                Celular = request.Celular,
                AnioAdmision = request.AnioAdmision,
                Sexo = sexoEnum.ToString(),
                FechaNacimiento = request.FechaNacimiento,
                Usuarioid = request.Usuarioid,
                IdDepartamento = request.IdDepartamento,
                IdProvincia = request.IdProvincia
            };

            var resultado = await _personarepository.RegisterPersona(persona, sexoEnum, cancellationToken);

            if (resultado == null )
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la persona, verifique que los datos enviados sean validos" });                
            }
            return resultado;
        }
    }
}
