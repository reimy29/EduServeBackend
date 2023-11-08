using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Usuario.Command;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Usuario.Query;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("auth/[controller]")]
    [ApiController]
    public class UserController : CustomControllerBase
    {
        [HttpPost("query")]
        public async Task<ActionResult<UsuarioDto>> Login(Login.Ejecuta parametro)
        {
            return await Mediator.Send(parametro);
        }

        //[Authorize(Roles = "ADM,SECT,DOC,EST")]
        [HttpPost("register")]
        public async Task<ActionResult<UsuarioDto>> Registro(Register.Ejecute parametros)
        {
            return await Mediator.Send(parametros);
        }

        [Authorize(Roles = "ADM,SECT,DOC,EST")]
        [HttpGet("userInfo")]
        public async Task<ActionResult<UsuarioDto>> DevolverUsuario()
        {
            return await Mediator.Send(new UsuarioActual.Ejecutar());
        }


        [Authorize(Roles = "ADM,SECT,DOC,EST")]
        [HttpPut()]
        public async Task<ActionResult<UsuarioDto>> ActualizarUsuario(UsuarioActualizar.UpdateUser parametro)
        {
            return await Mediator.Send(parametro);
        }

    }
}
