using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class EstudianteDTO: BaseEntity
    {
        public Guid IdPersona { get; set; }
        public Guid IdEstudiante { get; set; }
        public String? OrganizacionSocial { get; set; }
        public int? Credito { get; set; } = 0;
        public Guid IdTipoAdmision { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Usuarioid { get; set; }
        public string Username { get; set; }       
        public List<RegistroDTO> Registros { get; set; }
    }
}
