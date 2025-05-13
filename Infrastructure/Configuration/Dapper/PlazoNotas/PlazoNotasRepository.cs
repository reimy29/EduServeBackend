using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.PlazoNotas
{
    public class PlazoNotasRepository : IPlazoNotas
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;
        private readonly ILogger<PlazoNotasRepository> _logger;

        public PlazoNotasRepository(IFactoryConnection factoryConnection, IUserSesion userSesion, ILogger<PlazoNotasRepository> logger)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
            _logger = logger;
        }

        public Task<long> DeletePlazoNotas(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<PlazoNotasDTO> ObtenerPlazoNotasId(Guid id)
        {
            var storeProcedure = "proc_obtener_plazonotasId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idPlazoNotas", id);


                var connection = _factoryConnection.GetConnection();
                PlazoNotasDTO? plazonotasId = await connection.QueryFirstAsync<PlazoNotasDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return plazonotasId;
            }
            catch
            {
                throw new Exception("No se logro encontrar los plazos notas");
            }
        }

        public async Task<IEnumerable<PlazoNotasDTO>> ObtenerPlazoNotas()
        {
            IEnumerable<PlazoNotasDTO>? plazonotasList = null;
            var storeProcedure = "proc_obtener_plazonotas";

            try
            {
                var connection = _factoryConnection.GetConnection();
                plazonotasList = await connection.QueryAsync<PlazoNotasDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return plazonotasList;
        }
        public async Task<PlazoNotasDTO> RegisterPlazoNotas(PlazoNotasDTO param, CancellationToken cancellationToken)
        {
            const string storeProcedure = "proc_reg_plazonotas";
            var userNameSesion = "Sistema";
            //var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            _logger.LogInformation("📌 Iniciando registro de PlazoNotas: IdGrupo={IdGrupo}, IdDocente={IdDocente}, FechaInicio={FechaInicio}, FechaFin={FechaFin}, EsExtension={EsExtension}, CreadoPor={CreadoPor}",
                param.IdGrupo, param.IdDocente, param.FechaInicio, param.FechaFin, param.EsExtension, userNameSesion);

            using var connection = _factoryConnection.GetConnection();

            try
            {
                var plazonotasCreado = await connection.QueryFirstOrDefaultAsync<PlazoNotasDTO>(
                    new CommandDefinition(
                        storeProcedure,
                        new
                        {
                            idGrupo = param.IdGrupo,
                            idDocente = param.IdDocente,
                            fechaInicio = param.FechaInicio,
                            fechaFin = param.FechaFin,
                            esExtension = param.EsExtension,
                            creadoPor = userNameSesion,
                            actualizadoPor = userNameSesion,
                        },
                        commandType: CommandType.StoredProcedure,
                        cancellationToken: cancellationToken
                    )
                );

                _logger.LogInformation("✅ PlazoNotas registrado correctamente con ID={IdPlazoNotas}", plazonotasCreado?.IdPlazoNotas);

                return plazonotasCreado;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "❌ Error al registrar PlazoNotas en la base de datos.");

                throw new HandlerException(HttpStatusCode.InternalServerError, new
                {
                    message = "Error en base de datos al crear plazo de notas",
                    error = e.Message
                });
            }
            finally
            {
                _factoryConnection.CloseConnection();
            }
        }
        public Task<long> UpdatePlazoNotas(PlazoNotasDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
