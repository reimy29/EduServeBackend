using System.Data;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper
{
    public interface IFactoryConnection
    {
        void CloseConnection();

        IDbConnection GetConnection();
    }
}
