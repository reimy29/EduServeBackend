using EduServer_Plataform.Application.Handlers.Queries.modulo;
using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Application.Services.Queries.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("persona")]
    [ApiController]
    public class PersonaController : CustomControllerBase
    {
      //  [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Departamento>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Provincia>))]
        public async Task<ActionResult<PersonaUserResponseDTO>> CreatePersona(CreatePersona data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpGet()]
        public async Task<ActionResult<IEnumerable<PersonaDTO>>> GetAllPersona()
        {
            return await Mediator.Send(new GetAllPersona());
        }


        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Persona>))]
        public async Task<ActionResult<PersonaDTO>> GetOnePersona(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetPersonaId { IdPersona = id }, cancellationToken);
        }

        //[Authorize(Roles = "ADM,SECT")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Persona>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Departamento>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Provincia>))]
        public async Task<ActionResult<PersonaDTO>> UpdatePersona(Guid id, UpdatePersona data, CancellationToken token)
        {
            data.IdPersona = id;
            return await Mediator.Send(data, token);
        }


       // [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Persona>))]
        public async Task<IActionResult> DeletePersona(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeletePersona { IdPersona = id }, token);
        }
    }
}
