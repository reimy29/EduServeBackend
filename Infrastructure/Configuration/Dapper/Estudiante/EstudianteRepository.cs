using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante
{
    public class EstudianteRepository : IEstudiante
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public EstudianteRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteEstudiante(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<EstudianteDTO> ObtenerEstudianteId(Guid id)
        {
            var storeProcedure = "proc_obtener_estudianteId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idEstudiante", id);


                var connection = _factoryConnection.GetConnection();
                EstudianteDTO? estudianteId = await connection.QueryFirstAsync<EstudianteDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return estudianteId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el estudiante");
            }
        }

        public async Task<IEnumerable<EstudianteDTO>> ObtenerEstudiante()
        {
            IEnumerable<EstudianteDTO>? estudianteList = null;
            var storeProcedure = "proc_obtener_estudiante";

            try
            {
                var connection = _factoryConnection.GetConnection();
                estudianteList = await connection.QueryAsync<EstudianteDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return estudianteList;
        }

        public async Task<EstudianteDTO> RegisterEstudiante(EstudianteDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_estudiante";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var estudianteCreado = await connection.QueryFirstOrDefaultAsync<EstudianteDTO>(new CommandDefinition(storeProcedure, new
                {
                    idPersona = param.IdPersona,
                    //idOrganizacionSocial = param.IdOrganizacionSocial,
                    organizacionsocial = param.OrganizacionSocial,
                    idTipoAdmision = param.IdTipoAdmision,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                },
                 commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return estudianteCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el Estudiante", error = e.Message });
            }
        }

        public Task<long> UpdateEstudiante(EstudianteDTO param)
        {
            throw new NotImplementedException();
        }


    }
}
