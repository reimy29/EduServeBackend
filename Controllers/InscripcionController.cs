using EduServer_Plataform.Application.Services.Command.Inscripcion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("inscripcion")]
    [ApiController]

    public class InscripcionController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateInscripcion(CreateInscripcion data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateInscripcion(UpdateInscripcion data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteInscripcion(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteInscripcion { IdInscripcion = id }, token);
        }

    }
}
