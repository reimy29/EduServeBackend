using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteMateria
{
    public class DocenteMateriaRepository:IDocenteMateria
    {
        private readonly IFactoryConnection _factoryConnection;

        public DocenteMateriaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }



        public async Task<int> RegisterDocenteMateria(RegDocenteMateriaDTO param)
        {
            var storeProcedure = "proc_registro_DocenteMateria";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
                    CodDocente=param.CodDocente,
                    IdFecha=param.IdFecha,
                    IdMateria=param.IdMateria
                    
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se ha establecido el docente a la materia", error = e });
            }
        }
    }
}
