using Microsoft.Extensions.Options;
using System.Data;
using System.Data.SqlClient;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper
{
    public class FactoryConnection : IFactoryConnection
    {
        private IDbConnection _connection;
        private readonly IOptions<ConectionConfiguration> _configs;

        public FactoryConnection(IOptions<ConectionConfiguration> config)
        {
            _configs = config;
        }



        public void CloseConnection()
        {
            if (_connection != null && _connection.State == ConnectionState.Open)
            {
                _connection.Close();
            }
        }



        public IDbConnection GetConnection()
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(_configs.Value.Default);
            }


            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }
            
            return _connection;
        }
    }
}












