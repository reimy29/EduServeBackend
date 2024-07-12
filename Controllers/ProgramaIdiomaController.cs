using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("programaidioma")]
    [ApiController]
    public class ProgramaIdiomaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateProgramaIdioma(CreateProgramaIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateProgramaIdioma(UpdateProgramaIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteProgramaIdioma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteProgramaIdioma { IdProgramaIdioma = id }, token);
        }
    }
}
