using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia
{
    public interface ITipoAsistencia
    {
        Task<IEnumerable<TipoAsistenciaDTO>> ObtenerTipoAsistencia();

        Task<TipoAsistenciaDTO> ObtenerTipoAsistenciaId(Guid id);

        Task<TipoAsistenciaDTO> RegisterTipoAsistencia(TipoAsistenciaDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateTipoAsistencia(TipoAsistenciaDTO param);

        Task<long> DeleteTipoAsistencia(long id);
    }
}
