using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class TipoAdmision : BaseEntity
    {
        public Guid IdTipoAdmision { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Estudiante> Estudiante { get; set; } = new HashSet<Estudiante>();
    }
}
