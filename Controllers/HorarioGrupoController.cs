using EduServer_Plataform.Application.Services.Command.HorarioGrupo;
using EduServer_Plataform.Application.Services.Queries.HorarioGrupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("horariogrupo")]
    [ApiController]
    public class HorarioGrupoController : CustomControllerBase
    {
        //[Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Horario>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Grupo>))]
        public async Task<ActionResult<HorarioGrupoDTO>> CreateHorarioGrupo(CreateHorarioGrupo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<HorarioGrupo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Horario>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Grupo>))]
        public async Task<ActionResult<HorarioGrupoDTO>> UpdateHorarioGrupo(Guid id, UpdateHorarioGrupo data, CancellationToken cancellationToken)
        {
            data.IdHorarioGrupo = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<HorarioGrupo>))]
        public async Task<IActionResult> DeleteHorarioGrupo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteHorarioGrupo { IdHorarioGrupo = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<List<HorarioGrupoDTO>>> GetAllHorarioGrupo(CancellationToken token)
        {
            var horariogrupos = await Mediator.Send(new GetAllHorarioGrupo(), token);  // Utiliza la propiedad Mediator
            return Ok(horariogrupos);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<HorarioGrupo>))]
        public async Task<ActionResult<HorarioGrupoDTO>> GetOneHorarioGrupoId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetHorarioGrupoId { IdHorarioGrupo = id }, cancellationToken);
        }
    }
}
