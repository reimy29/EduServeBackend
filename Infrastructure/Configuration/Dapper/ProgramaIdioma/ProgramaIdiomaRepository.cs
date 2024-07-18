using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaIdioma
{
    public class ProgramaIdiomaRepository : IProgramaIdioma
    {
        private readonly IFactoryConnection _factoryConnection;

        public ProgramaIdiomaRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteProgramaIdioma(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<ProgramaIdiomaDTO> ObtenerProgramaIdiomaId(Guid id)
        {
            var storeProcedure = "proc_obtener_programaidiomaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idProgramaIdioma", id);


                var connection = _factoryConnection.GetConnection();
                ProgramaIdiomaDTO? programaidiomaId = await connection.QueryFirstAsync<ProgramaIdiomaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return programaidiomaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar el programa idioma");
            }
        }
        public async Task<IEnumerable<ProgramaIdiomaDTO>> ObtenerProgramaIdioma()
        {
            IEnumerable<ProgramaIdiomaDTO>? programaidiomaList = null;
            var storeProcedure = "proc_obtener_programaidioma";

            try
            {
                var connection = _factoryConnection.GetConnection();
                programaidiomaList = await connection.QueryAsync<ProgramaIdiomaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return programaidiomaList;
        }
        public async Task<ProgramaIdiomaDTO> RegisterProgramaIdioma(ProgramaIdiomaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_programaidioma";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var programaidiomaCreado = await connection.QueryFirstOrDefaultAsync<ProgramaIdiomaDTO>(new CommandDefinition(storeProcedure, new
                {
                    idPrograma = param.IdPrograma,
                    idIdioma = param.IdIdioma,
                    creadoPor = (string?)null, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = (string?)null,
                    eliminadoPor = (string?)null,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return programaidiomaCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos del programa idioma", server = e });
            }
        }
        public Task<long> UpdateProgramaIdioma(ProgramaIdiomaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
