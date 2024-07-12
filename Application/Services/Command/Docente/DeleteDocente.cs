using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Docente
{
    public class DeleteDocente : IRequest<int>
    {
        public Guid IdDocente { get; set; }
        public Guid IdPersona { get; set; }
    }
}
