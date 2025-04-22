using Dapper;
using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro
{
    public class RegistroRepository : IRegistro
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public RegistroRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteRegistro(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<RegistroDTO> ObtenerRegistroId(Guid id)
        {
            var storeProcedure = "proc_obtener_registroId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idRegistro", id);


                var connection = _factoryConnection.GetConnection();
                RegistroDTO? registroId = await connection.QueryFirstAsync<RegistroDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return registroId;
            }
            catch
            {
                throw new Exception("No se logro encontrar los registros");
            }
        }
        public async Task<IEnumerable<RegistroDTO>> ObtenerRegistro()
        {
            IEnumerable<RegistroDTO>? registroList = null;
            var storeProcedure = "proc_obtener_registro";

            try
            {
                var connection = _factoryConnection.GetConnection();
                registroList = await connection.QueryAsync<RegistroDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return registroList;
        }
        public async Task<IEnumerable<RegistroDTO>> ObtenerEstadosPorMes(int mes, int anio)
        {
            IEnumerable<RegistroDTO>? registroList = null;
            var storeProcedure = "proc_obtener_registro"; // Asegúrate de que el nombre coincide con tu procedimiento almacenado

            try
            {
                using var connection = _factoryConnection.GetConnection();

                // Agregar parámetros para el procedimiento almacenado
                var parameters = new DynamicParameters();
                parameters.Add("@Mes", mes, DbType.Int32);
                parameters.Add("@Anio", anio, DbType.Int32);

                registroList = await connection.QueryAsync<RegistroDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception e)
            {
                // Captura errores generales y agrega detalles
                throw new Exception("Error al obtener los registros por mes y estados", e);
            }
            finally
            {
                // Cerrar la conexión
                _factoryConnection.CloseConnection();
            }

            return registroList;
        }
        public async Task<IEnumerable<RegistroDTO>> ObtenerRegistrosPorEstado(RegistroEstado estado, int mes, int anio)
        {
            using (var connection = _factoryConnection.GetConnection())
            {
                var registros = await connection.QueryAsync<RegistroDTO>(
                    "ObtenerRegistrosPorEstado", // Nombre del procedimiento almacenado
                    new
                    {
                        Estado = estado.ToString(), // Pasa el texto del enum al procedimiento almacenado
                        Mes = mes,
                        Anio = anio
                    },
                    commandType: CommandType.StoredProcedure
                );
                return registros;
            }
        }

        /*public async Task<RegistroDTO> GetByEstudianteAndGrupo(Guid IdEstudiante, Guid IdGrupo)
        {
            var storeProcedure = "proc_obtener_registro_por_estudiante_grupo";
            using (var connection = _factoryConnection.GetConnection())
            {
                try
                {
                    var registro = await connection.QueryFirstOrDefaultAsync<RegistroDTO>(
                        storeProcedure,
                        new { IdEstudiante, IdGrupo },
                        commandType: CommandType.StoredProcedure
                    );
                    return registro;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener el registro por estudiante y grupo", ex);
                }
            }
        }*/

        public async Task<RegistroDTO> RegisterRegistro(RegistroDTO param, CancellationToken cancellationToken)
        {
            var storeProcedureCheck = "proc_obtener_registro_por_estudiante_grupo";
            var storeProcedureInsert = "proc_reg_registro";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                using (var connection = _factoryConnection.GetConnection())
                {
                    // Verificar si ya existe un registro para este estudiante en este grupo
                    var registroExistente = await connection.QueryFirstOrDefaultAsync<RegistroDTO>(
                        storeProcedureCheck,
                        new { IdEstudiante = param.IdEstudiante, IdGrupo = param.IdGrupo },
                        commandType: CommandType.StoredProcedure
                    );

                    if (registroExistente != null)
                    {
                        if (Enum.TryParse<RegistroEstado>(registroExistente.Estado, out var estadoEnum))
                        {
                            if (estadoEnum == RegistroEstado.Aprobado)
                            {
                                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Estudiante vencio este modulo." });
                            }
                            else if (estadoEnum == RegistroEstado.Progreso)
                            {
                                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Estudiante ya esta cursando este modulo." });
                            }
                            else if (estadoEnum != RegistroEstado.Reprobado)
                            {
                                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El estudiante ya está registrado en este grupo." });
                            }
                        }
                        else
                        {
                            throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "Error al procesar el estado del registro." });
                        }
                    }

                    // Si no existe o está en estado "Reprobado", proceder a insertar un nuevo registro
                    var resultado = await connection.QueryFirstOrDefaultAsync<RegistroDTO>(
                        new CommandDefinition(storeProcedureInsert, new
                        {
                            fechaRegistro = param.FechaRegistro,
                            notaFinal = param.NotaFinal,
                            //BLOQUE 1
                            participacionbloque1 = param.ParticipacionBloque1,
                            writingbloque1 = param.WritingBloque1,
                            speakingbloque1 = param.SpeakingBloque1,
                            tareasbloque1 = param.TareasBloque1,
                            examenbloque1 =param.ExamenBloque1,
                            promediobloque1 = param.PromedioBloque1,
                            //BLOQUE 2
                            participacionbloque2 = param.ParticipacionBloque2,
                            writingbloque2 = param.WritingBloque2,
                            speakingbloque2 = param.SpeakingBloque2,
                            tareasbloque2 = param.TareasBloque2,
                            examenbloque2 = param.ExamenBloque2,
                            promediobloque2 = param.PromedioBloque2,
                            //PUNTOS EXTRAS
                            puntosextras = param.PuntosExtras,
                            totalPrecio = param.TotalPrecio,
                            idGrupo = param.IdGrupo,
                            idEstudiante = param.IdEstudiante,
                            creadoPor = userNameSesion,
                            actualizadoPor = userNameSesion,
                        },
                        commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                    return resultado;
                }
            }
            catch (Exception e)
            {
                if (e is HandlerException)
                {
                    // No modificamos los mensajes de HandlerException, los lanzamos tal cual
                    throw;
                }

                // Si es cualquier otro tipo de excepción, lanzamos el error genérico
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los registros", server = e });
                //throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los registros", server = e });
            }
        }
        public async Task<bool> UpdateRegistroCongelado(Guid idRegistro, bool estaCongelado, string? tipoCongelacion, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_update_registro_congelado";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                using (var connection = _factoryConnection.GetConnection())
                {
                    // Validación: Si se quiere congelar, se debe especificar un tipo de congelación
                    if (estaCongelado && string.IsNullOrEmpty(tipoCongelacion))
                    {
                        throw new HandlerException(HttpStatusCode.BadRequest,
                            new { message = "Debe especificar un tipo de congelación válido ('Voluntario' o 'Institucional')." });
                    }

                    var parameters = new
                    {
                        idregistro = idRegistro,
                        estaCongelado = estaCongelado,
                        tipoCongelacion = tipoCongelacion,
                        ActualizadoPor = userNameSesion
                    };

                    var resultado = await connection.ExecuteAsync(
                        storeProcedure,
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return resultado > 0; // Retorna true si la actualización fue exitosa
                }
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError,
                    new { message = "Error al actualizar el estado de congelación", server = e });
            }
        }
        public async Task<RegistroDTO> UpdateRegistro(RegistroDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_update_registro";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                using (var connection = _factoryConnection.GetConnection())
                {
                    var parameters = new
                    {
                        idregistro = param.IdRegistro,
                        fechaRegistro = param.FechaRegistro,
                        notaFinal = param.NotaFinal,
                        //BLOQUE 1
                        participacionbloque1 = param.ParticipacionBloque1,
                        writingbloque1 = param.WritingBloque1,
                        speakingbloque1 = param.SpeakingBloque1,
                        tareasbloque1 = param.TareasBloque1,
                        examenbloque1 = param.ExamenBloque1,
                        promediobloque1 = param.PromedioBloque1,
                        //BLOQUE 2
                        participacionbloque2 = param.ParticipacionBloque2,
                        writingbloque2 = param.WritingBloque2,
                        speakingbloque2 = param.SpeakingBloque2,
                        tareasbloque2 = param.TareasBloque2,
                        examenbloque2 = param.ExamenBloque2,
                        promediobloque2 = param.PromedioBloque2,
                        //PUNTOS EXTRAS
                        puntosextras = param.PuntosExtras,
                        totalPrecio = param.TotalPrecio,
                        idGrupo = param.IdGrupo,
                        idEstudiante = param.IdEstudiante,
                        ActualizadoPor = userNameSesion
                    };

                    var resultado = await connection.ExecuteAsync(
                        storeProcedure,
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    if (resultado == 0) throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "No se pudo actualizar el registro principal." });

                    var registroActualizado = await connection.QueryFirstOrDefaultAsync<RegistroDTO>(
                        "SELECT * FROM Registro WHERE IdRegistro = @IdRegistro",
                        new { IdRegistro = param.IdRegistro }
                    );

                    return registroActualizado;
                }
            }
            catch (Exception e)
            {
                // Manejo de errores adicionales
                if (param.NotaFinal > 100)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = "La NotaFinal no puede exceder 100" });
                }

                throw new HandlerException(HttpStatusCode.InternalServerError,
                    new { message = "Error completo en actualización", server = e });
            }
        }

        /*public Task<long> UpdateRegistro(RegistroDTO param)
        {
            throw new NotImplementedException();
        }*/
    }
}
