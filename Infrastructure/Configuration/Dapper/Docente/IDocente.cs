using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente
{
    public interface IDocente
    {
        Task<int> Register(DocenteDTO param);
    }
}
