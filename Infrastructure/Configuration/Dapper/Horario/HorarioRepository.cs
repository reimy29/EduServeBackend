using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Horario
{
    public class HorarioRepository : IHorario
    {
        private readonly IFactoryConnection _factoryConnection;

        public HorarioRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteHorario(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<HorarioDTO> ObtenerHorarioId(Guid id)
        {
            var storeProcedure = "proc_obtener_horarioId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idHorario", id);

                var connection = _factoryConnection.GetConnection();
                HorarioDTO? horarioId = await connection.QueryFirstAsync<HorarioDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return horarioId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el horario");
            }
        }
        public async Task<IEnumerable<HorarioDTO>> ObtenerHorario()
        {
            IEnumerable<HorarioDTO>? horarioList = null;
            var storeProcedure = "proc_obtener_horario";

            try
            {
                var connection = _factoryConnection.GetConnection();
                horarioList = await connection.QueryAsync<HorarioDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return horarioList;
        }
        public async Task<Guid> RegisterHorario(HorarioDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_horario";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<Guid>(new CommandDefinition(storeProcedure, new
                {
                    horaInicio = param.HoraInicio,
                    horaFin = param.HoraFin,
                    nroAula = param.NroAula,
                    idGrupo = param.IdGrupo,
                    idDia = param.IdDia
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los horarios", server = e });
            }
        }
        public Task<long> UpdateHorario(HorarioDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
