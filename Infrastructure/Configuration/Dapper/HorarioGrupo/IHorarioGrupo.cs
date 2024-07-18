using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.HorarioGrupo
{
    public interface IHorarioGrupo
    {
        Task<IEnumerable<HorarioGrupoDTO>> ObtenerHorarioGrupo();

        Task<HorarioGrupoDTO> ObtenerHorarioGrupoId(Guid id);

        Task<HorarioGrupoDTO> RegisterHorarioGrupo(HorarioGrupoDTO data, CancellationToken cancellationToken);

        Task<long> UpdateHorarioGrupo(HorarioGrupoDTO param);

        Task<long> DeleteHorarioGrupo(long id);
    }
}
