using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.RolUsuario;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Rol;

namespace EduServer_Plataform.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class RolController : CustomControllerBase
    {
        //[Authorize(Roles = "ADM")]
        [HttpPost]
        public async Task<ActionResult<Unit>> RegisterRol(NuevoRol.Crear parametro)
        {
            return await Mediator.Send(parametro);
        }

        //[Authorize(Roles = "ADM")]
        [HttpDelete]
        public async Task<ActionResult<Unit>> DeletedRol(EliminarRol.Eliminar parametro)
        {
            return await Mediator.Send(parametro);
        }

        //[Authorize(Roles = "ADM")]
        [HttpGet("List")]
        public async Task<ActionResult<List<IdentityRole>>> ListRol()
        {
            return await Mediator.Send(new ListadoRol.lista());
        }

        //[Authorize(Roles = "ADM")]
        [HttpPost("AddRolUser")]
        public async Task<ActionResult<Unit>> AddRolUser(UsuarioRol.AddROl parametro)
        {
            return await Mediator.Send(parametro);
        }

        //[Authorize(Roles = "ADM")]
        [HttpPost("DeleteRolUser")]
        public async Task<ActionResult<Unit>> DeleteRolUser(UsuarioRolEliminar.DeleteRolUser parametro)
        {
            return await Mediator.Send(parametro);
        }


        //[Authorize(Roles = "ADM")]
        [HttpGet("ListRolUser/{username}")]
        public async Task<ActionResult<List<string>>> ListUserRol(string username)
        {
            return await Mediator.Send(new ListUsuarioRol.Ejecutar { Username = username });
        }
    }
}
