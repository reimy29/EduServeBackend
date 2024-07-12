using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class Nivel: BaseEntity
    {
        public Guid IdNivel { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Modulo> Modulo { get; set; } = new HashSet<Modulo>();
    }
}
