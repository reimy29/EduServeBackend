using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class DeleteGrupo : IRequest<int>
    {
        public Guid IdGrupo { get; set; }
    }
}
