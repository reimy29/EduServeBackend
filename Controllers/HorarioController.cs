using EduServer_Plataform.Application.Services.Command.Horario;
using EduServer_Plataform.Application.Services.Queries.Horario;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("horario")]
    [ApiController]
    public class HorarioController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Dia>))]
        public async Task<ActionResult<HorarioDTO>> CreateHorario(CreateHorario data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Horario>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Dia>))]
        public async Task<ActionResult<HorarioDTO>> UpdateHorario(Guid id, UpdateHorario data, CancellationToken cancellationToken)
        {
            data.IdHorario = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Horario>))]
        public async Task<IActionResult> DeleteHorario(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteHorario { IdHorario = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<List<HorarioDTO>>> GetAllHorario(CancellationToken token)
        {
            var horarios = await Mediator.Send(new GetAllHorario(), token);  // Utiliza la propiedad Mediator
            return Ok(horarios);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Horario>))]
        public async Task<ActionResult<HorarioDTO>> GetOneHorarioId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetHorarioId { IdHorario = id }, cancellationToken);
        }
    }
}
