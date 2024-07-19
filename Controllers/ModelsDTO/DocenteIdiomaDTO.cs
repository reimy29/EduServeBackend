using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class DocenteIdiomaDTO : BaseEntity
    {
        public Guid IdDocenteIdioma{ get; set; }
        public Guid IdDocente { get; set; }
        public Guid IdIdioma { get; set; }
    }
}
