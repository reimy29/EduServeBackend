using EduServer_Plataform.Application.Services.Queries.Unidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Unidad;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.unidad
{
    public class GetUnidadIdHandler : IRequestHandler<GetUnidadId, UnidadDTO>
    {
        private readonly IUnidad _IUnidad;

        public GetUnidadIdHandler(IUnidad unidad)
        {
            _IUnidad = unidad;
        }
        public async Task<UnidadDTO> Handle(GetUnidadId request, CancellationToken cancellationToken)
        {
            var unidad = await _IUnidad.ObtenerUnidadId(request.IdUnidad);
            if (unidad == null)
            {
                throw new Exception("No se encontro registro de la unidad");
            }

            return unidad;
        }
    }
}
