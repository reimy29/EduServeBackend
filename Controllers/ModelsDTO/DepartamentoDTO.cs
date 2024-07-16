using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class DepartamentoDTO : BaseEntity
    {
        public Guid IdDepartamento { get; set; }
        public string Nombre { get; set; }
        public Guid? IdPais { get; set; }
    }
}
