using EduServer_Plataform.Application.Services.Command.DocenteMateria;
using EduServer_Plataform.Application.Services.Queries.DocenteMateria;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("teacher-matter")]
    [ApiController]
    public class DocenteMateriaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM,SECT,DOC")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> Pagination(PaginacionDocenteMateria data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost]
        public async Task<ActionResult<int>> CreateTeacherMatter(CreateDocenteMateria data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut("{cod}")]
        public async Task<ActionResult<int>> UpdateTeacherMatter(Guid cod, UpdateDocenteMateria data)
        {
            data.IdDocenteMateria = cod;
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{cod}")]
        public async Task<ActionResult<int>> DeleteTeacherMatter(Guid cod)
        {
            return await Mediator.Send(new DeleteDocenteMateria { IdDocenteMateria = cod });
        }
    }
}
