using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Docente
{
    public class DocenteRepository : IDocente
    {
        private readonly IFactoryConnection _factoryConnection;

        public DocenteRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteDocente(long id) 
        {
            throw new NotImplementedException();
        }

        public async Task<DocenteDTO> ObtenerDocenteId(Guid id)
        {
            var storeProcedure = "proc_obtener_docenteId";
            try 
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idDocente", id);

                var connection = _factoryConnection.GetConnection();
                DocenteDTO? docenteId = await connection.QueryFirstAsync<DocenteDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return docenteId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el docente");
            }
        }

        public async Task<IEnumerable<DocenteDTO>> ObtenerDocente()
        {
            IEnumerable<DocenteDTO>? docenteList = null;
            var storeProcedure = "proc_obtener_docente";

            try
            {
                var connection = _factoryConnection.GetConnection();
                docenteList = await connection.QueryAsync<DocenteDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return docenteList;

        }
        public async Task<int> RegisterDocente(DocenteDTO param)
        {
            var storeProcedure = "proc_crear_docente";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.ExecuteAsync(storeProcedure, new
                {
<<<<<<< HEAD
                    codDocente = param.IdDocente,
                    cv = param.Cv,
                    idPersona = param.IdPersona
=======
                    idPersona = param.IdPersona,
                    cv = param.Cv
                    
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
                },
                commandType: CommandType.StoredProcedure);


                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardo el docente", error = e.Message });
            }
        }

        public Task<long> UpdateDocente(DocenteDTO param) 
        {
            throw new NotImplementedException();
        }

    }
}
