using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class ProgramaIdioma : BaseEntity
    {
        public Guid IdProgramaIdioma { get; set; }
        public Guid IdPrograma { get; set; }
        public Guid IdIdioma { get; set; }

        public Programa IdProgramaNavigation { get; set; }
        public Idioma IdIdiomaNavigation { get; set; }
    }
}
