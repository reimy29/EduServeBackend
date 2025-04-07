using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class PlazoNotasDTO : BaseEntity
    {
        public Guid IdPlazoNotas { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid? IdDocente { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool EsExtension { get; set; }
    }
}
