using EduServer_Plataform.Application.Services.Command.Inscripcion;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Inscripcion;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.inscripcion
{
    public class CreateInscripcionHandler : IRequestHandler<CreateInscripcion, InscripcionDTO>
    {
        private readonly IInscripcion _inscripcionrepository;
        private readonly eduserverContext _context;

        public CreateInscripcionHandler(IInscripcion inscripcionrepository, eduserverContext context)
        {
            _inscripcionrepository = inscripcionrepository;
            _context = context;
        }
        public class ValidaInscripcion : AbstractValidator<CreateInscripcion>
        {
            public ValidaInscripcion()
            {
                
                RuleFor(x => x.IdEstudiante).NotEmpty().WithMessage("Ingrese el estudiante no puede estar un campo vacio");
            }
        }

        public async Task<InscripcionDTO> Handle(CreateInscripcion request, CancellationToken cancellationToken)
        {

            var inscripcionData = new InscripcionDTO
            {
      
               /* MetodoPago = request.MetodoPago,*/
                Descripcion = request.Descripcion.Trim(),
                IdPrograma = request.IdPrograma,
                IdEstudiante = request.IdEstudiante,
                IdCursoExtra = request.IdCursoExtra
            };

            var nuevoInscripcion = await _inscripcionrepository.RegisterInscripcion(inscripcionData, cancellationToken);

            if (nuevoInscripcion == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del la inscripcion, verifique que los datos enviados sean validos" });
            }
            return nuevoInscripcion;
        }

    }
}
