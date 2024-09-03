using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class DocenteDTO: BaseEntity
    {   
        public Guid? IdDocente { get; set; }
        public Guid IdPersona { get; set; }
        public byte[]? Cv { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string UserName { get; set; }
        public PersonaDTO Persona { get; set; }
    }
}
