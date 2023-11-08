using EduServer_Plataform.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class PersonaDTO
    {
        public Guid IdPersona { get; set; }
        public string NombreCompleto { get; set; }
        public long Celular { get; set; }
        public string Correo { get; set; }
        public string Ci { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Departamento { get; set; }
        public string Sexo { get; set; }
        public DateTime? AnioAdmision { get; set; }
        public string Usuarioid { get; set; }
    }
}
