using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class CursoExtraProgramaDTO : BaseEntity
    {
        public Guid IdCursoExtraPrograma { get; set; }
        public Guid IdCursoExtra { get; set; }
        public Guid IdPrograma { get; set; }
    }
}
