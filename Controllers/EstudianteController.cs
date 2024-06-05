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
        public async Task<ActionResult<PaginacionModel>> Paginacion(PaginacionEstudiante data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost]
        public async Task<ActionResult<string>> CrearEstudiante(CreateEstudiante data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut]
        public async Task<ActionResult<int>> EditarEstudiante(UpdateEstudiante data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete()]
        public async Task<ActionResult<int>> EliminarEstudiante(string codEst)
        {
            //try
            //{
            //    token.ThrowIfCancellationRequested();
            //    await Task.Delay(5000, token);
            //}
            //catch (OperationCanceledException)
            //{
            //    return BadRequest();
            //}
            return await Mediator.Send(new DeleteEstudiante { CodEstudiante = codEst });
        }

    }
}
