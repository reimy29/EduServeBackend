using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante
{
    public interface IEstudiante
    {

        Task<int> RegisterEstudiante(EstudianteDTO param);

    }
}
