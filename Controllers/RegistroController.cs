using EduServer_Plataform.Application.Services.Command.Registro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("registro")]
    [ApiController]
    public class RegistroController : CustomControllerBase
    {
<<<<<<< HEAD
        [Authorize(Roles = "ADM,EST")]
        [HttpGet("search/student/{student}")]
        public async Task<ActionResult<List<object>>> GetRegister(string student)
        {
            return await Mediator.Send(new GetRegistro { IdEstudiante = student });
        }

        /*[Authorize(Roles = "ADM,DOC,EST")]
        [HttpGet("search/matter/{idMatter}")]
        public async Task<ActionResult<List<object>>> GetRegisterStudent(Guid idIdioma)
        {
            return await Mediator.Send(new GetRegistroEstudiante { idIdioma = idIdioma });
        }*/

        [Authorize(Roles = "ADM,SECT")]
=======
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateRegistro(CreateRegistro data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateRegistro(UpdateRegistro data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteRegistro(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteRegistro { IdRegistro = id }, token);
        }
    }
}
