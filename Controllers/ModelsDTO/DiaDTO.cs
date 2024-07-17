using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class DiaDTO : BaseEntity
    {
        public Guid IdDia { get; set; }
        public string Nombre { get; set; }

    }
}
