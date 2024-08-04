using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Application.Services.Queries.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("programa")]
    [ApiController]
    public class ProgramaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        public async Task<ActionResult<ProgramaDTO>> CreatePrograma(CreatePrograma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Programa>))]
        public async Task<ActionResult<ProgramaDTO>> UpdatePrograma(Guid id, UpdatePrograma data, CancellationToken cancellationToken)
        {
            data.IdPrograma = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Programa>))]
        public async Task<IActionResult> DeletePrograma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeletePrograma { IdPrograma = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<List<ProgramaDTO>>> GetAllPrograma(CancellationToken token)
        {
            var programas = await Mediator.Send(new GetAllPrograma(), token);  // Utiliza la propiedad Mediator
            return Ok(programas);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Programa>))]
        public async Task<ActionResult<ProgramaDTO>> GetOneProgramaId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetProgramaId { IdPrograma = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("ididioma/{idIdioma}")]
        //[ServiceFilter(typeof(ValidarExisteEntidadById<Programa>))]
        public async Task<ActionResult<List<ProgramaDTO>>> GetAllProgramasByIdiomaId(Guid idIdioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllProgramasByIdiomaId { IdIdioma = idIdioma }, cancellationToken);
        }
    }
}
