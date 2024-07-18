using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.EleccionIdioma
{
    public interface IEleccionIdioma
    {
        Task<IEnumerable<EleccionIdiomaDTO>> ObtenerEleccionIdioma();

        Task<EleccionIdiomaDTO> ObtenerEleccionIdiomaId(Guid id);

        Task<EleccionIdiomaDTO> RegisterEleccionIdioma(EleccionIdiomaDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateEleccionIdioma(EleccionIdiomaDTO param);

        Task<long> DeleteEleccionIdioma(long id);
    }
}
