using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Asistencia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.tipoasistencia
{
    public class CreateTipoAsistenciaHandler : IRequestHandler<CreateTipoAsistencia, TipoAsistenciaDTO>
    {
        private readonly ITipoAsistencia _tipoasistenciarepository;
        private readonly eduserverContext _context;
        public CreateTipoAsistenciaHandler(ITipoAsistencia tipoasistenciarepository, eduserverContext context)
        {
            _tipoasistenciarepository = tipoasistenciarepository;
            _context = context;
        }
        public class ValidaTipoAsistencia : AbstractValidator<CreateTipoAsistencia>
        {
            public ValidaTipoAsistencia()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío");

                RuleFor(x => x.Sigla)
                    .NotEmpty().WithMessage("Ingrese su sigla, no se puede enviar un campo vacío");
            }
        }
        public async Task<TipoAsistenciaDTO> Handle(CreateTipoAsistencia request, CancellationToken cancellationToken)
        {
            var tipoasistenciaData = new TipoAsistenciaDTO
            {
                Nombre = request.Nombre,
                Sigla = request.Sigla
            };

            var nuevoTipoAsistencia = await _tipoasistenciarepository.RegisterTipoAsistencia(tipoasistenciaData, cancellationToken);

            if (nuevoTipoAsistencia == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de tipo de asistencia, verifique que los datos enviados sean validos" });
            }
            return nuevoTipoAsistencia;
        }
    }
}
