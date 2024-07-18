using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class TurnoDTO : BaseEntity
    {
        public Guid? IdTurno { get; set; }
        public string Nombre { get; set; }
    }
}
