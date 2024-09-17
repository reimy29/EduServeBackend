using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("idioma")]
    [ApiController]

    public class IdiomaController : CustomControllerBase
    {
        //[Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        public async Task<ActionResult<IdiomaDTO>> CreateIdioma(CreateIdioma data, CancellationToken token)
        {         
            return await Mediator.Send(data, token);
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<IdiomaDTO>>> GetAllIdioma()
        {       
            return await Mediator.Send(new GetAllIdiomas());
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Idioma>))]
        public async Task<ActionResult<IdiomaDTO>> GetOneIdioma(Guid id, CancellationToken cancellationToken)
        {          
            return await Mediator.Send(new GetIdiomaId { IdIdioma = id }, cancellationToken);
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Idioma>))]
        public async Task<ActionResult<IdiomaDTO>> UpdateIdioma(Guid id, UpdateIdioma data, CancellationToken cancellationToken)
        {   
            data.IdIdioma = id;
            return await Mediator.Send(data, cancellationToken);
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Idioma>))]
        public async Task<IActionResult> DeleteIdioma(Guid id, CancellationToken cancellationToken)
        {   
            //devuelve noContent con codigo 204
            return await Mediator.Send(new DeleteIdioma { IdIdioma = id }, cancellationToken);
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("idnivel/{idNivel}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Idioma>))]
        public async Task<ActionResult<IEnumerable<IdiomaDTO>>> GetAllIdiomasByIdnivel(Guid idNivel, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllIdiomasByIdNivel { IdNivel = idNivel }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpGet("iddocente/{idDocente}")]
        public async Task<ActionResult<List<IdiomaDTO>>> GetIdiomasByDocente(Guid idDocente, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllIdiomasByDocenteId { IdDocente = idDocente }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet("idestudiante/{idEstudiante}")]
        public async Task<ActionResult<List<IdiomaDTO>>> GetIdiomasByEstudiante(Guid idEstudiante, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllIdiomasByEstudianteId { IdEstudiante = idEstudiante }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("ididioma/{idIdioma}/niveles")]
        public async Task<ActionResult<List<NivelDTO>>> GetNivelesByIdioma(Guid idIdioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetNivelesByIdioma { IdIdioma = idIdioma }, cancellationToken);
        }

    }
}
