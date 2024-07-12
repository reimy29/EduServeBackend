using EduServer_Plataform.Application.Services.Queries.EleccionIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.EleccionIdioma;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.eleccionidioma
{
    public class GetEleccionIdiomaIdHandler : IRequestHandler<GetEleccionIdiomaId, EleccionIdiomaDTO>
    {
        private readonly IEleccionIdioma _IEleccionIdioma;

        public GetEleccionIdiomaIdHandler(IEleccionIdioma eleccionidioma)
        {
            _IEleccionIdioma = eleccionidioma;
        }
        public async Task<EleccionIdiomaDTO> Handle(GetEleccionIdiomaId request, CancellationToken cancellationToken)
        {
            var eleccionidioma = await _IEleccionIdioma.ObtenerEleccionIdiomaId(request.IdEleccionIdioma);
            if (eleccionidioma == null)
            {
                throw new Exception("No se encontro registro de la eleccion idioma");
            }

            return eleccionidioma;
        }

    }
}
