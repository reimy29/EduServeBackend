using EduServer_Plataform.Application.Services.Command.Turno;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("turno")]
    [ApiController]
    public class TurnoController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateTurno(CreateTurno data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateTurno(UpdateTurno data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteTurno(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteTurno { IdTurno = id }, token);
        }
    }
}
