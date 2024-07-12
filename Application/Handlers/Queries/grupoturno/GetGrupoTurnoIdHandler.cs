using EduServer_Plataform.Application.Services.Queries.GrupoTurno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.GrupoTurno;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.grupoturno
{
    public class GetGrupoTurnoIdHandler : IRequestHandler<GetGrupoTurnoId, GrupoTurnoDTO>
    {
        private readonly IGrupoTurno _IGrupoTurno;

        public GetGrupoTurnoIdHandler(IGrupoTurno grupoturno)
        {
            _IGrupoTurno = grupoturno;
        }
        public async Task<GrupoTurnoDTO> Handle(GetGrupoTurnoId request, CancellationToken cancellationToken)
        {
            var grupoturno = await _IGrupoTurno.ObtenerGrupoTurnoId(request.IdGrupoTurno);
            if (grupoturno == null)
            {
                throw new Exception("No se encontro registro del grupo turno");
            }

            return grupoturno;
        }
    }
}
