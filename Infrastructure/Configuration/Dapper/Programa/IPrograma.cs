using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa
{
    public interface IPrograma
    {
        Task<IEnumerable<ProgramaDTO>> ObtenerPrograma();

        Task<ProgramaDTO> ObtenerProgramaId(Guid id);

        Task<ProgramaDTO> RegisterPrograma(ProgramaDTO data, CancellationToken cancellationtoken);

        Task<long> UpdatePrograma(ProgramaDTO param);

        Task<long> DeletePrograma(long id);

    }
}
