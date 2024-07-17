using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ProgramaDTO : BaseEntity
    {
        public Guid IdPrograma { get; set; }
        public string Nombre { get; set; }
        public string Duracion { get; set; }
        public string TotalPrecio { get; set; }
    }
}
