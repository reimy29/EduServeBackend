using EduServer_Plataform.Application.Services.Command.CursoExtraPrograma;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("cursoextraprograma")]
    [ApiController]
    public class CursoExtraProgramaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateCursoExtraPrograma(CreateCursoExtraPrograma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateCursoExtraPrograma(UpdateCursoExtraPrograma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteCursoExtraPrograma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteCursoExtraPrograma { IdCursoExtraPrograma = id }, token);
        }
    }
}
