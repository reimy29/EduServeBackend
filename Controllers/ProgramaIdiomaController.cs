using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using EduServer_Plataform.Application.Services.Queries.ProgramaIdioma;
using Microsoft.AspNetCore.Authorization;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.AspNetCore.Mvc;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("programaidioma")]
    [ApiController]
    public class ProgramaIdiomaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<ProgramaIdiomaDTO>> CreateProgramaIdioma(CreateProgramaIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<ProgramaIdioma>))]
        public async Task<ActionResult<ProgramaIdiomaDTO>> UpdateProgramaIdioma(Guid id, UpdateProgramaIdioma data, CancellationToken cancellationToken)
        {
            data.IdProgramaIdioma = id;
            return await Mediator.Send(data, cancellationToken);
        }

        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<ProgramaIdioma>))]
        public async Task<IActionResult> DeleteProgramaIdioma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteProgramaIdioma { IdProgramaIdioma = id }, token);
        }

        [HttpGet()]
        public async Task<ActionResult<List<ProgramaIdiomaDTO>>> GetAllProgramaIdioma(CancellationToken token)
        {
            var programaidiomas = await Mediator.Send(new GetAllProgramaIdioma(), token);  // Utiliza la propiedad Mediator
            return Ok(programaidiomas);
        }

        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<ProgramaIdioma>))]
        public async Task<ActionResult<ProgramaIdiomaDTO>> GetOneProgramaIdiomaId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetProgramaIdiomaId { IdProgramaIdioma = id }, cancellationToken);
        }
    }
}
