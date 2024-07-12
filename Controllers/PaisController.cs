using EduServer_Plataform.Application.Services.Command.Pais;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("pais")]
    [ApiController]
    public class PaisController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreatePais (CreatePais data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [HttpPut()]
        public async Task<ActionResult<int>> UpdatePais (UpdatePais data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeletePais (Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeletePais { IdPais = id }, token);
        }
    }
}
