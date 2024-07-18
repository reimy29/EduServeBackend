using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Unidad
{
    public interface IUnidad
    {
        Task<IEnumerable<UnidadDTO>> ObtenerUnidad();

        Task<UnidadDTO> ObtenerUnidadId(Guid id);

        Task<UnidadDTO> RegisterUnidad(UnidadDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateUnidad(UnidadDTO param);

        Task<long> DeleteUnidad(long id);
    }
}
