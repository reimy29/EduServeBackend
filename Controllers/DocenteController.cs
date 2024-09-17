using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("docente")]
    [ApiController]
    public class DocenteController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, DOC, SADM")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> PaginationDocente(PaginationDocente data)
        {
            return await Mediator.Send(data);
        }
        //[Authorize(Roles = "ADM, DOC, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Persona>))]
        public async Task<ActionResult<DocenteDTO>> CreateDocente(CreateDocente data)
        {
            return await Mediator.Send(data);
        }
        [Authorize(Roles = "ADM, DOC, SADM")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<DocentePersonaUserResponseDTO>>> GetAllDocente()
        {
            return await Mediator.Send(new GetAllDocentes());
        }
        [Authorize(Roles = "ADM, DOC, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Docente>))]
        public async Task<ActionResult<DocentePersonaUserResponseDTO>> GetOneDocente(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetDocenteId { IdDocente = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, DOC, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Docente>))]       
        public async Task<ActionResult<DocenteDTO>> UpdateDocente(Guid id, UpdateDocente data, CancellationToken cancellationToken)
        {
            data.IdDocente = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, DOC, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Docente>))]
        public async Task<IActionResult> DeleteDocente(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteDocente { IdDocente = id }, token);
        }
        [Authorize(Roles = "ADM, DOC, SADM")]
        [HttpGet("ididioma/{idIdioma}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Docente>))]
        public async Task<ActionResult<List<DocenteDTO>>> GetDocentesByIdioma(Guid idIdioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllDocentesByIdiomaId { IdIdioma = idIdioma }, cancellationToken);
        }
    }
}
