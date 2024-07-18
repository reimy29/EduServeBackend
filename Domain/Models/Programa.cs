using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class Programa: BaseEntity
    {
        public Guid IdPrograma { get; set; }
        public string Nombre { get; set; }
        public string Duracion { get; set; }
        public string TotalPrecio { get; set; }

        public virtual ICollection<ProgramaIdioma> ProgramaIdioma { get; set; } = new HashSet<ProgramaIdioma>();
        public virtual ICollection<Inscripcion> Inscripcion { get; set; } = new HashSet<Inscripcion>();
        public virtual ICollection<CursoExtraPrograma> CursoExtraPrograma { get; set; } = new HashSet<CursoExtraPrograma>();
    }
}
