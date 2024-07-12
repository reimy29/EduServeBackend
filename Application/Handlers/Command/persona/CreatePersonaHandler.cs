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
<<<<<<< HEAD
                RuleFor(x => x.NombreCompleto).NotEmpty();
                RuleFor(x => x.Celular).NotEmpty().WithMessage("El ingreso de numero telefonico es obligatorio").NotEqual(0).WithMessage("Ingrese un numero telefonico valido");
                RuleFor(x => x.Correo).NotEmpty().WithMessage("No se puede enviar el campo vacio")
                    .EmailAddress().WithMessage("Ingrese un correo valido");
                RuleFor(x => x.Ci).Matches(@"^\d{5,10}([ -]\d[A-Z])?$").WithMessage("Ingrese una identificacion valida");
                /*RuleFor(x => x.FechaNacimiento).NotEmpty().WithMessage("Campo Obligatorio")
                     .Must(fecha => DateTime.Today.Subtract(fecha).TotalDays / 365.25 >= 13).WithMessage("Debes tener al menos 13 años");*/
                RuleFor(x => x.IdDepartamento).NotEmpty();
                RuleFor(x => x.IdProvincia).NotEmpty();
                RuleFor(x => x.Sexo).NotEmpty();
                RuleFor(x => x.AnioAdmision).NotEmpty();
=======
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


>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763

            }
        }



        public async Task<Guid> Handle(CreatePersona request, CancellationToken cancellationToken)
        {

            var persona = new PersonaDTO
            {
                NombreCompleto = request.NombreCompleto,
<<<<<<< HEAD
                /*Celular = request.Celular,*/
                Correo = request.Correo,
                Ci = request.Ci,
                FechaNacimiento = request.FechaNacimiento,
                IdDepartamento = request.IdDepartamento,
                IdProvincia = request.IdProvincia,
                Sexo = request.Sexo,
                AnioAdmision = request.AnioAdmision,
               /* Usuarioid = request.Usuario*/
=======
                Ci = request.Ci,
                Correo = request.Correo,
                Celular = request.Celular,
                AnioAdmision = request.AnioAdmision,
                Sexo = request.Sexo,
                FechaNacimiento = request.FechaNacimiento,
                Usuarioid = request.Usuarioid,
                Departamentoid = request.Departamentoid,
                Provinciaid = request.Provinciaid
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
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
