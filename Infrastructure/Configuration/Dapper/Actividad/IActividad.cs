using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Actividad
{
    public interface IActividad
    {
        Task<int> Register(ActividadDTO param);
    }
}
