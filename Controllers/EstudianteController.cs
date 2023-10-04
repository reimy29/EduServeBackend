using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Application.Services.Queries.Estudiante;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("student")]
    [ApiController]
    public class EstudianteController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> Paginacion(PaginacionEstudiante data, CancellationToken token)
        {
            return await Mediator.Send(data,token);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost]
        public async Task<ActionResult<int>> CrearEstudiante(CreateEstudiante data, CancellationToken token)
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
        [HttpPut]
        public async Task<ActionResult<int>> EditarEstudiante(UpdateEstudiante data, CancellationToken token)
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
        [HttpDelete("{ codEst }")]
        public async Task<ActionResult<int>> EliminarEstudiante(string codEst, CancellationToken token)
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
            return await Mediator.Send(new DeleteEstudiante { CodEstudiante = codEst });
        }

    }
}
