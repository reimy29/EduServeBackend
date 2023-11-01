using Dapper;
using Dapper.Contrib;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa
{
    public class ProgramaRepository : IPrograma
    {
        private readonly IFactoryConnection _factoryConnection;


        public ProgramaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }


        public async Task<int> RegisterPrograma(DataTable data)
        {
            var storeProcedure = "proc_registro_programa";
            try
            {
                var connection = _factoryConnection.GetConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@Data", data.AsTableValuedParameter("ListProgram"));

                
                var resultado = await connection.ExecuteAsync(storeProcedure,parameters,
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el programa", server = e });
            }
        }
    }
}
