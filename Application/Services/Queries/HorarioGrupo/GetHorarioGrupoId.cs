using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.HorarioGrupo
{
    public class GetHorarioGrupoId : IRequest<HorarioGrupoDTO>
    {
        public Guid IdHorarioGrupo { get; set; }
    }
}
