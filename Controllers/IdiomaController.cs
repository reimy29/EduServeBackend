using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Collections.Generic;
using Microsoft.AspNet.Identity;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
namespace EduServer_Plataform.Controllers
{
    [Route("idioma")]
    [ApiController]

    public class IdiomaController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<IdiomaDTO>> CreateIdioma(CreateIdioma data, CancellationToken token)
        {         
            return await Mediator.Send(data, token);
        }

        [HttpGet()]
        public async Task<ActionResult<IEnumerable<IdiomaDTO>>> GetAllIdioma()
        {       
            return await Mediator.Send(new GetAllIdiomas());
        }
   
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Idioma>))]
        public async Task<ActionResult<IdiomaDTO>> GetOneIdioma(Guid id, CancellationToken cancellationToken)
        {          
            return await Mediator.Send(new GetIdiomaId { IdIdioma = id }, cancellationToken);
        }

        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Idioma>))]
        public async Task<ActionResult<IdiomaDTO>> UpdateIdioma(Guid id, UpdateIdioma data, CancellationToken cancellationToken)
        {   
            data.IdIdioma = id;
            return await Mediator.Send(data, cancellationToken);
        }     

        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Idioma>))]
        public async Task<IActionResult> DeleteIdioma(Guid id, CancellationToken cancellationToken)
        {   
            //devuelve noContent con codigo 204
            return await Mediator.Send(new DeleteIdioma { IdIdioma = id }, cancellationToken);
        }
    }
}
