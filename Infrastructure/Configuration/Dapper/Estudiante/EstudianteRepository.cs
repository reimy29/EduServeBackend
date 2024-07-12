using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante
{
    public class EstudianteRepository : IEstudiante
    {
        private readonly IFactoryConnection _factoryConnection;

        public EstudianteRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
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

        public async Task<Guid> RegisterEstudiante(EstudianteDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_estudiante";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<Guid>(new CommandDefinition(storeProcedure, new
                {
<<<<<<< HEAD
                    /*idPersona = param.IdPersona,
                    idPrograma = param.IdPrograma,
                    codEstudiante = param.IdEstudiante*/
=======
                    idPersona = param.IdPersona,
                    org_Social = param.Org_Social,
                    idTipoAdmision = param.IdTipoAdmision
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
                },
                 commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));


                _factoryConnection.CloseConnection();
                return resultado;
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
