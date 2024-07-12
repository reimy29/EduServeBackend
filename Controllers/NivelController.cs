using EduServer_Plataform.Application.Services.Command.Nivel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("nivel")]
    [ApiController]
        public class NivelController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateNivel(CreateNivel data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateNivel(UpdateNivel data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteNivel(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteNivel { IdNivel = id }, token);
        }
    }
}
