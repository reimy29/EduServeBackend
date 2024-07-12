using EduServer_Plataform.Application.Services.Queries.Nivel;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Nivel;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.nivel
{
    public class GetNivelIdHandler : IRequestHandler<GetNivelId, NivelDTO>
    {
        private readonly INivel _Nivel;

        public GetNivelIdHandler(INivel nivel)
        {
            _Nivel = nivel;
        }
        public async Task<NivelDTO> Handle(GetNivelId request, CancellationToken cancellationToken)
        {
            var nivel = await _Nivel.ObtenerNivelId(request.IdNivel);
            if (nivel == null)
            {
                throw new Exception("No se encontro registro del nivel");
            }

            return nivel;
        }
    }
}
