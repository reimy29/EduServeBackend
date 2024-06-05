using System.Data;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa
{
    public interface IPrograma
    {
        Task<Guid> RegisterPrograma(DataTable data);
    }
}
