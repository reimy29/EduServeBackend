using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAdmision
{
    public class TipoAdmisionRepository : ITipoAdmision
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public TipoAdmisionRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteTipoAdmision(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<TipoAdmisionDTO> ObtenerTipoAdmisionId(Guid id)
        {
            var storeProcedure = "proc_obtener_tipoadmisionId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idTipoAdmision", id);

                var connection = _factoryConnection.GetConnection();
                TipoAdmisionDTO? tipoadmisionId = await connection.QueryFirstAsync<TipoAdmisionDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return tipoadmisionId;


            }
            catch
            {

                throw new Exception("No se logro encontrar el tipo de admision");
            }
        }

        public async Task<IEnumerable<TipoAdmisionDTO>> ObtenerTipoAdmision()
        {
            IEnumerable<TipoAdmisionDTO>? tipoadmisionList = null;
            var storeProcedure = "proc_obtener_tipoadmision";

            try
            {
                var connection = _factoryConnection.GetConnection();
                tipoadmisionList = await connection.QueryAsync<TipoAdmisionDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return tipoadmisionList;

        }

        public async Task<TipoAdmisionDTO> RegisterTipoAdmision(TipoAdmisionDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_tipoadmision";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var tipoadmisionCreado = await connection.QueryFirstOrDefaultAsync<TipoAdmisionDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return tipoadmisionCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de tipo de admision", server = e });
            }
        }

        public Task<long> UpdateTipoAdmision(TipoAdmisionDTO param)
        {
            throw new NotImplementedException();
        }




    }
}
