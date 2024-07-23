using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Idioma
{
    public class IdiomaRepository : IIdioma
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;
        public IdiomaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteIdioma(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<IdiomaDTO> ObtenerIdiomaId(Guid id)
        {
            var storeProcedure = "proc_obtener_idiomaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idIdioma", id);

                var connection = _factoryConnection.GetConnection();
                IdiomaDTO? idiomaId = await connection.QueryFirstAsync<IdiomaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return idiomaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el idioma");
            }

        }
        public async Task<IEnumerable<IdiomaDTO>> ObtenerIdioma()
        {
            IEnumerable<IdiomaDTO>? idiomaList = null;
            var storeProcedure = "proc_obtener_idioma";

            try
            {
                var connection = _factoryConnection.GetConnection();
                idiomaList = await connection.QueryAsync<IdiomaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return idiomaList;
        }
        public async Task<IdiomaDTO> RegisterIdioma(IdiomaDTO param, CancellationToken cancellationToken)
        {          
            var storeProcedure = "proc_reg_idioma";
            //de aqui saco al usuario en sesion;
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var idiomaCreado = await connection.QueryFirstOrDefaultAsync<IdiomaDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    sigla = param.Sigla,
                    creadoPor = userNameSesion , 
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,//estas dos lineas para abajo seran quitadas despues
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return idiomaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el idioma", error = e.Message });
            }
        }
        public Task<long> UpdateIdioma(IdiomaDTO param)
        {
            throw new NotImplementedException();
        }

    }
}
