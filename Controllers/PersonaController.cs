using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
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
        public async Task<ActionResult<PersonaUsuarioResponseDTO>> CreatePersona(CreatePersona data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        //[Authorize(Roles = "ADM,SECT")]
        [HttpPut("{id}")]
        public async Task<ActionResult<int>> UpdatePersona(UpdatePersona data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }


       // [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeletePersona(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeletePersona { IdPersona = id }, token);
        }
    }
}
