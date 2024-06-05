using EduServer_Plataform.Application.Services.Command.Categoria;
using EduServer_Plataform.Application.Services.Queries.Categoria;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("category")]
    [ApiController]
    public class CategoriaController : CustomControllerBase
    {

        [Authorize(Roles = "ADM,SECT")]
        [HttpGet]
        public async Task<ActionResult<List<object>>> GetCategoria()
        {
            return await Mediator.Send(new GetCategoria());
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreateCategoria(CreateCategoria data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut("{cod}")]
        public async Task<ActionResult<int>> UpdateCategoria(UpdateCategoria data)
        {
            return await Mediator.Send(data);
        }


        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{cod}")]
        public async Task<ActionResult<int>> DeleteCategoria(Guid id)
        {
            return await Mediator.Send(new DeleteCategoria { idCategoria = id });
        }
    }
}
