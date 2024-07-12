using System.Collections.ObjectModel;

namespace EduServer_Plataform.Domain.Models
{
    public class Pais:BaseEntity
    { 
        public Guid IdPais { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Departamento> Departamento { get; set; } = new HashSet<Departamento>();
    }
}
