using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.HorarioGrupo
{
    public class CreateHorarioGrupo : IRequest<HorarioGrupoDTO>
    {
        public int? NroAula { get; set; }
        public Guid IdHorario { get; set; }
        public Guid IdGrupo { get; set; }
    }
}
