using EduServer_Plataform.Application.Services.Command.Categoria;
using EduServer_Plataform.Application.Services.Queries.Categoria;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CategoriaController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,SECT")]
        [HttpGet]
        public async Task<ActionResult<List<object>>> GetCategoria(CancellationToken token)
        {
            return await Mediator.Send(new GetCategoria());
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreateCategoria(CreateCategoria data, CancellationToken token)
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
        public async Task<ActionResult<int>> UpdateCategoria(UpdateCategoria data, CancellationToken token)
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
        public async Task<ActionResult<int>> DeleteCategoria(Guid id, CancellationToken token)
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
            return await Mediator.Send(new DeleteCategoria { idCategoria = id });
        }
    }
}
