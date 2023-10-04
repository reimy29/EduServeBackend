using EduServer_Plataform.Application.Services.Command.Persona;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("person")]
    [ApiController]
    public class PersonaController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreatePersona(CreatePersona data,CancellationToken token)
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
            return await Mediator.Send(data,token);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpPut("{id}")]
        public async Task<ActionResult<int>> UpdatePersona(long id, UpdatePersona data, CancellationToken token)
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
            data.IdPersona = id;
            return await Mediator.Send(data, token);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeletePersona(Guid id, CancellationToken token)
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
            return await Mediator.Send(new DeletePersona { IdPersona = id }, token);
        }
    }
}
