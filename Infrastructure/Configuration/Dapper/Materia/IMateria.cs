using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Materia
{
    public interface IMateria
    {
        Task<long> RegisterMateria(MateriaDTO param);
    }
}
