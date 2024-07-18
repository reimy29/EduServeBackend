using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.OrganizacionSocial
{
    public class UpdateOrganizacionSocial : IRequest<OrganizacionSocialDTO>
    {
        public Guid IdOrganizacionSocial { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}
