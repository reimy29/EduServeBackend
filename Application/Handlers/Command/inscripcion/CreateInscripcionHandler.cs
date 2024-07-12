using EduServer_Plataform.Application.Services.Command.Inscripcion;
using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Inscripcion;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.inscripcion
{
    public class CreateInscripcionHandler : IRequestHandler<CreateInscripcion, Guid>
    {
        private readonly IInscripcion _inscripcionrepository;

        public CreateInscripcionHandler(IInscripcion inscripcionrepository)
        {
            _inscripcionrepository = inscripcionrepository;
        }
        public class ValidaInscripcion : AbstractValidator<CreateInscripcion>
        {
            public ValidaInscripcion()
            {
                
                RuleFor(x => x.IdEstudiante).NotEmpty().WithMessage("Ingrese la persona no puede estar un campo vacio");
            }
        }

        public async Task<Guid> Handle(CreateInscripcion request, CancellationToken cancellationToken)
        {

            var inscripcion = new InscripcionDTO
            {
      
               /* MetodoPago = request.MetodoPago,*/
                Descripcion = request.Descripcion,
                IdPrograma = request.IdPrograma,
                IdEstudiante = request.IdEstudiante,
                IdCursoExtra = request.IdCursoExtra
            };

            var resultado = await _inscripcionrepository.RegisterInscripcion(inscripcion, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la inscripcion, verifique que los datos enviados sean validos" });
        }

    }
}
