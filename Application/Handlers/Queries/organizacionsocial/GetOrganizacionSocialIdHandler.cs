using EduServer_Plataform.Application.Services.Queries.OrganizacionSocial;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.OrganizacionSocial;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.organizacionsocial
{
    public class GetOrganizacionSocialIdHandler : IRequestHandler<GetOrganizacionSocialId, OrganizacionSocialDTO>
    {
        private readonly IOrganizacionSocial _IOrganizacionSocial;

        public GetOrganizacionSocialIdHandler(IOrganizacionSocial organizacionsocial)
        {
            _IOrganizacionSocial = organizacionsocial;
        }
        public async Task<OrganizacionSocialDTO> Handle(GetOrganizacionSocialId request, CancellationToken cancellationToken)
        {
            var organizacionsocial = await _IOrganizacionSocial.ObtenerOrganizacionSocialId(request.IdOrganizacionSocial);
            if (organizacionsocial == null)
            {
                throw new Exception("No se encontro el registro del organizacion social ");
            }

            return organizacionsocial;
        }
    }
}
