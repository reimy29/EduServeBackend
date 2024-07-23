using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Unidad
{
    public class UnidadRepository : IUnidad
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public UnidadRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteUnidad(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<UnidadDTO> ObtenerUnidadId(Guid id)
        {
            var storeProcedure = "proc_obtener_unidadId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idUnidad", id);

                var connection = _factoryConnection.GetConnection();
                UnidadDTO? unidadId = await connection.QueryFirstAsync<UnidadDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return unidadId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a la unidad");
            }
        }
        public async Task<IEnumerable<UnidadDTO>> ObtenerUnidad()
        {
            IEnumerable<UnidadDTO>? unidadList = null;
            var storeProcedure = "proc_obtener_unidad";

            try
            {
                var connection = _factoryConnection.GetConnection();
                unidadList = await connection.QueryAsync<UnidadDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return unidadList;
        }
        public async Task<UnidadDTO> RegisterUnidad(UnidadDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_unidad";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var unidadCreado = await connection.QueryFirstOrDefaultAsync<UnidadDTO>(new CommandDefinition(storeProcedure, new
                {
                    nroUnidad = param.NroUnidad,
                    nombre = param.Nombre,
                    descripcion = param.Descripcion,
                    documento = param.Documento,
                    nombreDocumento = param.NombreDocumento,
                    idModulo = param.IdModulo,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return unidadCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de la unidad", server = e });
            }
        }
        public Task<long> UpdateUnidad(UnidadDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
