using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("eleccionidioma")]
    [ApiController]
    public class EleccionIdiomaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateEleccionIdioma(CreateEleccionIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateEleccionIdioma(UpdateEleccionIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteEleccionIdioma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteEleccionIdioma { IdEleccionIdioma = id }, token);
        }
    }
}
