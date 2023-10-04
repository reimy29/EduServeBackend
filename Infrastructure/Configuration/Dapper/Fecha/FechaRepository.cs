using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Fecha
{
    public class FechaRepository : IFecha
    {

        private readonly IFactoryConnection _factoryConnection;

        public FechaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public async Task<int> RegisterFecha(FechaDTO param)
        {
            var storeProcedure = "proc_registro_Fecha";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
                    modulo = param.Modulo,
                    semestre = param.Semestre,
                    anio = param.Anio
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo la fecha", error = e });
            }
        }

    }
}
