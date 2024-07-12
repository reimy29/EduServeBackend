using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class Modalidad
    {
        public Guid IdModalidad { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Grupo> Grupo { get; set; } = new HashSet<Grupo>();
    }
}
