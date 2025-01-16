using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class AsistenciaDTO : BaseEntity
    {
        public Guid IdAsistencia { get; set; }
        public DateTime FechaAsistencia { get; set; }
        public Guid IdTipoAsistencia { get; set; }
        public Guid IdRegistro { get; set; }
    }
}
