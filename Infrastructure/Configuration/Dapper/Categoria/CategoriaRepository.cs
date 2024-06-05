using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Categoria
{
    public class CategoriaRepository : ICategoria
    {
        private readonly IFactoryConnection _factoryConnection;

        public CategoriaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }


        public async Task<int> Register(CategoriaDTO param)
        {
            var storeProcedure = "proc_registro_categoria";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
                    descripcion = param.Descripcion,
                    nombre = param.Nombre,
                    precioMensualidad = param.PrecioMensualidad
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo la categoria", error = e.Message });
            }
        }
    }
}
