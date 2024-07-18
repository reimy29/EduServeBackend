using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Horario
{
    public interface IHorario
    {
        Task<IEnumerable<HorarioDTO>> ObtenerHorario();

        Task<HorarioDTO> ObtenerHorarioId(Guid id);

        Task<HorarioDTO> RegisterHorario(HorarioDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateHorario(HorarioDTO param);

        Task<long> DeleteHorario(long id);
    }
}
