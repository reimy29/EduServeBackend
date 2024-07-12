using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class DeleteEstudiante : IRequest<int>
    {
        public string IdEstudiante { get; set; }
    }
}
