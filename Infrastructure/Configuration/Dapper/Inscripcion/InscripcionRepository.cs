using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
//using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Inscripcion
{
    public class InscripcionRepository : IInscripcion
    {
        private readonly IFactoryConnection _factoryConnection;

        public InscripcionRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }


        public Task<long> DeleteInscripcion(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<InscripcionDTO> ObtenerInscripcionId(Guid id)
        {
            var storeProcedure = "proc_obtener_inscripcionId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idInscripcion", id);


                var connection = _factoryConnection.GetConnection();
                InscripcionDTO? inscripcionId = await connection.QueryFirstAsync<InscripcionDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return inscripcionId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a la persona");
            }
        }
        public async Task<IEnumerable<InscripcionDTO>> ObtenerInscripcion()
        {
            IEnumerable<InscripcionDTO>? inscripcionList = null;
            var storeProcedure = "proc_obtener_inscripcion";

            try
            {
                var connection = _factoryConnection.GetConnection();
                inscripcionList = await connection.QueryAsync<InscripcionDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return inscripcionList;
        }
        public async Task<InscripcionDTO> RegisterInscripcion(InscripcionDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_inscripcion";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<InscripcionDTO>(new CommandDefinition(storeProcedure, new
                {                                  
                    descripcion = param.Descripcion,
                    idPrograma = param.IdPrograma,
                    idEstudiante = param.IdEstudiante,
                    idCursoExtra = param.IdCursoExtra,
                    creadoPor = (string?)null, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = (string?)null,
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de la inscripcion", server = e });
            }
        }
        public Task<long> UpdateInscripcion(InscripcionDTO param)
        {
            throw new NotImplementedException();
        }

    }
}
