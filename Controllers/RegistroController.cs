using EduServer_Plataform.Application.Services.Command.EstudianteMateria;
using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Application.Services.Queries.Calificacion;
using EduServer_Plataform.Application.Services.Queries.Registro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("student-matter")]
    [ApiController]
    public class RegistroController : CustomControllerBase
    {
        [Authorize(Roles = "ADM,EST")]
        [HttpGet("search/student/{student}")]
        public async Task<ActionResult<List<object>>> GetRegister(string student)
        {
            return await Mediator.Send(new GetRegistro { IdEstudiante = student });
        }

        /*[Authorize(Roles = "ADM,DOC,EST")]
        [HttpGet("search/matter/{idMatter}")]
        public async Task<ActionResult<List<object>>> GetRegisterStudent(Guid idIdioma)
        {
            return await Mediator.Send(new GetRegistroEstudiante { idIdioma = idIdioma });
        }*/

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreateRegister(CreateRegistro data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateRegister(UpdateRegistro data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete()]
        public async Task<ActionResult<int>> DeleteRegister( Guid idregister)
        {
            return await Mediator.Send(new DeleteRegistro { IdRegistro = idregister });
        }
    }
}
