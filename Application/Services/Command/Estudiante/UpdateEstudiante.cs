using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class UpdateEstudiante : IRequest<int>
    {
       
        public Guid IdPersona { get; set; }
        public string? Org_Social { get; set; }
        public Guid IdTipoAdmision { get; set; }
    }
}
