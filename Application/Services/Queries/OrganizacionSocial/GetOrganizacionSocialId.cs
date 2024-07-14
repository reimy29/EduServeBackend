using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.OrganizacionSocial
{
    public class GetOrganizacionSocialId : IRequest<OrganizacionSocialDTO>
    {
        public Guid IdOrganizacionSocial { get; set; }
    }
}
