using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ModalidadDTO : BaseEntity
    {
        public Guid IdModalidad { get; set; }
        public string Nombre { get; set; }
    }
}
