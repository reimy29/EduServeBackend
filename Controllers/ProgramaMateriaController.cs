using EduServer_Plataform.Application.Services.Command.ProgramaMateria;
using EduServer_Plataform.Application.Services.Queries.Programa;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("programMatter")]
    [ApiController]
    public class ProgramaMateriaController : CustomControllerBase
    {


        [Authorize(Roles = "ADM,SECT")]
        [HttpGet("{idPrograms}/matters")]
        public async Task<ActionResult<List<object>>> GetMatterPrograms(Guid idPrograms)
        {
            return await Mediator.Send(new GetMateriaPrograma { IdPrograma = idPrograms });
        }

        [HttpPost()]
        public async Task<ActionResult<int>> CreateProgramsMatter(List<ProgramaMateriaModel> data)
        {
            return await Mediator.Send(new CreateProgramaMateria { ListProgramaMateria = data });
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateProgramsMatter(UpdateProgramaMateria data)
        {
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{idMateria}")]
        public async Task<ActionResult<int>> DeleteProgramsMatter(Guid idMateria)
        {
            return await Mediator.Send(new DeleteProgramaMateria { IdMateria = idMateria });
        }
    }
}
