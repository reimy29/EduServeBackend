using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class DeleteModuloHandler : IRequest<int>
    {
        public Guid IdModulo { get; set; }
    }
}
