using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Docente
{
    public class UpdateDocente : IRequest<int>
    {
        public Guid IdPersona { get; set; }
        public string? Cv { get; set; }
    }
}
