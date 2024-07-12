using EduServer_Plataform.Application.Services.Command.CursoExtra;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EduServer_Plataform.Controllers
{
    [Route("cursoextra")]
    [ApiController]

    public class CursoExtraController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateCursoExtra(CreateCursoExtra data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateCursoExtra(UpdateCursoExtra data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteCursoExtra(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteCursoExtra { IdCursoExtra = id }, token);
        }

    }
}
