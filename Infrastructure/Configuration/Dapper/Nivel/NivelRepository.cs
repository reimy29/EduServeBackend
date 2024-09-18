using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Nivel
{
    public class NivelRepository : INivel
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public NivelRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteNivel(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<NivelDTO> ObtenerNivelId(Guid id)
        {
            var storeProcedure = "proc_obtener_nivelId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idNivel", id);


                var connection = _factoryConnection.GetConnection();
                NivelDTO? nivelId = await connection.QueryFirstAsync<NivelDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return nivelId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el nivel");
            }
        }
        public async Task<IEnumerable<NivelDTO>> ObtenerNivel()
        {
            IEnumerable<NivelDTO>? nivelList = null;
            var storeProcedure = "proc_obtener_nivel";

            try
            {
                var connection = _factoryConnection.GetConnection();
                nivelList = await connection.QueryAsync<NivelDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return nivelList;
        }
        public async Task<NivelDTO> RegisterNivel(NivelDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_nivel";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var nivelCreado = await connection.QueryFirstOrDefaultAsync<NivelDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    sigla = param.Sigla,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return nivelCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del nivel", server = e });
            }
        }
        public Task<long> UpdateNivel(NivelDTO param)
        {
            throw new NotImplementedException();
        }

    }
}
