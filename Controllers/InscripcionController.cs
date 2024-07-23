using EduServer_Plataform.Application.Services.Command.Inscripcion;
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
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Programa>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Estudiante>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<CursoExtra>))]
        public async Task<ActionResult<InscripcionDTO>> CreateInscripcion(CreateInscripcion data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Inscripcion>))]
        public async Task<ActionResult<InscripcionDTO>> UpdateInscripcion(Guid id, UpdateInscripcion data, CancellationToken cancellationToken)
        {
            data.IdInscripcion = id;
            return await Mediator.Send(data, cancellationToken);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInscripcion(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteInscripcion { IdInscripcion = id }, token);
        }

    }
}
