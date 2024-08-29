using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    public class UpdatePersonaHandler : IRequestHandler<UpdatePersona, PersonaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdatePersonaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaPersona : AbstractValidator<UpdatePersona>
        {
            public ValidaPersona()
            {
                //RuleFor(x => x.NombreCompleto).MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres");
                RuleFor(x => x.Nombre).MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres");
                RuleFor(x => x.Apellido).MaximumLength(100).WithMessage("El apellido no puede exceder los 100 caracteres");
            }
        }

        public async Task<PersonaDTO> Handle(UpdatePersona request, CancellationToken cancellationToken)
        {
            var persona = (Persona)_httpContextAccessor.HttpContext.Items["Persona"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            //persona.NombreCompleto = request.NombreCompleto ?? persona.NombreCompleto;
            persona.Nombre = request.Nombre ?? persona.Nombre;
            persona.Apellido = request.Apellido ?? persona.Apellido;
            persona.Ci = request.Ci ?? persona.Ci;

            persona.FechaNacimiento = request.FechaNacimiento ?? persona.FechaNacimiento;
            persona.IdDepartamento = request.IdDepartamento ?? persona.IdDepartamento;
            persona.IdProvincia = request.IdProvincia ?? persona.IdProvincia;

            persona.Correo = request.Correo ?? persona.Correo;
            persona.Celular = request.Celular ?? persona.Celular;

            persona.AnioAdmision = request.AnioAdmision ?? persona.AnioAdmision;
            persona.ActualizadoEn = DateTime.Now;
            persona.ActualizadoPor = userNameSesion;
            if (Enum.TryParse(request.Sexo, out PersonaSexo sexo))
            {
                persona.Sexo = sexo;
            }
            else
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El valor de sexo no es válido" });
            }
            await _context.SaveChangesAsync(cancellationToken);
            var personaActualizado = _mapper.Map<PersonaDTO>(persona);
            return personaActualizado;
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron actualizar los datos, intente nuevamente" });
        }
    }
}
