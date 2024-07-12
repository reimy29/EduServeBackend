using EduServer_Plataform.Application.Services.Command.Horario;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("horario")]
    [ApiController]
    public class HorarioController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateHorario(CreateHorario data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateHorario(UpdateHorario data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteHorario(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteHorario { IdHorario = id }, token);
        }
    }
}
