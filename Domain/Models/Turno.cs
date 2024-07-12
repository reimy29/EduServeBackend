using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class Turno : BaseEntity
    {
        public Guid IdTurno { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Grupo> Grupo { get; set; } = new HashSet<Grupo>();
    }
}
