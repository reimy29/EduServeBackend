using EduServer_Plataform.Application.Services.Command.Inscripcion;
using EduServer_Plataform.Application.Services.Queries.Inscripcion;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("inscripcion")]
    [ApiController]

    public class InscripcionController : CustomControllerBase
    {
        //[Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Estudiante>))]
        public async Task<ActionResult<InscripcionDTO>> CreateInscripcion(CreateInscripcion data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Inscripcion>))]
        public async Task<ActionResult<InscripcionDTO>> UpdateInscripcion(Guid id, UpdateInscripcion data, CancellationToken cancellationToken)
        {
            data.IdInscripcion = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInscripcion(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteInscripcion { IdInscripcion = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Inscripcion>))]
        public async Task<ActionResult<InscripcionDTO>> GetOneInscripcion(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetInscripcionId { IdInscripcion = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<InscripcionDTO>>> GetAllInscripcion()
        {
            return await Mediator.Send(new GetAllInscripcion());
        }
    }
}
