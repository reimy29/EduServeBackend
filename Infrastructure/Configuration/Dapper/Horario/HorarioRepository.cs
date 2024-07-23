using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Horario
{
    public class HorarioRepository : IHorario
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public HorarioRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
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
        public async Task<HorarioDTO> RegisterHorario(HorarioDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_horario";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var horarioCreado = await connection.QueryFirstOrDefaultAsync<HorarioDTO>(new CommandDefinition(storeProcedure, new
                {
                    horaInicio = param.HoraInicio,
                    horaFin = param.HoraFin,                 
                    idDia = param.IdDia,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return horarioCreado;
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
