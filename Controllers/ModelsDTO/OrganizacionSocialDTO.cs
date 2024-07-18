using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class OrganizacionSocialDTO : BaseEntity
    {
        public Guid IdOrganizacionSocial { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}
