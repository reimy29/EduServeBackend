using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.EleccionIdioma
{
    public class EleccionIdiomaRepository : IEleccionIdioma
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public EleccionIdiomaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteEleccionIdioma(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<EleccionIdiomaDTO> ObtenerEleccionIdiomaId(Guid id)
        {
            var storeProcedure = "proc_obtener_eleccionidiomaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idEleccionIdioma", id);


                var connection = _factoryConnection.GetConnection();
                EleccionIdiomaDTO? eleccionidiomaId = await connection.QueryFirstAsync<EleccionIdiomaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return eleccionidiomaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a la eleccion de idioma");
            }

        }
        public async Task<IEnumerable<EleccionIdiomaDTO>> ObtenerEleccionIdioma()
        {
            IEnumerable<EleccionIdiomaDTO>? eleccionidiomaList = null;
            var storeProcedure = "proc_obtener_eleccionidioma";

            try
            {
                var connection = _factoryConnection.GetConnection();
                eleccionidiomaList = await connection.QueryAsync<EleccionIdiomaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return eleccionidiomaList;
        }
        public async Task<EleccionIdiomaDTO> RegisterEleccionIdioma(EleccionIdiomaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_eleccionidioma";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var eleccionidiomaCreado = await connection.QueryFirstOrDefaultAsync<EleccionIdiomaDTO>(new CommandDefinition(storeProcedure, new
                {
                    idInscripcion = param.IdInscripcion,
                    idIdioma = param.IdIdioma,
                    idModulo = param.IdModulo,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return eleccionidiomaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de la elccion idioma", server = e });
            }
        }
        public Task<long> UpdateEleccionIdioma(EleccionIdiomaDTO param)
        {
            throw new NotImplementedException();
        }

    }
}
