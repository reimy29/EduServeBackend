using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Turno
{
    public interface ITurno
    {
        Task<IEnumerable<TurnoDTO>> ObtenerTurno();

        Task<TurnoDTO> ObtenerTurnoId(Guid id);

        Task<TurnoDTO> RegisterTurno(TurnoDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateTurno(TurnoDTO param);

        Task<long> DeleteTurno(long id);
    }
}
