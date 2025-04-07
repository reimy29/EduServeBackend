using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Models
{
    public partial class Docente : BaseEntity
    {
        public Guid IdDocente { get; set; }
        public Guid IdPersona { get; set; }
        public byte[]? Cv { get; set; }

        public virtual Persona IdPersonaNavigation { get; set; }
        public virtual ICollection<DocenteIdioma> DocenteIdioma { get; set; } = new HashSet<DocenteIdioma>();
        public virtual ICollection<Grupo> Grupo { get; set; } = new HashSet<Grupo>();
        public virtual ICollection<PlazoNotas> PlazoNotas { get; set; } = new HashSet<PlazoNotas>();

    }
}