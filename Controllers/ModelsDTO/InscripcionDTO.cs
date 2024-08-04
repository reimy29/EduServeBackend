using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class InscripcionDTO : BaseEntity
    {   
        public Guid IdInscripcion { get; set; }
        public Guid IdEstudiante { get; set; }
        public string? Descripcion { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid? IdCursoExtra { get; set; }
    }
}
