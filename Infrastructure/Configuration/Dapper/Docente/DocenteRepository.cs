using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente
{
    public class DocenteRepository : IDocente
    {
        private readonly IFactoryConnection _factoryConnection;

        public DocenteRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }
        

        public async Task<int> Register(DocenteDTO param)
        {
            var storeProcedure = "proc_crear_docente";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure,new
                {
                    codDocente = param.CodDocente,
                    cv = param.Cv,
                    idPersona = param.IdPersona
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el docente", error = e });
            } 
        }

    }
}
