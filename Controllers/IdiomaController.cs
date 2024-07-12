using EduServer_Plataform.Application.Services.Command.Idioma;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("idioma")]
    [ApiController]

    public class IdiomaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateIdioma(CreateIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateIdioma(UpdateIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteIdioma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteIdioma { IdIdioma = id }, token);
        }
    }
}
