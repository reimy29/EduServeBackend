using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class CursoExtraPrograma : BaseEntity
    {
        public Guid IdCursoExtraPrograma { get; set; }
        public Guid IdCursoExtra { get; set; }
        public Guid IdPrograma { get; set; }

        public virtual CursoExtra IdCursoExtraNavigation { get; set; }
        public virtual Programa IdProgramaNavigation { get; set; }
    }
}
