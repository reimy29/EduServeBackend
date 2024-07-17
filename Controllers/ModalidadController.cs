using EduServer_Plataform.Application.Services.Command.Modalidad;
using EduServer_Plataform.Application.Services.Queries.Modalidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("modalidad")]
    [ApiController]
    public class ModalidadController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<ModalidadDTO>> CreateModalidad(CreateModalidad data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Modalidad>))]
        public async Task<ActionResult<ModalidadDTO>> UpdateModalidad(Guid id, UpdateModalidad data, CancellationToken cancellationToken)
        {
            data.IdModalidad = id;
            return await Mediator.Send(data, cancellationToken);
        }

        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Modalidad>))]
        public async Task<IActionResult> DeleteModalidad(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteModalidad { IdModalidad = id }, token);
        }

        [HttpGet()]
        public async Task<ActionResult<List<ModalidadDTO>>> GetAllModalidad(CancellationToken token)
        {
            var modalidades = await Mediator.Send(new GetAllModalidad(), token);  // Utiliza la propiedad Mediator
            return Ok(modalidades);
        }

        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Modalidad>))]
        public async Task<ActionResult<ModalidadDTO>> GetOneModalidadId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetModalidadId { IdModalidad = id }, cancellationToken);
        }
    }
}
