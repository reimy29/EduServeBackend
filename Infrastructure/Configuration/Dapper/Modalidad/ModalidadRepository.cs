using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Modalidad
{
    public class ModalidadRepository : IModalidad
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public ModalidadRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteModalidad(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<ModalidadDTO> ObtenerModalidadId(Guid id)
        {
            var storeProcedure = "proc_obtener_modalidadId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idModalidad", id);


                var connection = _factoryConnection.GetConnection();
                ModalidadDTO? modalidadId = await connection.QueryFirstAsync<ModalidadDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return modalidadId;
            }
            catch
            {
                throw new Exception("No se logro encontrar la modalidad");
            }
        }
        public async Task<IEnumerable<ModalidadDTO>> ObtenerModalidad()
        {
            IEnumerable<ModalidadDTO>? modalidadList = null;
            var storeProcedure = "proc_obtener_modalidad";

            try
            {
                var connection = _factoryConnection.GetConnection();
                modalidadList = await connection.QueryAsync<ModalidadDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return modalidadList;
        }
        public async Task<ModalidadDTO> RegisterModalidad(ModalidadDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_modalidad";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var modalidadCreado = await connection.QueryFirstOrDefaultAsync<ModalidadDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return modalidadCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de la modalidad", server = e });
            }
        }
        public Task<long> UpdateModalidad(ModalidadDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
