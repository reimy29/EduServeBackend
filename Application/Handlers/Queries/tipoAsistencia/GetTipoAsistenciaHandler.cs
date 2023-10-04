using EduServer_Plataform.Application.Services.Queries.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.tipoAsistencia
{
    public class GetTipoAsistenciaHandler : IRequestHandler<GetTipoAsistencia,IEnumerable<TipoDTO>>
    {
        private readonly ITipo _tiporepository;

        public GetTipoAsistenciaHandler(ITipo tiporepository)
        {
            _tiporepository = tiporepository;
        }

        public async Task<IEnumerable<TipoDTO>> Handle(GetTipoAsistencia request, CancellationToken cancellationToken)
        {
            var resultado = await _tiporepository.ObtenerTipo();
            return resultado.ToList();
        }
    }
}
