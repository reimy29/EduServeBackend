using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Application.Services.Queries;
using EduServer_Plataform.Application.Services.Queries.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("program")]
    [ApiController]
    public class ProgramaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreatePrograms(List<ProgramaModel> data)
        {
            return await Mediator.Send(new CreatePrograma { listPrograma = data });
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> Pagination(PaginationGeneric data)
        {
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpPut()]
        public async Task<ActionResult<int>> UpdatePrograms(UpdatePrograma data)
        {
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeletePrograms(Guid id)
        {
            return await Mediator.Send(new DeletePrograma { IdPrograma = id });
        }
    }
}
