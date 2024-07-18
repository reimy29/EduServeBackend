using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante
{
    public interface IEstudiante
    {

        Task<IEnumerable<EstudianteDTO>> ObtenerEstudiante();

        Task<EstudianteDTO> ObtenerEstudianteId(Guid id);

        Task<EstudianteDTO> RegisterEstudiante(EstudianteDTO data, CancellationToken cancellationtoken);

        Task<long> UpdateEstudiante(EstudianteDTO param);

        Task<long> DeleteEstudiante(long id);


    }
}
