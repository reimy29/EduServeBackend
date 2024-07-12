using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
//using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Departamento
{
    public class DepartamentoRepository : IDepartamento
    {
        private readonly IFactoryConnection _factoryConnection;

        public DepartamentoRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteDepartamento(long id) 
        {
            throw new NotImplementedException();
        }

        public async Task<DepartamentoDTO> ObtenerDepartamentoId(Guid id)
        {
            var storeProcedure = "proc_obtener_departamento";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idDepartamento", id);

                var connection = _factoryConnection.GetConnection();
                DepartamentoDTO? departamentoId = await connection.QueryFirstAsync<DepartamentoDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return departamentoId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el departamento");
            }
        }

        public async Task<IEnumerable<DepartamentoDTO>> ObtenerDepartamento()
        {
            IEnumerable<DepartamentoDTO>? departamentoList = null;
            var storeProcedure = "proc_obtener_departamento";

            try
            {
                var connection = _factoryConnection.GetConnection();
                departamentoList = await connection.QueryAsync<DepartamentoDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);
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

            return departamentoList;
        }

        public async Task<Guid> RegisterDepartamento(DepartamentoDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_departamento";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<Guid>(new CommandDefinition(storeProcedure, new
                {
                    nombreDepartamento = param.NombreDepartamento,
                    idPais = param.IdPais
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del departamento", server = e });
            }
        }

        public Task<long> UpdateDepartamento(DepartamentoDTO param) 
        {
            throw new NotImplementedException();
        }
    }
}
