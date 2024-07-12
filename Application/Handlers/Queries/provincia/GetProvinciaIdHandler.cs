using EduServer_Plataform.Application.Services.Queries.Provincia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Provincia;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.provincia
{
    public class GetProvinciaIdHandler : IRequestHandler<GetProvincia, ProvinciaDTO>
    {
        private readonly IProvincia _IProvincia;

        public GetProvinciaIdHandler(IProvincia provincia)
        {
            _IProvincia = provincia;
        }

        public async Task<ProvinciaDTO> Handle(GetProvincia request, CancellationToken cancellationToken)
        {
            var provincia = await _IProvincia.ObtenerProvinciaId(request.IdProvincia);

            if (provincia == null) 
            {
                throw new Exception("No se encontro el registro de la provincia");
            }

            return provincia;
        }
    }
}
