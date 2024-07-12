using EduServer_Plataform.Application.Services.Command.Modalidad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("modalidad")]
    [ApiController]
    public class ModalidadController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateModalidad(CreateModalidad data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateModalidad(UpdateModalidad data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteModalidad(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteModalidad { IdModalidad = id }, token);
        }
    }
}
