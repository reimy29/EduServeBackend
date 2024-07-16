using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class Departamento: BaseEntity
    {
        public Guid IdDepartamento { get; set; }
        public string Nombre { get; set; }
        public Guid IdPais { get; set; }
        public virtual Pais IdPaisNavigation { get; set; }
        public virtual ICollection<Provincia> Provincia { get; set; } = new HashSet<Provincia>();

        public virtual ICollection<Persona> Persona { get; set; } = new HashSet<Persona>();
    }
}
