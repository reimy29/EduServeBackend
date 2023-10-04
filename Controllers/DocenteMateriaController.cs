using EduServer_Plataform.Application.Services.Command.DocenteMateria;
using EduServer_Plataform.Application.Services.Queries.DocenteMateria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("teacherMatter")]
    [ApiController]
    public class DocenteMateriaController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost]
        public async Task<ActionResult<int>> CrearDocenteMateria(CreateDocenteMateria data, CancellationToken token)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(5000, token);
            }
            catch (OperationCanceledException)
            {
                return BadRequest();
            }
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT,DOC")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> Paginacion(PaginationDocenteMateria data, CancellationToken token)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(5000, token);
            }
            catch (OperationCanceledException)
            {
                return BadRequest();
            }
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut("{id}")]
        public async Task<ActionResult<int>> UpdateDocenteMateria(Guid id, UpdateDocenteMateria data, CancellationToken token)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(5000, token);
            }
            catch (OperationCanceledException)
            {
                return BadRequest();
            }
            data.IdRegDocenteMateria = id;
            return await Mediator.Send(data);
        }

    }
}
