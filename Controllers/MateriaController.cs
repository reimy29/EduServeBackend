using EduServer_Plataform.Application.Services.Command.Materia;
using EduServer_Plataform.Application.Services.Queries.Materia;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("matter")]
    [ApiController]
    public class MateriaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM,SECT")]
        [HttpPost]
        public async Task<ActionResult<long>> CreateMateria(CreateMateria data, CancellationToken token)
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
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> Paginacion(PaginacionMateria data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut("{id}")]
        public async Task<ActionResult<Unit>> ActualizarMateria(int id, UpdateMateria data, CancellationToken token)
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
            data.MateriaId = id;
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> EliminarMateria(int id, CancellationToken token)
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
            return await Mediator.Send(new DeleteMateria{ MateriaId = id });
        }
    }
}
