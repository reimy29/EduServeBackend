using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class IdiomaDTO : BaseEntity
    {
        public Guid? IdIdioma { get; set; }
        public string Sigla { get; set; }
        public string Nombre { get; set; }
    }
}
