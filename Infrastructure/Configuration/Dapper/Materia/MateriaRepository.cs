using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using System.Data;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Materia
{
    public class MateriaRepository : IMateria
    {
        private readonly IFactoryConnection _factoryConnection;
        
        
        public MateriaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }


        public async Task<long> RegisterMateria(MateriaDTO param)
        {
            var storeProcedure = "proc_registro_materia";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
                    Codigo = param.Codigo,
                    Nombre = param.Nombre
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new Exception("No se guardactualizo la materia", e);
            }
        }
    }
}
