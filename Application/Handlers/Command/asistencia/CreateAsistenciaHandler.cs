using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Asistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.asistencia
{
    public class CreateAsistenciaHandler : IRequestHandler<CreateAsistencia, AsistenciaDTO>
    {
        private readonly IAsistencia _asistenciarepository;
        private readonly eduserverContext _context;
        public CreateAsistenciaHandler(IAsistencia asistenciarepository, eduserverContext context)
        {
            _asistenciarepository = asistenciarepository;
            _context = context;
        }

        public class ValidaAsistencia : AbstractValidator<CreateAsistencia>
        {
            public ValidaAsistencia()
            {
                RuleFor(x => x.FechaAsistencia)
                   .NotEmpty().WithMessage("Ingrese la fecha de asistencia, no se puede enviar un campo vacío");

                RuleFor(x => x.IdTipoAsistencia)
                    .NotEmpty().WithMessage("Ingrese el tipo de asistencia, no se puede enviar un campo vacío");
                RuleFor(x => x.IdRegistro)
                    .NotEmpty().WithMessage("Ingrese el registro, no se puede enviar un campo vacío");
            }
        }
        public async Task<AsistenciaDTO> Handle(CreateAsistencia request, CancellationToken cancellationToken)
        {
            var asistenciaData = new AsistenciaDTO
            {
                FechaAsistencia = request.FechaAsistencia,
                IdTipoAsistencia = request.IdTipoAsistencia,
                IdRegistro = request.IdRegistro
            };

            var nuevoAsistencia = await _asistenciarepository.RegisterAsistencia(asistenciaData, cancellationToken);

            if (nuevoAsistencia == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la asistencia, verifique que los datos enviados sean validos" });
            }
            return nuevoAsistencia;
        }
    }
}
