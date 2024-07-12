using EduServer_Plataform.Application.Services.Command.Modulo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("modulo")]
    [ApiController]
    public class ModuloController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateModulo(CreateModulo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

<<<<<<< HEAD
        [Authorize(Roles = "ADM,SECT,DOC,EST")]
        [HttpGet("search/year/{year}")]
        public async Task<ActionResult<List<object>>> GetActivityStudent(Guid idModulo)
        {
            return await Mediator.Send(new GetModuloById { IdModulo = idModulo });
=======
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateModulo(UpdateModulo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteModulo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteModulo { IdModulo = id }, token);
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        }
    }
}
