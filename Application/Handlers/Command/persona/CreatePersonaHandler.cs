using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    public class CreatePersonaHandler : IRequestHandler<CreatePersona, Guid>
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
                RuleFor(x => x.NombreCompleto).NotEmpty().WithMessage("Ingrese el nombre completo no se puede envia un campo vacio");
                //RuleFor(x => x.Ci).Matches(@"^\d{5,10}([ -]\d[A-Z])?$").WithMessage("Ingrese una identificacion valida");
                //RuleFor(x => x.Correo).NotEmpty().WithMessage("No se puede enviar el campo vacio")
                //.EmailAddress().WithMessage("Ingrese un correo valido");
                RuleFor(x => x.Celular).NotEmpty().WithMessage("El ingreso de numero telefonico es obligatorio").Matches(@"^\d+$").WithMessage("Ingrese un numero telefonico valido");
                //RuleFor(x => x.AnioAdmision).NotEmpty();
                RuleFor(x => x.Sexo).NotEmpty().WithMessage("Ingrese el dato de género no se puede envia un campo vacio");
                RuleFor(x => x.Usuarioid).NotEmpty().WithMessage("Ingrese el usuario no puede estar un campo vacio");
                RuleFor(x => x.Departamentoid).NotEmpty().WithMessage("Ingrese el departamento no puede estar un campo vacio");
                //RuleFor(x => x.FechaNacimiento).NotEmpty().WithMessage("Campo Obligatorio")
                     //.Must(fecha => DateTime.Today.Subtract(fecha).TotalDays / 365.25 >= 13).WithMessage("Debes tener al menos 13 años");



            }
        }



        public async Task<Guid> Handle(CreatePersona request, CancellationToken cancellationToken)
        {

            var persona = new PersonaDTO
            {
                NombreCompleto = request.NombreCompleto,
                Ci = request.Ci,
                Correo = request.Correo,
                Celular = request.Celular,
                AnioAdmision = request.AnioAdmision,
                Sexo = request.Sexo,
                FechaNacimiento = request.FechaNacimiento,
                Usuarioid = request.Usuarioid,
                Departamentoid = request.Departamentoid,
                Provinciaid = request.Provinciaid
            };

            var resultado = await _personarepository.RegisterPersona(persona, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la persona, verifique que los datos enviados sean validos" });
        }
    }
}
