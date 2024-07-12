using EduServer_Plataform.Application.Services.Queries.CursoExtra;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtra;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.cursoextra
{
    public class GetCursoExtraIdHandler : IRequestHandler<GetCursoExtraId, CursoExtraDTO>
    {
        private readonly ICursoExtra _ICursoExtra;

        public GetCursoExtraIdHandler(ICursoExtra cursoextra)
        {
            _ICursoExtra = cursoextra;
        }
        public async Task<CursoExtraDTO> Handle(GetCursoExtraId request, CancellationToken cancellationToken)
        {
            var cursoextra = await _ICursoExtra.ObtenerCursoExtraId(request.IdCursoExtra);
            if (cursoextra == null)
            {
                throw new Exception("No se encontro registro del curso extra");
            }

            return cursoextra;
        }

    }
}
