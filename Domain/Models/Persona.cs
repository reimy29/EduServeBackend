using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Models
{
    public enum PersonaSexo
    {
        Masculino,
        Femenino,
        Otro
    }
    public partial class Persona : BaseEntity
    {
        
        public Guid IdPersona { get; set; }
        //public string NombreCompleto { get; set; }
        public string? Imagen { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Celular { get; set; }
        public string? Correo { get; set; }
        public string? Ci { get; set; }
        public string? CodigoRegion { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public DateTime? AnioAdmision { get; set; }
        public Guid IdDepartamento { get; set; }
        public Guid? IdProvincia { get; set; }
        public PersonaSexo Sexo { get; set; } = PersonaSexo.Otro;
        public string Usuarioid { get; set; }
        
        public virtual ICollection<Docente> Docente { get; set; } = new HashSet<Docente>();
        public virtual ICollection<Estudiante> Estudiante { get; set; } = new HashSet<Estudiante>();

        public virtual UserValidate IdUserNavigation { get; set; }
        public virtual Departamento IdDepartamentoNavigation { get; set; }
        public virtual Provincia IdProvinciaNavigation { get; set; }
    }
}
