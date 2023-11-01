using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.EstudianteMateria
{
    public class EstudianteMateriaRepository : IEstudianteMateria
    {
        private readonly IFactoryConnection _factoryConnection;

        public EstudianteMateriaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }


        public async Task<int> RegisterEstudianteMateria(RegEstudianteMateriaDTO param)
        {
            var storeProcedure = "proc_registro_estudianteMateria";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
                    codEstudiante = param.CodEstudiante,
                    idMateria = param.IdMateria,
                    idRegDocmateria = param.IdRegDocMat
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el Estudiante", error = e });
            }
        }
    }
}
