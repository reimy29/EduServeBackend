using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Application.Services.Queries.Modulo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("/module")]
    [ApiController]
    public class ModuloController : CustomControllerBase
    {
        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreateModule(CreateModulo data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT,DOC,EST")]
        [HttpGet("search/year/{year}")]
        public async Task<ActionResult<List<object>>> GetActivityStudent(Guid idModulo)
        {
            return await Mediator.Send(new GetModuloById { IdModulo = idModulo });
        }
    }
}
