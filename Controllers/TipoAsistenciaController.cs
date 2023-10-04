using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Application.Services.Queries.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("asistence")]
    [ApiController]
    public class TipoAsistenciaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM")]
        [HttpGet]
        public async Task<IEnumerable<TipoDTO>> ObtenerTipo()
        {
            return await Mediator.Send(new GetTipoAsistencia());
        }

        [Authorize(Roles = "ADM")]
        [HttpPost]
        public async Task<ActionResult<int>> CrearTipoAsistencia(CreateTipoAsistencia data, CancellationToken token)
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

        [Authorize(Roles = "ADM")]
        [HttpPut("{id}")]
        public async Task<ActionResult<int>> UpdateTipoAsistencia(int id, UpdateTipoAsistencia data, CancellationToken token)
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
            data.IdTipo = id;
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<Unit>> DeleteTipo(int id, CancellationToken token)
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
            return await Mediator.Send(new DeleteTipoAsistencia { idTipo = id});
        }
    }
}
