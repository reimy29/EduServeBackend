using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class Provincia : BaseEntity
    {
        public Guid IdProvincia { get; set; }
        public string Nombre { get; set; }
        public Guid IdDepartamento { get; set; }
        public virtual Departamento IdDepartamentoNavigation { get; set; }
        public virtual ICollection<Persona> Persona { get; set; } = new HashSet<Persona>();
    }
}
