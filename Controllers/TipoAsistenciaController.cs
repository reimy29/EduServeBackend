using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Application.Services.Queries.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("tipoasistencia")]
    [ApiController]
    public class TipoAsistenciaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        public async Task<ActionResult<TipoAsistenciaDTO>> CreateTipoAsistencia(CreateTipoAsistencia data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<TipoAsistencia>))]
        public async Task<ActionResult<TipoAsistenciaDTO>> UpdateTipoAsistencia(Guid id, UpdateTipoAsistencia data, CancellationToken cancellationToken)
        {
            data.IdTipoAsistencia = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<TipoAsistencia>))]
        public async Task<IActionResult> DeleteTipoAsistencia(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteTipoAsistencia { IdTipoAsistencia = id }, token);
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpGet()]
        public async Task<ActionResult<List<TipoAsistenciaDTO>>> GetAllTipoAsistencia(CancellationToken token)
        {
            var tipoasistencias = await Mediator.Send(new GetAllTipoAsistencia(), token);  // Utiliza la propiedad Mediator
            return Ok(tipoasistencias);
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<TipoAsistencia>))]
        public async Task<ActionResult<TipoAsistenciaDTO>> GetOneTipoAsistenciaId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetTipoAsistenciaId { IdTipoAsistencia = id }, cancellationToken);
        }
    }
}
