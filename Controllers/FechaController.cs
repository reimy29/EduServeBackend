using EduServer_Plataform.Application.Services.Command.Fecha;
using EduServer_Plataform.Application.Services.Queries.Fecha;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ModuleController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,SECT")]
        [HttpGet]
        public async Task<ActionResult<List<object>>> GetFecha(CancellationToken token)
        {
            return await Mediator.Send(new GetFecha());
        }
        [HttpPost()]
        public async Task<ActionResult<int>> CreateFecha(CreateFecha data, CancellationToken token)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(5000, token);
            }
            catch (Exception ex) when (ex is TaskCanceledException)
            {
                return BadRequest();
            }
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut("{cod}")]
        public async Task<ActionResult<int>> UpdateFecha(UpdateFecha data, CancellationToken token)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(5000, token);
            }
            catch (Exception ex) when (ex is TaskCanceledException)
            {
                return BadRequest();
            }
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{cod}")]
        public async Task<ActionResult<int>> DeleteFecha(Guid id, CancellationToken token)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(5000, token);
            }
            catch (Exception ex) when (ex is TaskCanceledException)
            {
                return BadRequest();
            }
            return await Mediator.Send(new DeleteFecha { idFecha = id });
        }
    }
}
