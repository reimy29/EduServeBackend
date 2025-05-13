using Microsoft.Extensions.Options;
using System.Data;
using System.Data.SqlClient;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper
{
    public class FactoryConnection : IFactoryConnection
    {
        /*private IDbConnection _connection;
        private readonly ILogger<FactoryConnection> _logger; //← Agrega esta línea
        private readonly IOptions<ConnectionConfiguration> _configs;*/

        private readonly ILogger<FactoryConnection> _logger;
        private readonly string _connectionString; // ← Almacena directamente el string

        public FactoryConnection(IOptions<ConnectionConfiguration> config, ILogger<FactoryConnection> logger)
        {
            _connectionString = config.Value.Default; // ← Captura el string en el constructor
            _logger = logger;

            if (string.IsNullOrEmpty(_connectionString))
            {
                _logger.LogError("❌ La cadena de conexión está vacía.");
                throw new ArgumentException("Cadena de conexión inválida");
            }

            _logger.LogInformation("🔌 Cadena de conexión: {Default}", _connectionString);
        }

        public IDbConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString); // ← Nueva conexión cada vez
            connection.Open();
            return connection;
        }

        public void CloseConnection()
        {
            //if (_connection != null && _connection.State == ConnectionState.Open)
            //{
              //  _connection.Close();
            //}
        }

        /*public IDbConnection GetConnection()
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
        }*/
    }
}
