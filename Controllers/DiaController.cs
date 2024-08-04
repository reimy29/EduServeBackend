using EduServer_Plataform.Application.Services.Command.Dia;
using EduServer_Plataform.Application.Services.Queries.Dia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("dia")]
    [ApiController]
    public class DiaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        public async Task<ActionResult<DiaDTO>> CreateDia(CreateDia data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Dia>))]
        public async Task<ActionResult<DiaDTO>> UpdateDia(Guid id, UpdateDia data, CancellationToken cancellationToken)
        {
            data.IdDia = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Dia>))]
        public async Task<IActionResult> DeleteDia(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteDia { IdDia = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<List<DiaDTO>>> GetAllDia(CancellationToken token)
        {
            var dias = await Mediator.Send(new GetAllDia(), token);  // Utiliza la propiedad Mediator
            return Ok(dias);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Dia>))]
        public async Task<ActionResult<DiaDTO>> GetOneDiaId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetDiaId { IdDia = id }, cancellationToken);
        }
    }
}
