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
       // [Authorize(Roles = "ADM, SADM")]
        [HttpPost("login")]
        public async Task<ActionResult<UsuarioDto>> Login(Login.Ejecuta parametro)
        {
            return await Mediator.Send(parametro);
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpPost("register")]
        public async Task<ActionResult<UsuarioDto>> Registro(Register.Ejecute parametros)
        {
            return await Mediator.Send(parametros);
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("userInfo")]
        public async Task<ActionResult<UsuarioDto>> DevolverUsuario()
        {
            return await Mediator.Send(new UsuarioActual.Ejecutar());
        }

        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpPut()]
        public async Task<ActionResult<UsuarioDto>> ActualizarPassword(UsuarioActualizar.UpdatePassword parametro)
        {
            return await Mediator.Send(parametro);
        }
    }
}
