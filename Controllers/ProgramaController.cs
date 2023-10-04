using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Application.Services.Queries;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("programs")]
    [ApiController]
    public class ProgramaController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreatePrograma(List<ProgramaModel> data, CancellationToken token)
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
            return await Mediator.Send(new CreatePrograma { listPrograma = data });
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> Paginacion(PaginationGeneric data, CancellationToken token)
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
        [HttpPut("{id}")]
        public async Task<ActionResult<int>> UpdatePrograma(Guid id, UpdatePrograma data, CancellationToken token)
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
            data.IdPrograma = id;
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeletePrograma(Guid id, CancellationToken token)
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
            return await Mediator.Send(new DeletePrograma { IdPrograma = id });
        }
    }
}
