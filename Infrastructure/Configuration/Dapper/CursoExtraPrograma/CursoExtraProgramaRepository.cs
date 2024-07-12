using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtraPrograma
{
    public class CursoExtraProgramaRepository : ICursoExtraPrograma
    {
        private readonly IFactoryConnection _factoryConnection;

        public CursoExtraProgramaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteCursoExtraPrograma(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<CursoExtraProgramaDTO> ObtenerCursoExtraProgramaId(Guid id)
        {
            var storeProcedure = "proc_obtener_cursoextraprogramaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idCursoExtraPrograma", id);


                var connection = _factoryConnection.GetConnection();
                CursoExtraProgramaDTO? cursoextraprogramaId = await connection.QueryFirstAsync<CursoExtraProgramaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return cursoextraprogramaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a los cursos extra programa");
            }
        }
        public async Task<IEnumerable<CursoExtraProgramaDTO>> ObtenerCursoExtraPrograma()
        {
            IEnumerable<CursoExtraProgramaDTO>? cursoextraprogramaList = null;
            var storeProcedure = "proc_obtener_cursoextraprograma";

            try
            {
                var connection = _factoryConnection.GetConnection();
                cursoextraprogramaList = await connection.QueryAsync<CursoExtraProgramaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return cursoextraprogramaList;
        }
        public async Task<Guid> RegisterCursoExtraPrograma(CursoExtraProgramaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_cursoextraprograma";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<Guid>(new CommandDefinition(storeProcedure, new
                {
                    idCursoExtra = param.IdCursoExtra,
                    idPrograma = param.IdPrograma
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los curso extra programa", server = e });
            }
        }

        public Task<long> UpdateCursoExtraPrograma(CursoExtraProgramaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
