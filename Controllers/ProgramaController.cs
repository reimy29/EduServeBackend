using EduServer_Plataform.Application.Services.Command.Programa;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("programa")]
    [ApiController]
    public class ProgramaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreatePrograma(CreatePrograma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdatePrograma(UpdatePrograma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeletePrograma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeletePrograma { IdPrograma = id }, token);
        }

    }
}
