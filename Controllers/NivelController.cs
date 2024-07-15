using EduServer_Plataform.Application.Services.Command.Nivel;
using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Application.Services.Queries.Nivel;
using EduServer_Plataform.Application.Services.Queries.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("nivel")]
    [ApiController]
        public class NivelController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<NivelDTO>> CreateNivel(CreateNivel data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpGet()]
        public async Task<ActionResult<IEnumerable<NivelDTO>>> GetAllNivel()
        {
            return await Mediator.Send(new GetAllNiveles());
        }

        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Nivel>))]
        public async Task<ActionResult<NivelDTO>> GetOneTurno(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetNivelId { IdNivel = id }, cancellationToken);
        }


        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Nivel>))]
        public async Task<ActionResult<NivelDTO>> UpdateNivel(Guid id, UpdateNivel data, CancellationToken cancellationToken)
        {
            data.IdNivel = id;
            return await Mediator.Send(data, cancellationToken);
        }

        

        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Nivel>))]
        public async Task<IActionResult> DeleteNivel(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteNivel { IdNivel = id }, token);
        }
    }
}
