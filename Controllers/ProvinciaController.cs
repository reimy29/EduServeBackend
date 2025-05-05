using EduServer_Plataform.Application.Services.Command.Provincia;
using EduServer_Plataform.Application.Services.Queries.Provincia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("provincia")]
    [ApiController]
    public class ProvinciaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Departamento>))]
        public async Task<ActionResult<ProvinciaDTO>> CreateProvincia (CreateProvincia data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Provincia>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Departamento>))]
        public async Task<ActionResult<ProvinciaDTO>> UpdateProvincia (Guid id, UpdateProvincia data, CancellationToken cancellationToken)
        {
            data.IdProvincia = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Provincia>))]
        public async Task<IActionResult> DeleteProvincia (Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteProvincia { IdProvincia = id }, token);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet()]
        public async Task<ActionResult<List<ProvinciaDTO>>> GetAllProvincia(CancellationToken token)
        {
            var provincias = await Mediator.Send(new GetAllProvincia(), token);  // Utiliza la propiedad Mediator
            return Ok(provincias);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Provincia>))]
        public async Task<ActionResult<ProvinciaDTO>> GetOneProvinciaId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetProvinciaId { IdProvincia = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("iddepartamento/{idDepartamento}")]
        //[ServiceFilter(typeof(ValidarExisteEntidadById<Provincia>))]
        public async Task<ActionResult<List<ProvinciaDTO>>> GetAllProvinciasByDepartamentoId(Guid idDepartamento, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllProvinciasByDepartamentoId { IdDepartamento = idDepartamento }, cancellationToken);
        }
    }
}
