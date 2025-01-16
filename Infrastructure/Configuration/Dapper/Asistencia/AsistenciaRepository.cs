using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Asistencia
{
    public class AsistenciaRepository : IAsistencia
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public AsistenciaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteAsistencia(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<AsistenciaDTO> ObtenerAsistenciaId(Guid id)
        {
            var storeProcedure = "proc_obtener_asistenciaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idAsistencia", id);

                var connection = _factoryConnection.GetConnection();
                AsistenciaDTO? asistenciaId = await connection.QueryFirstAsync<AsistenciaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return asistenciaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar la asistencia");
            }
        }
        public async Task<IEnumerable<AsistenciaDTO>> ObtenerAsistencia()
        {
            IEnumerable<AsistenciaDTO>? asistenciaList = null;
            var storeProcedure = "proc_obtener_asistencia";

            try
            {
                var connection = _factoryConnection.GetConnection();
                asistenciaList = await connection.QueryAsync<AsistenciaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);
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

            return asistenciaList;
        }
        public async Task<AsistenciaDTO> RegisterAsistencia(AsistenciaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_asistencia";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var asistenciaCreado = await connection.QueryFirstOrDefaultAsync<AsistenciaDTO>(new CommandDefinition(storeProcedure, new
                {
                    fechaAsistencia = param.FechaAsistencia,
                    idTipoAsistencia = param.IdTipoAsistencia,
                    idRegistro = param.IdRegistro,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return asistenciaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del la asistencia", server = e });
            }
        }
        public Task<long> UpdateAsistencia(AsistenciaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
