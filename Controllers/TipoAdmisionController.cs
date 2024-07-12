using EduServer_Plataform.Application.Services.Command.TipoAdmision;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("tipoadmision")]
    [ApiController]
    public class TipoAdmisionController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateTipoAdmision(CreateTipoAdmision data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateTipoAdmision(UpdateTipoAdmision data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteTipoAdmision(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteTipoAdmision { IdTipoAdmision = id }, token);
        }
    }
}
