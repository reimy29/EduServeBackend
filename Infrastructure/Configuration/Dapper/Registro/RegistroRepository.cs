using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro
{
    public class RegistroRepository : IRegistro
    {
        private readonly IFactoryConnection _factoryConnection;

        public RegistroRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteRegistro(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<RegistroDTO> ObtenerRegistroId(Guid id)
        {
            var storeProcedure = "proc_obtener_registroId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idRegistro", id);


                var connection = _factoryConnection.GetConnection();
                RegistroDTO? registroId = await connection.QueryFirstAsync<RegistroDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return registroId;
            }
            catch
            {
                throw new Exception("No se logro encontrar los registros");
            }
        }
        public async Task<IEnumerable<RegistroDTO>> ObtenerRegistro()
        {
            IEnumerable<RegistroDTO>? registroList = null;
            var storeProcedure = "proc_obtener_registro";

            try
            {
                var connection = _factoryConnection.GetConnection();
                registroList = await connection.QueryAsync<RegistroDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return registroList;
        }
        public async Task<RegistroDTO> RegisterRegistro(RegistroDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_registro";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<RegistroDTO>(new CommandDefinition(storeProcedure, new
                {
                    fechaRegistro = param.FechaRegistro,
                    estado = param.Estado,
                    notaFinal = param.NotaFinal,
                    totalPrecio = param.TotalPrecio,
                    idGrupo = param.IdGrupo,
                    idEstudiante = param.IdEstudiante,
                    creadoPor = (string?)null, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = (string?)null,
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los registros", server = e });
            }
        }

        public Task<long> UpdateRegistro(RegistroDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
