using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteIdioma
{
    public class DocenteIdiomaRepository : IDocenteIdioma
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public DocenteIdiomaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteDocenteIdioma(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<DocenteIdiomaDTO> ObtenerDocenteIdiomaId(Guid id)
        {
            var storeProcedure = "proc_obtener_docenteidiomaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idDocenteIdioma", id);


                var connection = _factoryConnection.GetConnection();
                DocenteIdiomaDTO? docenteidiomaId = await connection.QueryFirstAsync<DocenteIdiomaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return docenteidiomaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar al docente idioma");
            }
        }
        public async Task<IEnumerable<DocenteIdiomaDTO>> ObtenerDocenteIdioma()
        {
            IEnumerable<DocenteIdiomaDTO>? docenteidiomaList = null;
            var storeProcedure = "proc_obtener_docenteidioma";

            try
            {
                var connection = _factoryConnection.GetConnection();
                docenteidiomaList = await connection.QueryAsync<DocenteIdiomaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return docenteidiomaList;
        }
        public async Task<DocenteIdiomaDTO> RegisterDocenteIdioma(DocenteIdiomaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_docenteidioma";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var docenteidiomaCreado = await connection.QueryFirstOrDefaultAsync<DocenteIdiomaDTO>(new CommandDefinition(storeProcedure, new
                {
                    idDocente = param.IdDocente,
                    idIdioma = param.IdIdioma,
                    creadoPor = userNameSesion,
                    actualizadoPor = userNameSesion
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return docenteidiomaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de docente idioma", server = e });
            }
        }

        public Task<long> UpdateDocenteIdioma(DocenteIdiomaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
