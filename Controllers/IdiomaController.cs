using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("idioma")]
    [ApiController]

    public class IdiomaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<IdiomaDTO>> CreateIdioma(CreateIdioma data, CancellationToken token)
        {         
            return await Mediator.Send(data, token);
        }

        [HttpPut("{id}")]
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
