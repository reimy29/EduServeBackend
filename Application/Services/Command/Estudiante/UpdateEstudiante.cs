using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class UpdateEstudiante : IRequest<int>
    {
        public Guid? IdEstudiante { get; set; }
        public Guid? IdOrganizacionSocial { get; set; }
        public Guid? IdPersona { get; set; }
        public Guid? IdTipoAdmision { get; set; }
    }
}
