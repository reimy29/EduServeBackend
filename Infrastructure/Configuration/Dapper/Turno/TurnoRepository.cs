using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Turno
{
    public class TurnoRepository : ITurno
    {
        private readonly IFactoryConnection _factoryConnection;

        public TurnoRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteTurno(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<TurnoDTO> ObtenerTurnoId(Guid id)
        {
            var storeProcedure = "proc_obtener_turnoId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idTurno", id);


                var connection = _factoryConnection.GetConnection();
                TurnoDTO? turnoId = await connection.QueryFirstAsync<TurnoDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return turnoId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a los turnos");
            }
        }
        public async Task<IEnumerable<TurnoDTO>> ObtenerTurno()
        {
            IEnumerable<TurnoDTO>? turnoList = null;
            var storeProcedure = "proc_obtener_turno";

            try
            {
                var connection = _factoryConnection.GetConnection();
                turnoList = await connection.QueryAsync<TurnoDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return turnoList;
        }
        public async Task<TurnoDTO> RegisterTurno(TurnoDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_turno";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var turnoCreado = await connection.QueryFirstOrDefaultAsync<TurnoDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    creadoPor = (string?)null, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = (string?)null,
                    eliminadoPor = (string?)null,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return turnoCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del turno", server = e });
            }
        }
        public Task<long> UpdateTurno(TurnoDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
