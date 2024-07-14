using EduServer_Plataform.Application.Services.Command.Dia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("dia")]
    [ApiController]
    public class DiaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateDia(CreateDia data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<int>> UpdateDia(UpdateDia data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteDia(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteDia { IdDia = id }, token);
        }
    }
}
