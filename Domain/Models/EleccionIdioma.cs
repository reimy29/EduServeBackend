using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class EleccionIdioma : BaseEntity
    {
        public Guid IdEleccionIdioma { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdInscripcion { get; set; }
        public Guid IdModulo { get; set; }

        public virtual Idioma IdIdiomaNavigation { get; set; }
        public virtual Inscripcion IdInscripcionNavigation { get; set; }
        public virtual Modulo IdModuloNavigation { get; set; }
    }
}
