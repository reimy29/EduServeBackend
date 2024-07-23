using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
//using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa
{
    public class ProgramaRepository : IPrograma
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public ProgramaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeletePrograma(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<ProgramaDTO> ObtenerProgramaId(Guid id)
        {
            var storeProcedure = "proc_obtener_programaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idPrograma", id);


                var connection = _factoryConnection.GetConnection();
                ProgramaDTO? programaId = await connection.QueryFirstAsync<ProgramaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return programaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el programa");
            }

        }

        public async Task<IEnumerable<ProgramaDTO>> ObtenerPrograma()
        {
            IEnumerable<ProgramaDTO>? programaList = null;
            var storeProcedure = "proc_obtener_programa";

            try
            {
                var connection = _factoryConnection.GetConnection();
                programaList = await connection.QueryAsync<ProgramaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return programaList;
        }

        public async Task<ProgramaDTO> RegisterPrograma(ProgramaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_programa";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<ProgramaDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    duracion = param.Duracion,
                    totalPrecio = param.TotalPrecio,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del programa", server = e });
            }
        }

        public Task<long> UpdatePrograma(ProgramaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
