using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.OrganizacionSocial
{
    public interface IOrganizacionSocial
    {
        Task<IEnumerable<OrganizacionSocialDTO>> ObtenerOrganizacionSocial();

        Task<OrganizacionSocialDTO> ObtenerOrganizacionSocialId(Guid id);

        Task<OrganizacionSocialDTO> RegisterOrganizacionSocial(OrganizacionSocialDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateOrganizacionSocial(OrganizacionSocialDTO param);

        Task<long> DeleteOrganizacionSocial(long id);
    }
}
