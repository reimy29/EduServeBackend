using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("grupo")]
    [ApiController]
    public class GrupoController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<GrupoDTO>> CreateGrupo(CreateGrupo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<GrupoDTO>> UpdateGrupo(UpdateGrupo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGrupo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteGrupo { IdGrupo = id }, token);
        }
    }
}
