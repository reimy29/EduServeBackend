using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ProgramaIdiomaDTO : BaseEntity
    {
        public Guid IdProgramaIdioma { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid? IdIdioma { get; set; }
    }
}
