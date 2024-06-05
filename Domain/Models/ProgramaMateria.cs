using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class ProgramaMateria
    {
        public Guid IdPrograma { get; set; }
        public Guid IdMateria { get; set; }

        public Programa IdProgramaNavigation { get; set; }
        public Materia IdMateriaNavigation { get; set; }
    }
}
