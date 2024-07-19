using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteIdioma
{
    public interface IDocenteIdioma
    {
        Task<IEnumerable<DocenteIdiomaDTO>> ObtenerDocenteIdioma();

        Task<DocenteIdiomaDTO> ObtenerDocenteIdiomaId(Guid id);

        Task<DocenteIdiomaDTO> RegisterDocenteIdioma(DocenteIdiomaDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateDocenteIdioma(DocenteIdiomaDTO param);

        Task<long> DeleteDocenteIdioma(long id);
    }
}
