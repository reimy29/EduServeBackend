using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Nivel
{
    public interface INivel
    {
        Task<IEnumerable<NivelDTO>> ObtenerNivel();

        Task<NivelDTO> ObtenerNivelId(Guid id);

        Task<NivelDTO> RegisterNivel(NivelDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateNivel(NivelDTO param);

        Task<long> DeleteNivel(long id);
    }
}
