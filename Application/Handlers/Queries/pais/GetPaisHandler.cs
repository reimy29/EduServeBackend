using EduServer_Plataform.Application.Services.Queries.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.pais
{
    public class GetPaisHandler : IRequestHandler<GetPais, PaisDTO>
    {
        private readonly IPais _IPais;

        public GetPaisHandler(IPais pais) 
        {
            _IPais = pais;
        }

        public async Task<PaisDTO> Handle(GetPais request, CancellationToken cancellationToken)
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
