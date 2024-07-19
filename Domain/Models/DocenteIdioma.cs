using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class DocenteIdioma : BaseEntity
    {
        public Guid IdDocenteIdioma { get; set; }
        public Guid IdDocente { get; set; }
        public Guid IdIdioma { get; set; }

        public virtual Docente IdDocenteNavigation { get; set; }
        public virtual Idioma IdIdiomaNavigation { get; set; }
    }
}
