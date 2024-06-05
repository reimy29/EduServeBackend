using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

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
                    param.Codigo,
                    param.Nombre,
                    param.IdModulo
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo la materia", error = e.Message });
            }
        }
    }
}
