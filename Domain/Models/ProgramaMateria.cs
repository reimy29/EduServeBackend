using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class ProgramaMateria : BaseEntity
    {
        public Guid IdPrograma { get; set; }
        public Guid IdMateria { get; set; }

        public Programa IdProgramaNavigation { get; set; }
        public Materia IdMateriaNavigation { get; set; }
    }
}
