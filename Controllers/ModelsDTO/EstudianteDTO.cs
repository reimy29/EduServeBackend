using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class EstudianteDTO: BaseEntity
    {
        public Guid IdPersona { get; set; }
        public Guid IdEstudiante { get; set; }
        public Guid? IdOrganizacionSocial { get; set; }
        public Guid IdTipoAdmision { get; set; }
        public string NombreCompleto { get; set; }
        public string Usuarioid { get; set; }
        public string Username { get; set; } // Nueva propiedad para Username
        //public UsuarioDto Usuario { get; set; }
        public List<RegistroDTO> Registros { get; set; }

    }
}
