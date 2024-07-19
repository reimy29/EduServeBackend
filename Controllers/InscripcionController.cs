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

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateInscripcion(UpdateInscripcion data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteInscripcion(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteInscripcion { IdInscripcion = id }, token);
        }

    }
}
