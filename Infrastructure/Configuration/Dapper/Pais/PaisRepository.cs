using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
//using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Data.Common;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais
{
    public class PaisRepository : IPais
    {
        private readonly IFactoryConnection _factoryConnection;

        public PaisRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeletePais(long id) 
        {
            throw new NotImplementedException();
        }

        public async Task<PaisDTO> ObtenerPaisId(Guid id)
        {
            var storeProcedure = "proc_obtener_pais";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idPais", id);

                var connection = _factoryConnection.GetConnection();
                PaisDTO? paisId = await connection.QueryFirstAsync<PaisDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return paisId;


            }
            catch
            {

                throw new Exception("No se logro encontrar el pais");
            }
        }

        /*public async Task<List<PaisDTO>> ObtenerAllPais()
        {
            var storeProcedure = "proc_obtener_all_pais";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var paises = await connection.QueryAsync<PaisDTO>(
                    storeProcedure,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return paises.AsList();
            }
            catch
            {
                throw new Exception("No se logró obtener los países");
            }
        }*/

        public async Task<IEnumerable<PaisDTO>> ObtenerAllPais()
        {
            IEnumerable<PaisDTO>? paisList = null;
            var storeProcedure = "proc_obtener_all_pais";

            try
            {
                var connection = _factoryConnection.GetConnection();
                paisList = await connection.QueryAsync<PaisDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

            }
            catch (Exception e)
            {
                throw new Exception("Error", e);
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardo el programa", server = e });
            }
            finally
            {
                _factoryConnection.CloseConnection();
            }

            return paisList;

        }

        public async Task<Guid> RegisterPais(PaisDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_pais";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<Guid>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del pais", server = e });
            }
        }
        public async Task<int> UpdatePais(PaisDTO param)
        {
            string sql = "UPDATE Pais SET Nombre = @Nombre WHERE IdPais = @IdPais";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var affectedRows = await connection.ExecuteAsync(sql, new { IdPais = param.IdPais, Nombre = param.Nombre });

                _factoryConnection.CloseConnection();
                return affectedRows;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "Error al actualizar el país", server = e });
            }
        }
        /*public Task<long> UpdatePais(PaisDTO param)
        {
            throw new NotImplementedException();
        }*/
    }
}
