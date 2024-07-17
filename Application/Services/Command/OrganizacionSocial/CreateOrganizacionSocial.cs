using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.OrganizacionSocial
{
    public class CreateOrganizacionSocial : IRequest<OrganizacionSocialDTO>
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}
