using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.EstudianteMateria
{
    public interface IEstudianteMateria
    {
        Task<int> RegisterEstudianteMateria(RegEstudianteMateriaDTO param);
    }
}
