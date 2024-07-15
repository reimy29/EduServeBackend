using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Modulo
{
    public interface IModulo
    {
        Task<IEnumerable<ModuloDTO>> ObtenerModulo();

        Task<ModuloDTO> ObtenerModuloId(Guid id);

        Task<ModuloDTO> RegisterModulo(ModuloDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateModulo(ModuloDTO param);

        Task<long> DeleteModulo(long id);
    }
}
