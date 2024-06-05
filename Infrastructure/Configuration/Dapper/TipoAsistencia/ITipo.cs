using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia
{
    public interface ITipo
    {

        Task<int> RegisterTipo(TipoDTO param);
    }
}
