using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Application.Services.Queries.AsistenciaEstudiante;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("asistence-student")]
    [ApiController]
    public class AsistenciaEstudianteController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,EST")]
        [HttpGet("search/matter/{matterId}/teacher/{codteacher}")]
        public async Task<ActionResult<List<object>>> GetAsistenceStudent(Guid matterId,string codteacher)
        {
            return await Mediator.Send(new GetAsistenciaEstudiante { IdMateria = matterId, CodDocente = codteacher });
        }

        [Authorize(Roles = "ADM,SECT,DOC")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreateAsistence(CreateAsistencia data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT,DOC")]
        [HttpPut("{cod}")]
        public async Task<ActionResult<int>> UpdateAsistence(UpdateAsistencia data)
        {
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{cod}")]
        public async Task<ActionResult<int>> DeleteAsistence(Guid id)
        {
            return await Mediator.Send(new DeleteAsistencia { IdAsistencia = id });
        }
    }
}
