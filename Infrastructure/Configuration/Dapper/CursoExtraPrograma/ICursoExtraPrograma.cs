using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtraPrograma
{
    public interface ICursoExtraPrograma
    {
        Task<IEnumerable<CursoExtraProgramaDTO>> ObtenerCursoExtraPrograma();

        Task<CursoExtraProgramaDTO> ObtenerCursoExtraProgramaId(Guid id);

        Task<CursoExtraProgramaDTO> RegisterCursoExtraPrograma(CursoExtraProgramaDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateCursoExtraPrograma(CursoExtraProgramaDTO param);

        Task<long> DeleteCursoExtraPrograma(long id);
    }
}
