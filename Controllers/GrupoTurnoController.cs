using EduServer_Plataform.Application.Services.Command.GrupoTurno;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("grupoturno")]
    [ApiController]
    public class GrupoTurnoController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateGrupoTurno(CreateGrupoTurno data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateGrupoTurno(UpdateGrupoTurno data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteGrupoTurno(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteGrupoTurno { IdGrupoTurno = id }, token);
        }
    }
}
