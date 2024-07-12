using EduServer_Plataform.Application.Services.Queries.Inscripcion;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Inscripcion;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.inscripcion
{
    public class GetInscripcionIdHandler : IRequestHandler<GetInscripcionId, InscripcionDTO>
    {
        private readonly IInscripcion _IInscipcion;

        public GetInscripcionIdHandler(IInscripcion inscripcion)
        {
            _IInscipcion = inscripcion;
        }
        public async Task<InscripcionDTO> Handle(GetInscripcionId request, CancellationToken cancellationToken)
        {
            var inscripcion = await _IInscipcion.ObtenerInscripcionId(request.IdInscripcion);
            if (inscripcion == null)
            {
                throw new Exception("No se encontro registro de la inscripcion");
            }

            return inscripcion;
        }

    }
}
