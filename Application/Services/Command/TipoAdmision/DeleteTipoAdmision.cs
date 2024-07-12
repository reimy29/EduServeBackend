using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAdmision
{
    public class DeleteTipoAdmision : IRequest<int>
    {
        public Guid IdTipoAdmision { get; set; }
    }
}
