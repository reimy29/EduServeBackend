using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class TipoAsistenciaDTO : BaseEntity
    {
        public Guid IdTipoAsistencia { get; set; }
        public string Nombre { get; set; }
        public string Sigla { get; set; }
    }
}
