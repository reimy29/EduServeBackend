using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaIdioma
{
    public interface IProgramaIdioma
    {
        Task<IEnumerable<ProgramaIdiomaDTO>> ObtenerProgramaIdioma();

        Task<ProgramaIdiomaDTO> ObtenerProgramaIdiomaId(Guid id);

        Task<ProgramaIdiomaDTO> RegisterProgramaIdioma(ProgramaIdiomaDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateProgramaIdioma(ProgramaIdiomaDTO param);

        Task<long> DeleteProgramaIdioma(long id);
    }
}
