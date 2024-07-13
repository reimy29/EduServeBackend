using EduServer_Plataform.Application.Services.Queries.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.pais
{
    public class GetAllPaisHandler : IRequestHandler<GetAllPais, List<PaisDTO>>
    {
        private readonly IPais _IPais;

        public GetAllPaisHandler(IPais pais)
        {
            _IPais = pais;
        }

        public async Task<List<PaisDTO>> Handle(GetAllPais request, CancellationToken cancellationToken)
        {
            var paises = await _IPais.ObtenerAllPais();
            return paises.ToList();  // Conversión explícita a List<PaisDTO>
        }
    }
}
