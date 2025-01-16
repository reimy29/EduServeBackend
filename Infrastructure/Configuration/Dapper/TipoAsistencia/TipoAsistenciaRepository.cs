using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia
{
    public class TipoAsistenciaRepository : ITipoAsistencia
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;
        public TipoAsistenciaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }
        public Task<long> DeleteTipoAsistencia(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<TipoAsistenciaDTO> ObtenerTipoAsistenciaId(Guid id)
        {
            var storeProcedure = "proc_obtener_tipoasistenciaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idTipoAsistencia", id);

                var connection = _factoryConnection.GetConnection();
                TipoAsistenciaDTO? tipoasistenciaId = await connection.QueryFirstAsync<TipoAsistenciaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return tipoasistenciaId;


            }
            catch
            {

                throw new Exception("No se logro encontrar el tipo de asistencia");
            }
        }
        public async Task<IEnumerable<TipoAsistenciaDTO>> ObtenerTipoAsistencia()
        {
            IEnumerable<TipoAsistenciaDTO>? tipoasistenciaList = null;
            var storeProcedure = "proc_obtener_tipoasistencia";

            try
            {
                var connection = _factoryConnection.GetConnection();
                tipoasistenciaList = await connection.QueryAsync<TipoAsistenciaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return tipoasistenciaList;
        }
        public async Task<TipoAsistenciaDTO> RegisterTipoAsistencia(TipoAsistenciaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_tipoasistencia";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var tipoasistenciaCreado = await connection.QueryFirstOrDefaultAsync<TipoAsistenciaDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    sigla = param.Sigla,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion

                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return tipoasistenciaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de tipo de asistencia", server = e });
            }
        }
        public Task<long> UpdateTipoAsistencia(TipoAsistenciaDTO param)
        {
            throw new NotImplementedException();
        }
    }
 }
