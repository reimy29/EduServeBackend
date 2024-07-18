using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class OrganizacionSocial : BaseEntity
    {
        public Guid IdOrganizacionSocial { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public virtual ICollection<Estudiante> Estudiante { get; set; } = new HashSet<Estudiante>();
    }
}
