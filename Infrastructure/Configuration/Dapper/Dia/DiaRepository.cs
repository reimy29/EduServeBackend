using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Dia
{
    public class DiaRepository : IDia
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public DiaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteDia(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<DiaDTO> ObtenerDiaId(Guid id)
        {
            var storeProcedure = "proc_obtener_diaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idDia", id);


                var connection = _factoryConnection.GetConnection();
                DiaDTO? diaId = await connection.QueryFirstAsync<DiaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return diaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a los Dias");
            }
        }
        public async Task<IEnumerable<DiaDTO>> ObtenerDia()
        {
            IEnumerable<DiaDTO>? diaList = null;
            var storeProcedure = "proc_obtener_dia";

            try
            {
                var connection = _factoryConnection.GetConnection();
                diaList = await connection.QueryAsync<DiaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return diaList;
        }
        public async Task<DiaDTO> RegisterDia(DiaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_dia";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var diaCreado = await connection.QueryFirstOrDefaultAsync<DiaDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return diaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los dias", server = e });
            }
        }
        public Task<long> UpdateDia(DiaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
