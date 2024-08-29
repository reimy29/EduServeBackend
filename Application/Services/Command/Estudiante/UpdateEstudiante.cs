using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class UpdateEstudiante : IRequest<EstudianteDTO>
    {
        public Guid? IdEstudiante { get; set; }
        //public Guid? IdOrganizacionSocial { get; set; }
        public string OrganizacionSocial { get; set; }
        public Guid? IdTipoAdmision { get; set; }
    }
}
