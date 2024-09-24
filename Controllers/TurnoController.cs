using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Application.Services.Queries.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("turno")]
    [ApiController]
    public class TurnoController : CustomControllerBase
    {
        //[Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        public async Task<ActionResult<TurnoDTO>> CreateTurno(CreateTurno data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<TurnoDTO>>> GetAllTurno()
        {
            return await Mediator.Send(new GetAllTurnos());
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Turno>))]
        public async Task<ActionResult<TurnoDTO>> GetOneTurno(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetTurnoId { IdTurno = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Turno>))]
        public async Task<ActionResult<TurnoDTO>> UpdateTurno(Guid id, UpdateTurno data, CancellationToken cancellationToken)
        {
            data.IdTurno = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Turno>))]
        public async Task<IActionResult> DeleteTurno(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteTurno { IdTurno = id }, token);
        }
    }
}
