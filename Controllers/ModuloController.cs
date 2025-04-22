using EduServer_Plataform.Application.Handlers.Queries.modulo;
using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("modulo")]
    [ApiController]
    public class ModuloController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Idioma>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Nivel>))]
        public async Task<ActionResult<ModuloDTO>> CreateModulo(CreateModulo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<ModuloDTO>>> GetAllModulo()
        {
            return await Mediator.Send(new GetAllModulos());
        }
        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Modulo>))]
        public async Task<ActionResult<ModuloDTO>> GetOneModulo(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetModuloId { IdModulo = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Modulo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Idioma>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Nivel>))]
        public async Task<ActionResult<ModuloDTO>> UpdateModulo(Guid id, UpdateModulo data, CancellationToken cancellationToken)
        {
            data.IdModulo = id;
            return await Mediator.Send(data, cancellationToken);
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Modulo>))]
        public async Task<IActionResult> DeleteModulo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteModulo { IdModulo = id }, token);
        }
        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet("idnivel/{idNivel}/ididioma/{idIdioma}")]
        //[ServiceFilter(typeof(ValidarExisteEntidadById<Nivel>))]
        //[ServiceFilter(typeof(ValidarExisteEntidadById<Idioma>))]
        public async Task<ActionResult<List<ModuloDTO>>> GetAllModulosByNivelAndIdioma(Guid idNivel, Guid idIdioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllModulosByNivelAndIdioma { IdNivel = idNivel, IdIdioma = idIdioma }, cancellationToken);
        }

        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet("ididioma/{idIdioma}")]
        public async Task<ActionResult<List<ModuloDTO>>> GetModulosByIdiomaId(Guid idIdioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllModulosByIdiomaId { IdIdioma = idIdioma }, cancellationToken);
        }
        [HttpPost("actualizar-fechas")]
        public async Task<IActionResult> ActualizarFechas()
        {
            var resultado = await Mediator.Send(new ActualizarFechasModuloQuery());
            return Ok(new { mensaje = resultado });
        }
    }
}
