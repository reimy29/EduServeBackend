using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class CreateEstudiante : IRequest<string>
    {
        public Guid? IdPersona { get; set; }
        public Guid? IdPrograma { get; set; }
    }
}
