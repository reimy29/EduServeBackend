using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais
{
    public interface IPais
    {

        Task<IEnumerable<PaisDTO>> ObtenerAllPais();

        Task<PaisDTO> ObtenerPaisId(Guid id);

        //Task<List<PaisDTO>> ObtenerAllPais();

        Task<Guid> RegisterPais(PaisDTO data, CancellationToken cancellationtoken);

        Task<int> UpdatePais(PaisDTO param);

        Task<long> DeletePais(long id);

    }
}
