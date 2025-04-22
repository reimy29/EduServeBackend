using EduServer_Plataform.Application.Services.Command.PlazoNotas;
using EduServer_Plataform.Application.Services.Queries.PlazoNotas;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("plazonotas")]
    [ApiController]
    public class PlazoNotasController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Grupo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Docente>))]
        public async Task<ActionResult<PlazoNotasDTO>> CreatePlazoNotas(CreatePlazoNotas data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<PlazoNotas>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Grupo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Docente>))]
        public async Task<ActionResult<PlazoNotasDTO>> UpdatePlazoNotas(Guid id, UpdatePlazoNotas data, CancellationToken cancellationToken)
        {
            data.IdPlazoNotas = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<PlazoNotas>))]
        public async Task<IActionResult> DeletePlazoNotas(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeletePlazoNotas { IdPlazoNotas = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<List<PlazoNotasDTO>>> GetAllPlazoNotas(CancellationToken token)
        {
            var plazonotas = await Mediator.Send(new GetAllPlazoNotas(), token);  // Utiliza la propiedad Mediator
            return Ok(plazonotas);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<PlazoNotas>))]
        public async Task<ActionResult<PlazoNotasDTO>> GetOnePlazoNotasId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetPlazoNotasId { IdPlazoNotas = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost("extensiones")]
        public async Task<IActionResult> CrearExtension([FromBody] CreateExtensionPlazoNotas command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

    }
}
