using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Grupo
{
    public interface IGrupo
    {
        Task<IEnumerable<GrupoDTO>> ObtenerGrupo();

        Task<GrupoDTO> ObtenerGrupoId(Guid id);

        Task<GrupoDTO> RegisterGrupo(GrupoDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateGrupo(GrupoDTO param);

        Task<long> DeleteGrupo(long id);
    }
}
