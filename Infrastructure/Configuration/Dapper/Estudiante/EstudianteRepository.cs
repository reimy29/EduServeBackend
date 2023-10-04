using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using System.Data;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante
{
    public class EstudianteRepository : IEstudiante
    {
        private readonly IFactoryConnection _factoryConnection;

        public EstudianteRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }


        public async Task<int> RegisterEstudiante(EstudianteDTO param)
        {
            var storeProcedure = "proc_reg_estudiante";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
                    idPersona = param.IdPersona,
                    idPrograma = param.IdPrograma,
                    codEstudiante = param.CodEstudiante
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new Exception("No se guardo el instructor", e);
            }
        }

    }
}
