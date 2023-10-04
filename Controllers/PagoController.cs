using EduServer_Plataform.Application.Services.Command.Pago;
using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Application.Services.Queries.Pago;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("payments")]
    [ApiController]
    public class PagoController : CustomControllerBase
    {
        [HttpPost("pagination-matriculas")]
        public async Task<ActionResult<PaginacionModel>> PaginacionMatricula(PaginationPagoMatricula data, CancellationToken token)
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

        [HttpPost("pagination-modules")]
        public async Task<ActionResult<PaginacionModel>> PaginacionModulo(PaginationPagoModulo data, CancellationToken token)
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


        [HttpPost()]
        public async Task<ActionResult<Guid>> CrearPago(CreatePago data, CancellationToken token)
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
    }
}
