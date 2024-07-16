using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais
{
    public interface IPais
    {
        Task<IEnumerable<PaisDTO>> ObtenerPais();

        Task<PaisDTO> ObtenerPaisId(Guid id);

        Task<PaisDTO> RegisterPais(PaisDTO data, CancellationToken cancellationtoken);

        Task<long> UpdatePais(PaisDTO param);

        Task<long> DeletePais(long id);

    }
}
