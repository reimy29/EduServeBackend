using EduServer_Plataform.Application.Services.Command.CursoExtra;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EduServer_Plataform.Controllers
{
    [Route("cursoextra")]
    [ApiController]

    public class CursoExtraController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        public async Task<ActionResult<CursoExtraDTO>> CreateCursoExtra(CreateCursoExtra data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<CursoExtra>))]
        public async Task<ActionResult<CursoExtraDTO>> UpdateCursoExtra(Guid id, UpdateCursoExtra data, CancellationToken cancellationToken)
        {
            data.IdCursoExtra = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<CursoExtra>))]
        public async Task<IActionResult> DeleteCursoExtra(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteCursoExtra { IdCursoExtra = id }, token);
        }

    }
}
