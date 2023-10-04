using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteMateria
{
    public interface IDocenteMateria
    {

        Task<int> RegisterDocenteMateria(RegDocenteMateriaDTO param);
    }
}
