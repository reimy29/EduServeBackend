using EduServer_Plataform.Application.Services.Command.MateriaActividad;
using EduServer_Plataform.Application.Services.Queries.Actividad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("register-activity")]
    [ApiController]
    public class RegistroActividadController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,SECT,DOC")]
        [HttpGet()]
        public async Task<ActionResult<List<object>>> GetRegisterActivity(Guid matterId)
        {
            return await Mediator.Send(new GetActividadMateria { IdMateria = matterId });
        }

        [Authorize(Roles = "ADM,DOC")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreateRegisterActivity(CreateRegistroActividad data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT,DOC")]
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateRegisterActivity(UpdateRegistroActividad data)
        {
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT,DOC")]
        [HttpDelete("{idRegisterActivity}")]
        public async Task<ActionResult<int>> DeleteRegisterActivity(Guid idRegisterActivity)
        {
            return await Mediator.Send(new DeleteRegistroActividad { IdRegistroActividad = idRegisterActivity });
        }
    }
}
