using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Application.Services.Queries.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Mvc;
using EduServer_Plataform.Domain.Models;
using System.Threading;
using EduServer_Plataform.Application.Services.Queries.Idioma;

namespace EduServer_Plataform.Controllers
{
    [Route("pais")]
    [ApiController]
    public class PaisController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<PaisDTO>> CreatePais (CreatePais data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Pais>))]
        public async Task<ActionResult<PaisDTO>> UpdatePais(Guid id, UpdatePais data, CancellationToken cancellationToken)
        {
            data.IdPais = id;
           return await Mediator.Send(data, cancellationToken);
        }
        
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Pais>))]
        public async Task<IActionResult> DeletePais (Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new DeletePais { IdPais = id }, cancellationToken);
        }

        [HttpGet()]
        public async Task<ActionResult<IEnumerable<PaisDTO>>> GetAllPais()
        {
            return await Mediator.Send(new GetAllPais());
        }

        // GET("{id}"): getOnePais
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Pais>))]
        public async Task<ActionResult<PaisDTO>> GetOnePais(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetPaisId { IdPais = id }, cancellationToken);
        }
    }
}
