using EduServer_Plataform.Controllers.ModelsDTO;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Fecha
{
    public interface IFecha
    {

        Task<int> RegisterFecha(FechaDTO param);

    }
}
