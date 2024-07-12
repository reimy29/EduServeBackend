using MediatR;

namespace EduServer_Plataform.Application.Services.Command.GrupoTurno
{
    public class CreateGrupoTurno : IRequest<Guid>
    {
        public Guid IdGrupo { get; set; }
        public Guid IdTurno { get; set; }
    }
}
