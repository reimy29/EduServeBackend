using EduServer_Plataform.Application.Services.Command.DocenteIdioma;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("docenteidioma")]
    [ApiController]
    public class DocenteIdiomaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateDocenteIdioma(CreateDocenteIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateDocenteIdioma(UpdateDocenteIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteDocenteIdioma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteDocenteIdioma { IdDocenteIdioma = id }, token);
        }
    }
}
