using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("grupo")]
    [ApiController]
    public class GrupoController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<GrupoDTO>> CreateGrupo(CreateGrupo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<GrupoDTO>> UpdateGrupo(UpdateGrupo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGrupo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteGrupo { IdGrupo = id }, token);
        }

        [HttpGet()]
        public async Task<ActionResult<List<GrupoDTO>>> GetAllGrupo(CancellationToken token)
        {
            // Envía una solicitud al Mediator para obtener todos los grupos
            var grupos = await Mediator.Send(new GetAllGrupo(), token);

            // Verifica si los grupos son nulos o vacíos
            if (grupos == null || !grupos.Any())
            {
                return NotFound("No se encontraron grupos.");
            }

            // Devuelve una respuesta HTTP 200 OK con la lista de grupos
            return Ok(grupos);
        }

        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Grupo>))]
        public async Task<ActionResult<GrupoDTO>> GetOneGrupoId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGrupoId { IdGrupo = id }, cancellationToken);
        }
    }
}
