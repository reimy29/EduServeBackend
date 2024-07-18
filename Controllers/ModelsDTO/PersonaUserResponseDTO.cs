using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class PersonaUserResponseDTO
    {
        public UsuarioDto Usuario { get; set; }
        public PersonaDTO Persona { get; set; }
    }
}
