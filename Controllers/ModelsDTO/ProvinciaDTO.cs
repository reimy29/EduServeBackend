using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ProvinciaDTO : BaseEntity
    {
        public Guid IdProvincia { get; set; }
        public string Nombre { get; set; }
        public Guid? IdDepartamento { get; set; }
    }
}
