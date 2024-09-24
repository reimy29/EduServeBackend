using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("grupo")]
    [ApiController]
    public class GrupoController : CustomControllerBase
    {
        //[Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Turno>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Docente>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modulo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modalidad>))]
        public async Task<ActionResult<GrupoDTO>> CreateGrupo(CreateGrupo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Grupo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Turno>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Docente>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modulo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modalidad>))]
        public async Task<ActionResult<GrupoDTO>> UpdateGrupo(Guid id, UpdateGrupo data, CancellationToken cancellationToken)
        {
            data.IdGrupo = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Grupo>))]
        public async Task<IActionResult> DeleteGrupo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteGrupo { IdGrupo = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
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
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Grupo>))]
        public async Task<ActionResult<GrupoDTO>> GetOneGrupoId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGrupoId { IdGrupo = id }, cancellationToken);
        }

        [HttpGet("idnivel/{idNivel}/idmodulo/{idModulo}/ididioma/{idIdioma}/idturno/{idTurno}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetAllGruposByEstudiante(Guid idNivel, Guid idModulo, Guid idIdioma, Guid idTurno, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllGruposByNivelModuloIdioma { IdNivel = idNivel, IdModulo = idModulo, IdIdioma = idIdioma, IdTurno = idTurno }, cancellationToken);
        }
        [HttpGet("iddocente/{iddocente}/ididioma/{ididioma}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetGruposByDocente(Guid iddocente, Guid ididioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGruposByDocente { IdDocente = iddocente, IdIdioma = ididioma }, cancellationToken);
        }
        [HttpGet("ididioma/{ididioma}/idmodulo/{idmodulo}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetGruposByIdiomaAndModulo(Guid ididioma, Guid idmodulo, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGrupoByIdiomaModulo { IdIdioma = ididioma, IdModulo = idmodulo }, cancellationToken);
        }

        [HttpGet("ididioma/{ididioma}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetGruposByIdioma(Guid ididioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGruposByIdioma { IdIdioma = ididioma }, cancellationToken);
        }
    }
}
