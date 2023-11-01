using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia
{
    public class TipoRepository : ITipo
    {

        private readonly IFactoryConnection _factoryConnection;

        public TipoRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }


        public async Task<IEnumerable<TipoDTO>> ObtenerTipo()
        {
            IEnumerable<TipoDTO>? tipoList = null;
            var storeProcedure = "proc_obtener_tipoAsistencia";

            try
            {
                var connection = _factoryConnection.GetConnection();
                tipoList = await connection.QueryAsync<TipoDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

            }
            catch (Exception e)
            {
                throw new Exception("Error", e);
            }
            finally
            {
                _factoryConnection.CloseConnection();
            }

            return tipoList;
        }

        public async Task<int> RegisterTipo(TipoDTO param)
        {
            var storeProcedure = "proc_registro_tipoAsistencia";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
                    descripcion = param.Descripcion
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el tipo de asistencia", error = e });
            }
        }
    }
}
