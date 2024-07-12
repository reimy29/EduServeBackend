using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.GrupoTurno
{
    public interface IGrupoTurno
    {
        Task<IEnumerable<GrupoTurnoDTO>> ObtenerGrupoTurno();

        Task<GrupoTurnoDTO> ObtenerGrupoTurnoId(Guid id);

        Task<Guid> RegisterGrupoTurno(GrupoTurnoDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateGrupoTurno(GrupoTurnoDTO param);

        Task<long> DeleteGrupoTurno(long id);
    }
}
