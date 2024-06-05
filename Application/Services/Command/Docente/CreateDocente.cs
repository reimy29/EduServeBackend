using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Docente
{
    public class CreateDocente : IRequest<int>
    {
        public string? Cv { get; set; }
        public Guid IdPersona { get; set; }
    }
}
