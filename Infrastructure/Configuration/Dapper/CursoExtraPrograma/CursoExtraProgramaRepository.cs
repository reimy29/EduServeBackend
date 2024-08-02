using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtraPrograma
{
    public class CursoExtraProgramaRepository : ICursoExtraPrograma
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public CursoExtraProgramaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteCursoExtraPrograma(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<CursoExtraProgramaDTO> ObtenerCursoExtraProgramaId(Guid id)
        {
            var storeProcedure = "proc_obtener_cursoextraprogramaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idCursoExtraPrograma", id);


                var connection = _factoryConnection.GetConnection();
                CursoExtraProgramaDTO? cursoextraprogramaId = await connection.QueryFirstAsync<CursoExtraProgramaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return cursoextraprogramaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a los cursos extra programa");
            }
        }
        public async Task<IEnumerable<CursoExtraProgramaDTO>> ObtenerCursoExtraPrograma()
        {
            IEnumerable<CursoExtraProgramaDTO>? cursoextraprogramaList = null;
            var storeProcedure = "proc_obtener_cursoextraprograma";

            try
            {
                var connection = _factoryConnection.GetConnection();
                cursoextraprogramaList = await connection.QueryAsync<CursoExtraProgramaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return cursoextraprogramaList;
        }
        public async Task<CursoExtraProgramaDTO> RegisterCursoExtraPrograma(CursoExtraProgramaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_cursoextraprograma";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var cursoextraprogramaCreado = await connection.QueryFirstOrDefaultAsync<CursoExtraProgramaDTO>(new CommandDefinition(storeProcedure, new
                {
                    idCursoExtra = param.IdCursoExtra,
                    idPrograma = param.IdPrograma,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return cursoextraprogramaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los curso extra programa", server = e });
            }
        }

        public Task<long> UpdateCursoExtraPrograma(CursoExtraProgramaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
