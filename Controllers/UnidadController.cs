using EduServer_Plataform.Application.Services.Command.Unidad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("unidad")]
    [ApiController]
    public class UnidadController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateUnidad(CreateUnidad data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateUnidad(UpdateUnidad data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteUnidad(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteUnidad { IdUnidad = id }, token);
        }
    }
}
