using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class EleccionIdiomaDTO : BaseEntity
    {
        public Guid IdIdioma { get; set; }
        public Guid IdInscripcion { get; set; }
        public Guid IdModulo { get; set; }
    }
}
