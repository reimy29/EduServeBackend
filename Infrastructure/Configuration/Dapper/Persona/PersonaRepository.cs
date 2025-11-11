using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Data.Entity;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona
{
    public class PersonaRepository : IPersona
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;
        private readonly eduserverContext _context;
        private readonly IWebHostEnvironment _env;

        public PersonaRepository(IFactoryConnection factoryConnection, IUserSesion userSesion, eduserverContext context, IWebHostEnvironment env)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
            _context = context;
            _env = env;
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
        public async Task<IEnumerable<EstadisticaGeneroDTO>> ObtenerEstadisticaGeneroAsync()
        {
            IEnumerable<EstadisticaGeneroDTO>? estadisticaList = null;
            var storeProcedure = "proc_estadistica_genero_idioma";

            try
            {
                var connection = _factoryConnection.GetConnection();
                estadisticaList = await connection.QueryAsync<EstadisticaGeneroDTO>(
                    storeProcedure,
                    null,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception e)
            {
                throw new Exception("Error al obtener estadísticas de género", e);
            }
            finally
            {
                _factoryConnection.CloseConnection();
            }

            return estadisticaList;
        }

        public async Task<PersonaDTO> RegisterPersona(PersonaDTO param, IDbConnection connection, IDbTransaction transaction, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_persona";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var command = new CommandDefinition(
                    storeProcedure,
                    new
                    {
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
                        creadoPor = userNameSesion,
                        actualizadoPor = userNameSesion,
                        codigoRegion = param.CodigoRegion
                    },
                    commandType: CommandType.StoredProcedure,
                    transaction: transaction,
                    cancellationToken: cancellationToken
                );

                var resultado = await connection.QueryFirstOrDefaultAsync<PersonaDTO>(command);
                return resultado;
            }
            catch (Exception e)
            {            
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de la persona", server = e });
            }
        }
        public Task<long> UpdatePersona(PersonaDTO param)
        {
            throw new NotImplementedException();
        }
        //Update Imagen Perfil
        public async Task<PersonaDTO> GetByIdAsync(Guid id)
        {
            var persona = await _context.Persona.FindAsync(id); // Asumiendo que la entidad se llama "Persona"
            if (persona == null) return null;

            return new PersonaDTO
            {
                IdPersona = persona.IdPersona,
                Imagen = persona.Imagen,
                Nombre = persona.Nombre,
                Apellido = persona.Apellido,
                // Mapear el resto de propiedades
            };
        }

        public async Task<int> ActualizarImagenPersona(Guid idPersona, string imagen)
        {
            var persona = await _context.Persona.FindAsync(idPersona);
            if (persona == null) return 0;

            persona.Imagen = imagen;
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Guid id, string imagePath)
        {
            var persona = await _context.Persona.FindAsync(id);
            if (persona == null) return false;

            persona.Imagen = imagePath;
            _context.Persona.Update(persona);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteImagenPerfilAsync(Guid idPersona)
        {
            var persona = await _context.Persona.FindAsync(idPersona);
            if (persona == null) return false;

            if (!string.IsNullOrEmpty(persona.Imagen))
            {
                try
                {
                    // Extraer solo el nombre del archivo de la ruta almacenada
                    var storedPath = persona.Imagen; // "images/perfil/archivo.jpg"
                    var fileName = Path.GetFileName(storedPath); // "archivo.jpg"

                    // Construir la ruta física correcta
                    var fullPath = Path.Combine(_env.WebRootPath, "images", "perfil", fileName);

                    Console.WriteLine($"Ruta completa de imagen: {fullPath}");

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                        Console.WriteLine("Imagen eliminada correctamente");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al eliminar imagen: {ex.Message}");
                }
            }

            persona.Imagen = null;
            _context.Persona.Update(persona);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
