using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Grupo
{
    public class GrupoRepository : IGrupo
    {
        private readonly IFactoryConnection _factoryConnection;

        public GrupoRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteGrupo(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<GrupoDTO> ObtenerGrupoId(Guid id)
        {
            var storeProcedure = "proc_obtener_grupoId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idGrupo", id);


                var connection = _factoryConnection.GetConnection();
                GrupoDTO? grupoId = await connection.QueryFirstAsync<GrupoDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return grupoId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a los grupos");
            }
        }

        public async Task<IEnumerable<GrupoDTO>> ObtenerGrupo()
        {
            IEnumerable<GrupoDTO>? grupoList = null;
            var storeProcedure = "proc_obtener_grupo";

            try
            {
                var connection = _factoryConnection.GetConnection();
                grupoList = await connection.QueryAsync<GrupoDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return grupoList;
        }

        public async Task<GrupoDTO> RegisterGrupo(GrupoDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_grupo";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var grupoCreado = await connection.QueryFirstOrDefaultAsync<GrupoDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    nombreAntGrupo = param.NombreAntGrupo,
                    cupos = param.Cupos,
                    cuentazoom = param.CuentaZoom,
                    contrasenaZoom = param.ContrasenaZoom,
                    nombreAuxiliar = param.NombreAuxiliar,
                    celularAuxiliar = param.CelularAuxiliar,
                    fechaInicio = param.FechaInicio,
                    fechaFin = param.FechaFin,
                    idTurno = param.IdTurno,
                    idModulo = param.IdModulo,
                    idDocente = param.IdDocente,
                    idModalidad = param.IdModalidad,
                    creadoPor = (string?)null, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = (string?)null,
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return grupoCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los grupos", server = e });
            }
        }
        public Task<long> UpdateGrupo(GrupoDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
