using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaIdioma
{
    public class ProgramaIdiomaRepository : IProgramaIdioma
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public ProgramaIdiomaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteProgramaIdioma(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<ProgramaIdiomaDTO> ObtenerProgramaIdiomaId(Guid id)
        {
            var storeProcedure = "proc_obtener_programaidiomaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idProgramaIdioma", id);


                var connection = _factoryConnection.GetConnection();
                ProgramaIdiomaDTO? programaidiomaId = await connection.QueryFirstAsync<ProgramaIdiomaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return programaidiomaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el programa idioma");
            }
        }
        public async Task<IEnumerable<ProgramaIdiomaDTO>> ObtenerProgramaIdioma()
        {
            IEnumerable<ProgramaIdiomaDTO>? programaidiomaList = null;
            var storeProcedure = "proc_obtener_programaidioma";

            try
            {
                var connection = _factoryConnection.GetConnection();
                programaidiomaList = await connection.QueryAsync<ProgramaIdiomaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return programaidiomaList;
        }
        public async Task<ProgramaIdiomaDTO> RegisterProgramaIdioma(ProgramaIdiomaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_programaidioma";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var programaidiomaCreado = await connection.QueryFirstOrDefaultAsync<ProgramaIdiomaDTO>(new CommandDefinition(storeProcedure, new
                {
                    idPrograma = param.IdPrograma,
                    idIdioma = param.IdIdioma,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return programaidiomaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del programa idioma", server = e });
            }
        }
        public Task<long> UpdateProgramaIdioma(ProgramaIdiomaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
