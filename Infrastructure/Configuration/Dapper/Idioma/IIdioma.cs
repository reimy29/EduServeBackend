using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Idioma
{
    public interface IIdioma
    {
        Task<IEnumerable<IdiomaDTO>> ObtenerIdioma();

        Task<IdiomaDTO> ObtenerIdiomaId(Guid id);

        Task<IdiomaDTO> RegisterIdioma(IdiomaDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateIdioma(IdiomaDTO param);

        Task<long> DeleteIdioma(long id);
    }
}
