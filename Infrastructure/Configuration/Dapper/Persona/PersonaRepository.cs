using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona
{
    public class PersonaRepository : IPersona
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public PersonaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }
        public Task<long> DeletePersona(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<PersonaDTO> ObtenerPersonaId(Guid id)
        {
            var storeProcedure = "proc_obtener_personaId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idPersona", id);


                var connection = _factoryConnection.GetConnection();
                PersonaDTO? personaId = await connection.QueryFirstAsync<PersonaDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return personaId;
            }
            catch
            {
                throw new Exception("No se logro encontrar a la persona");
            }

        }
        public async Task<IEnumerable<PersonaDTO>> ObtenerPersonas()
        {
            IEnumerable<PersonaDTO>? personaList = null;
            var storeProcedure = "proc_obtener_persona";

            try
            {
                var connection = _factoryConnection.GetConnection();
                personaList = await connection.QueryAsync<PersonaDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return personaList;
        }
        public async Task<PersonaDTO> RegisterPersona(PersonaDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_persona";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {              
                var connection = _factoryConnection.GetConnection();
                var resultado = await connection.QueryFirstOrDefaultAsync<PersonaDTO>(new CommandDefinition(storeProcedure, new
                {
                    //nombreCompleto = param.NombreCompleto,
                    nombre = param.Nombre,
                    apellido = param.Apellido,
                    celular = param.Celular,
                    correo = param.Correo,
                    ci = param.Ci,
                    fechaNacimiento = param.FechaNacimiento,
                    idDepartamento = param.IdDepartamento,
                    idProvincia = param.IdProvincia,
                    sexo = param.Sexo,
                    anioAdmision = param.AnioAdmision,
                    usuario = param.Usuarioid,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,

                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
                _factoryConnection.CloseConnection();               
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de la persona", server = e });
            }
            /*var storeProcedure = "proc_reg_persona";
            try
            {
                var connection = transaction.Connection; // Use the connection from the transaction
                var resultado = await connection.QueryFirstOrDefaultAsync<PersonaDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombreCompleto = param.NombreCompleto,
                    celular = param.Celular,
                    correo = param.Correo,
                    ci = param.Ci,
                    fechaNacimiento = param.FechaNacimiento,
                    idDepartamento = param.IdDepartamento,
                    idProvincia = param.IdProvincia,
                    sexo = param.Sexo,
                    anioAdmision = param.AnioAdmision,
                    usuario = param.Usuarioid,
                    creadoPor = (string?)null, // aquí será reemplazado el valor por el usuario en sesión
                    actualizadoPor = (string?)null,

                }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
                return resultado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de la persona", server = e });
            }*/
        }

        public Task<long> UpdatePersona(PersonaDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
