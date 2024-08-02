using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtra
{
    public interface ICursoExtra
    {
        Task<IEnumerable<CursoExtraDTO>> ObtenerCursoExtra();

        Task<CursoExtraDTO> ObtenerCursoExtraId(Guid id);

        Task<CursoExtraDTO> RegisterCursoExtra(CursoExtraDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateCursoExtra(CursoExtraDTO param);

        Task<long> DeleteCursoExtra(long id);
    }
}
