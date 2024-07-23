using Dapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using System.Data;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Configuration.Dapper.OrganizacionSocial
{
    public class OrganizacionSocialRepository : IOrganizacionSocial
    {
        private readonly IFactoryConnection _factoryConnection;
        private readonly IUserSesion _userSesion;

        public OrganizacionSocialRepository(IFactoryConnection factoryConnection, IUserSesion userSesion)
        {
            _factoryConnection = factoryConnection;
            _userSesion = userSesion;
        }

        public Task<long> DeleteOrganizacionSocial(long id)
        {
            throw new NotImplementedException();
        }
        public async Task<OrganizacionSocialDTO> ObtenerOrganizacionSocialId(Guid id)
        {
            var storeProcedure = "proc_obtener_organizacionsocialId";
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("idOrganizacionSocial", id);


                var connection = _factoryConnection.GetConnection();
                OrganizacionSocialDTO? organizacionsocialId = await connection.QueryFirstAsync<OrganizacionSocialDTO>(
                    storeProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                _factoryConnection.CloseConnection();
                return organizacionsocialId;
            }
            catch
            {
                throw new Exception("No se logro encontrar la organizacion social");
            }
        }
        public async Task<IEnumerable<OrganizacionSocialDTO>> ObtenerOrganizacionSocial()
        {
            IEnumerable<OrganizacionSocialDTO>? organizacionsocialList = null;
            var storeProcedure = "proc_obtener_organizacionsocial";

            try
            {
                var connection = _factoryConnection.GetConnection();
                organizacionsocialList = await connection.QueryAsync<OrganizacionSocialDTO>(storeProcedure, null, commandType: CommandType.StoredProcedure);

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

            return organizacionsocialList;
        }
        public async Task<OrganizacionSocialDTO> RegisterOrganizacionSocial(OrganizacionSocialDTO param, CancellationToken cancellationToken)
        {
            var storeProcedure = "proc_reg_organizacionsocial";
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            try
            {
                var connection = _factoryConnection.GetConnection();
                var organizacionsocialCreado = await connection.QueryFirstOrDefaultAsync<OrganizacionSocialDTO>(new CommandDefinition(storeProcedure, new
                {
                    nombre = param.Nombre,
                    descripcion = param.Descripcion,
                    creadoPor = userNameSesion, //aqui sera reemplazado el valor por el usuario en sesion
                    actualizadoPor = userNameSesion,
                    eliminadoPor = userNameSesion,
                    eliminadoEn = (DateTime?)null
                },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                _factoryConnection.CloseConnection();
                return organizacionsocialCreado;
            }
            catch (Exception e)
            {
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se guardaron los datos de las organizacion social", server = e });
            }
        }

        public Task<long> UpdateOrganizacionSocial(OrganizacionSocialDTO param)
        {
            throw new NotImplementedException();
        }
    }
}
