using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Provincia
{
    public interface IProvincia
    {
        Task<IEnumerable<ProvinciaDTO>> ObtenerProvincia();
        Task<ProvinciaDTO> ObtenerProvinciaId(Guid id);
        Task<ProvinciaDTO> RegisterProvincia(ProvinciaDTO data, CancellationToken cancellationToken);
        Task<long> UpdateProvincia(ProvinciaDTO param);
        Task<long> DeleteProvincia(long id);
    }
}
