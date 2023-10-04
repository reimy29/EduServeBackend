using EduServer_Plataform.Application.Services.Command.EstudianteMateria;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("studentMatter")]
    [ApiController]
    public class EstudianteMateriaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM,SECT")]
        [HttpPost]
        public async Task<ActionResult<int>> RegisterEstudianteMateria(CreateEstudianteMateria data)
        {
            return await Mediator.Send(data);
        }
    }
}
