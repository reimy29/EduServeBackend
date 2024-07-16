using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Provincia
{
    public class ProvinciaRepository : IProvincia
    {
        private readonly IFactoryConnection _factoryConnection;

        public ProvinciaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteProvincia(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<ProvinciaDTO> ObtenerProvinciaId(Guid id)
        {
            var storeProcedure = "proc_obtener_provinciaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idProvincia", id);

                var connection = _factoryConnection.GetConnection();
                ProvinciaDTO? provinciaId = await connection.QueryFirstAsync<ProvinciaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
               );

                _factoryConnection.CloseConnection();
                return provinciaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar la provincia");
            }
        }

        public async Task<IEnumerable<ProvinciaDTO>> ObtenerProvincia()
        {
            IEnumerable<ProvinciaDTO>? provinciaList = null;
            var storeProcedure = "proc_obtener_provincia";

            try
            {
                var connection = _factoryConnection.GetConnection();
                provinciaList = await connection.QueryAsync<ProvinciaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);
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

            return provinciaList;
        }

        public async Task<ProvinciaDTO> RegisterProvincia(ProvinciaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_provincia";
            try 
            {
                var connection = _factoryConnection.GetConnection();
                var provinciaCreado = await connection.QueryFirstOrDefaultAsync<ProvinciaDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    idDepartamento = param.IdDepartamento,
                    creadoPor = (string?)null, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = (string?)null,
                    eliminadoPor = (string?)null,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return provinciaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los dato de la provincia", server = e});
            }
        }

        public Task<long> UpdateProvincia(ProvinciaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
