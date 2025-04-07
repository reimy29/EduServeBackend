using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.PlazoNotas
{
    public interface IPlazoNotas
    {
        Task<IEnumerable<PlazoNotasDTO>> ObtenerPlazoNotas();

        Task<PlazoNotasDTO> ObtenerPlazoNotasId(Guid id);

        Task<PlazoNotasDTO> RegisterPlazoNotas(PlazoNotasDTO data, CancellationToken cancellationtoken);

        Task<long> UpdatePlazoNotas(PlazoNotasDTO param);

        Task<long> DeletePlazoNotas(long id);
    }
}
