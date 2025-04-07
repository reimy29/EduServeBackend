using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class PlazoNotas : BaseEntity
    {
        public Guid IdPlazoNotas { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid? IdDocente { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool EsExtension { get; set; }
        public virtual Grupo IdGrupoNavigation { get; set; }
        public virtual Docente? IdDocenteNavigation { get; set; }
    }
}
