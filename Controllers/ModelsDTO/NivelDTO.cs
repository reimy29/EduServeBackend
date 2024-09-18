using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class NivelDTO: BaseEntity
    {
        public Guid? IdNivel { get; set; }
        public string Nombre { get; set; }
        public string Sigla { get; set; }
    }
}
