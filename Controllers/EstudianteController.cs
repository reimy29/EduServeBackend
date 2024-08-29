using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Application.Services.Queries.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("estudiante")]
    [ApiController]
    public class EstudianteController : CustomControllerBase
    {

        [Authorize(Roles = "ADM, SADM")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> Paginacion(PaginacionEstudiante data)
        {
            return await Mediator.Send(data);
        }

        //[Authorize(Roles = "ADM, SADM")]
        [HttpPost]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Persona>))]
        //[ServiceFilter(typeof(ValidarExisteEntidadByBodyId<OrganizacionSocial>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<TipoAdmision>))]
        public async Task<ActionResult<EstudianteDTO>> CrearEstudiante(CreateEstudiante data)
        {
            return await Mediator.Send(data);
        }
        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<EstudiantePersonaUserResponseDTO>>> GetAllEstudiante()
        {
            return await Mediator.Send(new GetAllEstudiantes());
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Estudiante>))]
        public async Task<ActionResult<EstudiantePersonaUserResponseDTO>> GetOneEstudiante(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetEstudianteId { IdEstudiante = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Estudiante>))]
        //[ServiceFilter(typeof(ValidarExisteEntidadByBodyId<OrganizacionSocial>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<TipoAdmision>))]
        public async Task<ActionResult<EstudianteDTO>> UpdateEstudiante(Guid id, UpdateEstudiante data, CancellationToken cancellationToken)
        {
            data.IdEstudiante = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Estudiante>))]
        public async Task<IActionResult> DeleteEstudiante(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteEstudiante { IdEstudiante = id }, token);
        }
        //[Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("idprograma/{idPrograma}")]
        public async Task<ActionResult<List<EstudianteDTO>>> GetEstudiantesByPrograma(Guid idPrograma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllEstudiantesByPrograma { IdPrograma = idPrograma }, cancellationToken);

        }
        //[Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("tipoadmision/{idTipoAdmision}")]
        public async Task<ActionResult<List<EstudianteDTO>>> GetEstudiantesByTipoAdmision(Guid idTipoAdmision, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllEstudiantesByTipoAdmision { IdTipoAdmision = idTipoAdmision }, cancellationToken);
        }
    }
}
