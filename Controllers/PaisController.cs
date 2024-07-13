using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Application.Services.Queries.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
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

        [HttpGet()]
        public async Task<ActionResult<List<PaisDTO>>> GetAllPais(CancellationToken token)
        {
            return await Mediator.Send(new GetAllPais(), token);
        }

        // GET("{id}"): getOnePais
        [HttpGet("{id}")]
        public async Task<ActionResult<PaisDTO>> GetPaisId(Guid id, CancellationToken token)
        {
            var pais = await Mediator.Send(new GetPaisId { IdPais = id }, token);
            if (pais == null)
            {
                return NotFound();
            }
            return Ok(pais);
        }
    }
}
