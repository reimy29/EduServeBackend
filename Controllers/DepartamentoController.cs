using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Application.Services.Queries.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("departamento")]
    [ApiController]
    public class DepartamentoController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Pais>))]
        public async Task<ActionResult<DepartamentoDTO>> CreateDepartamento (CreateDepartamento data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM, , DOC")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Departamento>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Pais>))]
        public async Task<ActionResult<DepartamentoDTO>> UpdateDepartamento (Guid id, UpdateDepartamento data, CancellationToken cancellationToken)
        {
            data.IdDepartamento = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Departamento>))]
        public async Task<IActionResult> DeleteDepartamento (Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteDepartamento { IdDepartamento = id }, token);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet()]
        public async Task<ActionResult<List<DepartamentoDTO>>> GetAllDepartamento(CancellationToken token)
        {
            var departamentos = await Mediator.Send(new GetAllDepartamento(), token);  // Utiliza la propiedad Mediator
            return Ok(departamentos);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Departamento>))]
        public async Task<ActionResult<DepartamentoDTO>> GetOneDepartamentoId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetDepartamentoId { IdDepartamento = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("idpais/{idPais}")]
        //[ServiceFilter(typeof(ValidarExisteEntidadById<Departamento>))]
        public async Task<ActionResult<List<DepartamentoDTO>>> GetAllDepartamentoIdPais(Guid idpais, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllDepartamentoIdPais { IdPais = idpais }, cancellationToken);
        }
    }
}
