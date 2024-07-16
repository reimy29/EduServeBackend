using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class TipoAdmisionDTO : BaseEntity
    {
        public Guid IdTipoAdmision { get; set; }
        public string Nombre { get; set; }
    }
}
