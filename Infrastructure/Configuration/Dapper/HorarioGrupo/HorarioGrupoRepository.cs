using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
//using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.HorarioGrupo
{
    public class HorarioGrupoRepository : IHorarioGrupo
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public HorarioGrupoRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteHorarioGrupo(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<HorarioGrupoDTO> ObtenerHorarioGrupoId(Guid id)
        {
            var storeProcedure = "proc_obtener_horariogrupoId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idHorarioGrupo", id);

                var connection = _factoryConnection.GetConnection();
                HorarioGrupoDTO? horariogrupoId = await connection.QueryFirstAsync<HorarioGrupoDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return horariogrupoId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el horario grupo");
            }
        }
        public async Task<IEnumerable<HorarioGrupoDTO>> ObtenerHorarioGrupo()
        {
            IEnumerable<HorarioGrupoDTO>? horariogrupoList = null;
            var storeProcedure = "proc_obtener_horariogrupo";

            try
            {
                var connection = _factoryConnection.GetConnection();
                horariogrupoList = await connection.QueryAsync<HorarioGrupoDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);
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

            return horariogrupoList;
        }
        public async Task<HorarioGrupoDTO> RegisterHorarioGrupo(HorarioGrupoDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_horariogrupo";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var horariogrupoCreado = await connection.QueryFirstOrDefaultAsync<HorarioGrupoDTO>(new CommandDefinition(storeProcedure, new
                {
                    nroAula = param.NroAula,
                    idHorario = param.IdHorario,
                    idGrupo = param.IdGrupo,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return horariogrupoCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del horario grupo", server = e });
            }
        }

        public Task<long> UpdateHorarioGrupo(HorarioGrupoDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
