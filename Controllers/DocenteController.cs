using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("teachers")]
    [ApiController]
    public class DocenteController : CustomControllerBase
    {
        [Authorize(Roles = "ADM,SECT")]
        [HttpGet("{name}")]
        public async Task<ActionResult<List<object>>> GetDocenteName(string name, CancellationToken token)
        {
            return await Mediator.Send(new GetDocentebyName { nombreCompleto =  name});
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreateDocente(CreateDocente data, CancellationToken token)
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

        [Authorize(Roles = "ADM,SECT,DOC")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> PaginationDocente(PaginationDocente data, CancellationToken token)
        {
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpPut("{cod}")]
        public async Task<ActionResult<int>> UpdateDocente(string cod,UpdateDocente data, CancellationToken token)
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
            data.CodDocente = cod;
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{cod}")]
        public async Task<ActionResult<int>> DeleteDocente(string cod, CancellationToken token)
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
            return await Mediator.Send(new DeleteDocente { CodDocente = cod});
        }
    }
}
