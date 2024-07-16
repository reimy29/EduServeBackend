using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAdmision
{
    public interface ITipoAdmision
    {
        Task<IEnumerable<TipoAdmisionDTO>> ObtenerTipoAdmision();

        Task<TipoAdmisionDTO> ObtenerTipoAdmisionId(Guid id);

        Task<TipoAdmisionDTO> RegisterTipoAdmision(TipoAdmisionDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateTipoAdmision(TipoAdmisionDTO param);

        Task<long> DeleteTipoAdmision(long id);
    }
}
