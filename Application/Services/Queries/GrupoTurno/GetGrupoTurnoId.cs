using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.GrupoTurno
{
    public class GetGrupoTurnoId : IRequest<GrupoTurnoDTO>
    {
        public Guid IdGrupoTurno { get; set; }
    }
}
