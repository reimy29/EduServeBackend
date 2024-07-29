using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("docente")]
    [ApiController]
    public class DocenteController : CustomControllerBase
    {
       // [Authorize(Roles = "ADM,SECT")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> PaginationDocente(PaginationDocente data)
        {
            return await Mediator.Send(data);
        }
       // [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Persona>))]
        public async Task<ActionResult<DocenteDTO>> CreateDocente(CreateDocente data)
        {
            return await Mediator.Send(data);
        }

        [HttpGet()]
        public async Task<ActionResult<IEnumerable<DocentePersonaUserResponseDTO>>> GetAllDocente()
        {
            return await Mediator.Send(new GetAllDocentes());
        }

        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Docente>))]
        public async Task<ActionResult<DocentePersonaUserResponseDTO>> GetOneDocente(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetDocenteId { IdDocente = id }, cancellationToken);
        }

        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Docente>))]       
        public async Task<ActionResult<DocenteDTO>> UpdateDocente(Guid id, UpdateDocente data, CancellationToken cancellationToken)
        {
            data.IdDocente = id;
            return await Mediator.Send(data, cancellationToken);
        }

        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Docente>))]
        public async Task<IActionResult> DeleteDocente(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteDocente { IdDocente = id }, token);
        }

        [HttpGet("GetDocentesByIdioma/{idIdioma}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Docente>))]
        public async Task<ActionResult<List<DocenteDTO>>> GetDocentesByIdioma(Guid idIdioma, CancellationToken token)
        {
            var request = new GetAllDocentesByIdiomaId { IdIdioma = idIdioma };
            var result = await Mediator.Send(request, token);
            return Ok(result);
        }
    }
}
