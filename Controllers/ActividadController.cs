using EduServer_Plataform.Application.Services.Command.Actividad;
using EduServer_Plataform.Application.Services.Queries.Actividad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("activity")]
    [ApiController]
    public class ActividadController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,EST")]
        [HttpGet("search/matter/{matter}/student/{codstudent}")]
        public async Task<ActionResult<List<object>>> GetActivityStudent(Guid matter, string codstudent)
        {
            return await Mediator.Send(new GetActividadMateriaEstudiante { IdMateria = matter, CodEstudiante = codstudent });
        }

        [Authorize(Roles = "ADM,DOC")]
        [HttpGet("search/matter/{matter}/teacher/{codteacher}")]
        public async Task<ActionResult<List<object>>> GetActivityTeacher(Guid matter, string codteacher)
        {
            return await Mediator.Send(new GetActividadMateriaDocente { IdMateria = matter,CodDoc = codteacher });
        }

        [Authorize(Roles = "ADM,DOC")]
        [HttpPost()]
        public async Task<ActionResult<object>> CreateActivity(CreateActividad data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,DOC")]
        [HttpPut]
        public async Task<ActionResult<int>> UpdateActivity(UpdateActividad data)
        {
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,DOC")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteActivity(Guid id)
        {
            return await Mediator.Send(new DeleteActividad { IdActividad = id });
        }
    }
}
