using EduServer_Plataform.Application.Services.Queries.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.pais
{
    public class GetPaisIdHandler : IRequestHandler<GetPaisId, PaisDTO>
    {
        private readonly IPais _IPais;

        public GetPaisIdHandler(IPais pais) 
        {
            _IPais = pais;
        }

        public async Task<PaisDTO> Handle(GetPaisId request, CancellationToken cancellationToken)
        {
            var pais = await _IPais.ObtenerPaisId(request.IdPais);

            if (pais == null) 
            {
                throw new Exception("No se encontro el registro del pais");
            }

            return pais;
        }
    }
}
