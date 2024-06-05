using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante
{
    public interface IEstudiante
    {

        Task<string> RegisterEstudiante(EstudianteDTO param);

    }
}
