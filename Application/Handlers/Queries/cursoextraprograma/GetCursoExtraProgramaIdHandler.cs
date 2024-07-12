using EduServer_Plataform.Application.Services.Queries.CursoExtraPrograma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtraPrograma;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.cursoextraprograma
{
    public class GetCursoExtraProgramaIdHandler : IRequestHandler<GetCursoExtraProgramaId, CursoExtraProgramaDTO>
    {
        private readonly ICursoExtraPrograma _ICursoExtraPrograma;

        public GetCursoExtraProgramaIdHandler(ICursoExtraPrograma cursoextraprograma)
        {
            _ICursoExtraPrograma = cursoextraprograma;
        }
        public async Task<CursoExtraProgramaDTO> Handle(GetCursoExtraProgramaId request, CancellationToken cancellationToken)
        {
            var cursoextraprograma = await _ICursoExtraPrograma.ObtenerCursoExtraProgramaId(request.IdCursoExtraPrograma);
            if (cursoextraprograma == null)
            {
                throw new Exception("No se encontro registro del curso extra programa");
            }

            return cursoextraprograma;
        }
    }
}
