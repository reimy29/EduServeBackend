using EduServer_Plataform.Application.Services.Queries.Modalidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modalidad;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modalidad
{
    public class GetModalidadIdHandler : IRequestHandler<GetModalidadId, ModalidadDTO>
    {
        private readonly IModalidad _IModalidad;

        public GetModalidadIdHandler(IModalidad modalidad)
        {
            _IModalidad = modalidad;
        }
        public async Task<ModalidadDTO> Handle(GetModalidadId request, CancellationToken cancellationToken)
        {
            var modalidad = await _IModalidad.ObtenerModalidadId(request.IdModalidad);
            if (modalidad == null)
            {
                throw new Exception("No se encontro registro de modalidad");
            }

            return modalidad;
        }
    }
}
