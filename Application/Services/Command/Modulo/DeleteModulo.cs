using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modulo
{
    public class DeleteModulo : IRequest<int>
    {
        public Guid IdModulo { get; set; }
    }
}
