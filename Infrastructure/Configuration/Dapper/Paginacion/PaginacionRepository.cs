using Dapper;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Linq;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion
{
    public class PaginacionRepository : IPaginacion
    {
        private readonly IFactoryConnection _factoryConnection;
        public PaginacionRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public async Task<PaginacionModel> GetPaginacion(string procedure, int numPaginacion, int cantidadElemento, IDictionary<string, object> filtro, string ordenamiento, CancellationToken cancellationToken)
        {
            PaginacionModel paginacionModel= new();
            List<IDictionary<string, object>>? lista = null;
            int totalRecords = 0;
            int totalPaginas = 0;

            try
            {
                var connection = _factoryConnection.GetConnection();
                DynamicParameters parametros = new();

                foreach(var item in filtro)
                {
                    parametros.Add("@" + item.Key, item.Value);
                }
                parametros.Add("@NumeroPagina",numPaginacion);
                parametros.Add("@CantidadElemento",cantidadElemento);
                parametros.Add("@Ordenamiento",ordenamiento);


                //parametros de salida
                parametros.Add("@TotalRegistro", totalRecords, DbType.Int32, ParameterDirection.Output);
                parametros.Add("@TotalPaginas", totalPaginas, DbType.Int32, ParameterDirection.Output);

                //
                var result = await connection.QueryAsync(new CommandDefinition(procedure, parametros, commandType:CommandType.StoredProcedure,cancellationToken:cancellationToken));
                lista = result.Select(x => (IDictionary<string, object>)x).ToList();
                paginacionModel.Data = lista;
                paginacionModel.TotalRegistros = parametros.Get<int>("@TotalRegistro");
                paginacionModel.NumeroPaginas = parametros.Get<int>("@TotalPaginas");
            }
            catch(Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se ejecuto la paginacion", error = e });
            }
            finally
            {
                _factoryConnection.CloseConnection();
            }

            return paginacionModel;
        }
    }
}
