using Dapper;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaMateria
{
    public class ProgramaMateriaRepository : IProgramaMateria
    {
        private readonly IFactoryConnection _factoryConnection;


        public ProgramaMateriaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public async Task<int> RegisterProgramaMateria(DataTable data)
        {
            var storeProcedure = "proc_registro_programa_materia";
            try
            {
                var connection = _factoryConnection.GetConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@Data", data.AsTableValuedParameter("ListProgramMatter"));


                var resultado = await connection.ExecuteAsync(storeProcedure, parameters,
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el programa", server = e.Message });
            }
        }
    }
}
