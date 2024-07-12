using MediatR;

namespace EduServer_Plataform.Application.Services.Command.GrupoTurno
{
    public class DeleteGrupoTurno : IRequest<int>
    {
        public Guid IdGrupoTurno { get; set; }
    }
}
