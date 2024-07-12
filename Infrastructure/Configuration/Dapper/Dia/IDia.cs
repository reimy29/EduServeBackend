using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Dia
{
    public interface IDia
    {
        Task<IEnumerable<DiaDTO>> ObtenerDia();

        Task<DiaDTO> ObtenerDiaId(Guid id);

        Task<Guid> RegisterDia(DiaDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateDia(DiaDTO param);

        Task<long> DeleteDia(long id);
    }
}
