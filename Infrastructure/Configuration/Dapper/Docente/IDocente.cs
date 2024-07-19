using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente
{
    public interface IDocente
    {
        Task<IEnumerable<DocenteDTO>> ObtenerDocente();
        Task<DocenteDTO> ObtenerDocenteId(Guid id);
        //Task<Guid> RegisterDocente(DocenteDTO data, CancellationToken cancellationToken);
        Task<DocenteDTO> RegisterDocente(DocenteDTO param, CancellationToken cancellationToken);
        Task<long> UpdateDocente(DocenteDTO param);
        Task<long> DeleteDocente(long id);
    }
}
