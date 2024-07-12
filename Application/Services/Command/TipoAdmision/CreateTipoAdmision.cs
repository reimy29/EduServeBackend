using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAdmision
{
    public class CreateTipoAdmision : IRequest<Guid>
    {
        public string Nombre { get; set; }
    }
}
