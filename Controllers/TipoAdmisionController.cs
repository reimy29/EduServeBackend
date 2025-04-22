using EduServer_Plataform.Application.Services.Command.TipoAdmision;
using EduServer_Plataform.Application.Services.Queries.TipoAdmision;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("tipoadmision")]
    [ApiController]
    public class TipoAdmisionController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        public async Task<ActionResult<TipoAdmisionDTO>> CreateTipoAdmision(CreateTipoAdmision data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<TipoAdmision>))]
        public async Task<ActionResult<TipoAdmisionDTO>> UpdateTipoAdmision(Guid id, UpdateTipoAdmision data, CancellationToken cancellationToken)
        {
            data.IdTipoAdmision = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<TipoAdmision>))]
        public async Task<IActionResult> DeleteTipoAdmision(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteTipoAdmision { IdTipoAdmision = id }, token);
        }
        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet()]
        public async Task<ActionResult<List<TipoAdmisionDTO>>> GetAllTipoAdmision(CancellationToken token)
        {
            var tipoadmisions = await Mediator.Send(new GetAllTipoAdmision(), token);  // Utiliza la propiedad Mediator
            return Ok(tipoadmisions);
        }
        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<TipoAdmision>))]
        public async Task<ActionResult<TipoAdmisionDTO>> GetOneTipoAdmisionId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetTipoAdmisionId { IdTipoAdmision = id }, cancellationToken);
        }

    }
}
