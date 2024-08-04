using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Application.Services.Command.DocenteIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("docenteidioma")]
    [ApiController]
    public class DocenteIdiomaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Docente>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Idioma>))]
        public async Task<ActionResult<DocenteIdiomaDTO>> CreateDocenteIdioma(CreateDocenteIdioma data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<DocenteIdioma>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Docente>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Idioma>))]
        public async Task<ActionResult<DocenteIdiomaDTO>> UpdateDocenteIdioma(Guid id, UpdateDocenteIdioma data, CancellationToken cancellationToken)
        {
            data.IdDocenteIdioma = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<DocenteIdioma>))]
        public async Task<IActionResult> DeleteDocenteIdioma(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteDocenteIdioma { IdDocenteIdioma = id }, token);
        }
    }
}
