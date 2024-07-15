using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using System;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Modulo
{
    public class ModuloRepository : IModulo
    {
        private readonly IFactoryConnection _factoryConnection;

        public ModuloRepository(IFactoryConnection factoryConnection)
        {
            _factoryConnection = factoryConnection;
        }

        public Task<long> DeleteModulo(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<ModuloDTO> ObtenerModuloId(Guid id)
        {
            var storeProcedure = "proc_obtener_moduloId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idModulo", id);


                var connection = _factoryConnection.GetConnection();
                ModuloDTO? moduloId = await connection.QueryFirstAsync<ModuloDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return moduloId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a los modulos");
            }

        }
        public async Task<IEnumerable<ModuloDTO>> ObtenerModulo()
        {
            IEnumerable<ModuloDTO>? moduloList = null;
            var storeProcedure = "proc_obtener_modulo";

            try
            {
                var connection = _factoryConnection.GetConnection();
                moduloList = await connection.QueryAsync<ModuloDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return moduloList;
        }
        public async Task<ModuloDTO> RegisterModulo(ModuloDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_modulo";
            try
            {
                var connection = _factoryConnection.GetConnection();
                var moduloCreado = await connection.QueryFirstOrDefaultAsync<ModuloDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    sigla = param.Sigla,
                    idIdioma = param.IdIdioma,
                   
                    idNivel = param.IdNivel,
                    creadoPor = (string?)null, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = (string?)null,
                    eliminadoPor = (string?)null,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return moduloCreado;

            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de los modulos", server = e });
            }
        }
        public Task<long> UpdateModulo(ModuloDTO param)
        {
            throw new NotImplementedException();
        }

    }
}
