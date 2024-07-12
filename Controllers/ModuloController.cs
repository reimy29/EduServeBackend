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

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateModulo(UpdateModulo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteModulo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteModulo { IdModulo = id }, token);
        }
    }
}
