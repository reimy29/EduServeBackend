using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtra
{
    public class CursoExtraRepository : ICursoExtra
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public CursoExtraRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteCursoExtra(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<CursoExtraDTO> ObtenerCursoExtraId(Guid id)
        {
            var storeProcedure = "proc_obtener_cursoextraId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idCursoExtra", id);


                var connection = _factoryConnection.GetConnection();
                CursoExtraDTO? cursoextraId = await connection.QueryFirstAsync<CursoExtraDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return cursoextraId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a los cursos extra");
            }

        }

        public async Task<IEnumerable<CursoExtraDTO>> ObtenerCursoExtra()
        {
            IEnumerable<CursoExtraDTO>? cursoextraList = null;
            var storeProcedure = "proc_obtener_cursoextra";

            try
            {
                var connection = _factoryConnection.GetConnection();
                cursoextraList = await connection.QueryAsync<CursoExtraDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return cursoextraList;
        }

        public async Task<CursoExtraDTO> RegisterCursoExtra(CursoExtraDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_cursoextra";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var cursoextraCreado = await connection.QueryFirstOrDefaultAsync<CursoExtraDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    horaInicio = param.HoraInicio,
                    horaFin = param.HoraFin,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return cursoextraCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los curso extra", server = e });
            }
        }

        public Task<long> UpdateCursoExtra(CursoExtraDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
