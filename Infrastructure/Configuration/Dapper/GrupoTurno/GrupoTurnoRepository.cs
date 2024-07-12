using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.GrupoTurno
{
    public class GrupoTurnoRepository : IGrupoTurno
    {
        private readonly IFactoryConnection _factoryConnection;

        public GrupoTurnoRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteGrupoTurno(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<GrupoTurnoDTO> ObtenerGrupoTurnoId(Guid id)
        {
            var storeProcedure = "proc_obtener_grupoturnoId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idGrupoTurno", id);


                var connection = _factoryConnection.GetConnection();
                GrupoTurnoDTO? grupoturnoId = await connection.QueryFirstAsync<GrupoTurnoDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return grupoturnoId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a los grupos turnos");
            }
        }
        public async Task<IEnumerable<GrupoTurnoDTO>> ObtenerGrupoTurno()
        {
            IEnumerable<GrupoTurnoDTO>? grupoturnoList = null;
            var storeProcedure = "proc_obtener_grupoturno";

            try
            {
                var connection = _factoryConnection.GetConnection();
                grupoturnoList = await connection.QueryAsync<GrupoTurnoDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return grupoturnoList;
        }
        public async Task<Guid> RegisterGrupoTurno(GrupoTurnoDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_grupoturno";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<Guid>(new CommandDefinition(storeProcedure, new
                {
                    idGrupo = param.IdGrupo,
                    idTurno = param.IdTurno
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los grupos de turnos", server = e });
            }
        }
        public Task<long> UpdateGrupoTurno(GrupoTurnoDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
