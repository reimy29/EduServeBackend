using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Asistencia
{
    public interface IAsistencia
    {
        Task<IEnumerable<AsistenciaDTO>> ObtenerAsistencia();

        Task<AsistenciaDTO> ObtenerAsistenciaId(Guid id);

        Task<AsistenciaDTO> RegisterAsistencia(AsistenciaDTO data, CancellationToken cancellationToken);

        Task<long> UpdateAsistencia(AsistenciaDTO param);

        Task<long> DeleteAsistencia(long id);
    }
}
