using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class PaisDTO : BaseEntity
    {
        public Guid IdPais { get; set; }
        public string Nombre { get; set; }
    }
}
