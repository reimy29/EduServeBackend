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


        public async Task<string> RegisterEstudiante(EstudianteDTO param)
        {
            var storeProcedure = "proc_reg_estudiante";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
                    /*idPersona = param.IdPersona,
                    idPrograma = param.IdPrograma,
                    codEstudiante = param.IdEstudiante*/
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado.ToString();
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el Estudiante", error = e.Message });
            }
        }

    }
}
