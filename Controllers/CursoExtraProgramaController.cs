using EduServer_Plataform.Application.Services.Command.CursoExtraPrograma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("cursoextraprograma")]
    [ApiController]
    public class CursoExtraProgramaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<CursoExtra>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Programa>))]
        public async Task<ActionResult<CursoExtraProgramaDTO>> CreateCursoExtraPrograma(CreateCursoExtraPrograma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<CursoExtraPrograma>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<CursoExtra>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Programa>))]
        public async Task<ActionResult<CursoExtraProgramaDTO>> UpdateCursoExtraPrograma(Guid id, UpdateCursoExtraPrograma data, CancellationToken cancellationToken)
        {
            data.IdCursoExtraPrograma = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<CursoExtraPrograma>))]
        public async Task<IActionResult> DeleteCursoExtraPrograma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteCursoExtraPrograma { IdCursoExtraPrograma = id }, token);
        }
    }
}
