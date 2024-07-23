using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
//using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Data.Common;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais
{
    public class PaisRepository : IPais
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public PaisRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeletePais(long id) 
        {
            throw new NotImplementedException();
        }

        public async Task<PaisDTO> ObtenerPaisId(Guid id)
        {
            var storeProcedure = "proc_obtener_paisId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idPais", id);

                var connection = _factoryConnection.GetConnection();
                PaisDTO? paisId = await connection.QueryFirstAsync<PaisDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return paisId;


            }
            catch
            {

                throw new Exception("No se logro encontrar el pais");
            }
        }

        public async Task<IEnumerable<PaisDTO>> ObtenerPais()
        {
            IEnumerable<PaisDTO>? paisList = null;
            var storeProcedure = "proc_obtener_pais";

            try
            {
                var connection = _factoryConnection.GetConnection();
                paisList = await connection.QueryAsync<PaisDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return paisList;

        }

        public async Task<PaisDTO> RegisterPais(PaisDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_pais";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var paisCreado = await connection.QueryFirstOrDefaultAsync<PaisDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return paisCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del pais", server = e });
            }
        }
        public Task<long> UpdatePais(PaisDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
