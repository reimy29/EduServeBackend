using EduServer_Plataform.Application.Services.Command.Provincia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("provincia")]
    [ApiController]
    public class ProvinciaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateProvincia (CreateProvincia data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateProvincia (UpdateProvincia data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteProvincia (Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteProvincia { IdProvincia = id }, token);
        }
    }
}
