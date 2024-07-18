using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Application.Services.Queries.EleccionIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("eleccionidioma")]
    [ApiController]
    public class EleccionIdiomaController : CustomControllerBase
    {
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Inscripcion>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Idioma>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modulo>))]
        public async Task<ActionResult<EleccionIdiomaDTO>> CreateEleccionIdioma(CreateEleccionIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<EleccionIdioma>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Inscripcion>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Idioma>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modulo>))]

        public async Task<ActionResult<EleccionIdiomaDTO>> UpdateEleccionIdioma(Guid id, UpdateEleccionIdioma data, CancellationToken cancellationToken)
        {
            data.IdEleccionIdioma = id;
            return await Mediator.Send(data, cancellationToken);
        }

        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<EleccionIdioma>))]
        public async Task<IActionResult> DeleteEleccionIdioma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteEleccionIdioma { IdEleccionIdioma = id }, token);
        }

        [HttpGet()]
        public async Task<ActionResult<List<EleccionIdiomaDTO>>> GetAllEleccionIdioma(CancellationToken token)
        {
            var eleccionidiomas = await Mediator.Send(new GetAllEleccionIdioma(), token);  // Utiliza la propiedad Mediator
            return Ok(eleccionidiomas);
        }

        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<EleccionIdioma>))]
        public async Task<ActionResult<EleccionIdiomaDTO>> GetOneEleccionIdiomaId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetEleccionIdiomaId { IdEleccionIdioma = id }, cancellationToken);
        }
    }
}
