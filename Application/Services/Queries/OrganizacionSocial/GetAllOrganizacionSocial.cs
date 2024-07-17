using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.OrganizacionSocial
{
    public class GetAllOrganizacionSocial : IRequest<List<OrganizacionSocialDTO>>
    {
    }
}
