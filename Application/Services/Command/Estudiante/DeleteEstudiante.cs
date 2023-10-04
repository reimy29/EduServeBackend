using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class DeleteEstudiante : IRequest<int>
    {
        public string CodEstudiante { get; set; }
    }
}
