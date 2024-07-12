using EduServer_Plataform.Application.Services.Queries.TipoAdmision;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAdmision;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.tipoadmision
{
    public class GetTipoAdmisionIdHandler : IRequestHandler<GetTipoAdmisionId, TipoAdmisionDTO>
    {
        private readonly ITipoAdmision _ITipoAdmision;

        public GetTipoAdmisionIdHandler(ITipoAdmision tipoadmision)
        {
            _ITipoAdmision = tipoadmision;
        }

        public async Task<TipoAdmisionDTO> Handle(GetTipoAdmisionId request, CancellationToken cancellationToken)
        {
            var tipoadmision = await _ITipoAdmision.ObtenerTipoAdmisionId(request.IdTipoAdmision);

            if (tipoadmision == null)
            {
                throw new Exception("No se encontro el registro del pais");
            }

            return tipoadmision;
        }

    }
}
