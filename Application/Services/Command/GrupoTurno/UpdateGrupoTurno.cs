using MediatR;

namespace EduServer_Plataform.Application.Services.Command.GrupoTurno
{
    public class UpdateGrupoTurno : IRequest<int>
    {
        public Guid IdGrupoTurno { get; set; }
        public Guid? IdGrupo { get; set; }
        public Guid? IdTurno { get; set; }
    }
}
