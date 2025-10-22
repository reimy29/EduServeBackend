using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class PersonaDTO: BaseEntity
    {
        public Guid IdPersona { get; set; }
        //public string NombreCompleto { get; set; }
        public string? Imagen { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string? Ci { get; set; }
        public string? Correo { get; set; }
        public string? Celular { get; set; }
        public string? CodigoRegion { get; set; }
        public DateTime? AnioAdmision { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public Guid IdDepartamento { get; set; }
        public Guid? IdProvincia { get; set; }
        public string Sexo { get; set; }
        public string? Usuarioid { get; set; }
       /* public DateTime EndDate { get; set; }
        public string? Username { get; set; }
        public string Token { get; set; }*/

    }
}
