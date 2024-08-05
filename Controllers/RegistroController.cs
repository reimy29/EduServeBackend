using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using MediatR;

namespace EduServer_Plataform.Controllers
{
    [Route("registro")]
    [ApiController]
    public class RegistroController : CustomControllerBase
    {
        private readonly IMediator _mediator;

        public RegistroController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Grupo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Estudiante>))]
        public async Task<ActionResult<RegistroDTO>> CreateRegistro(CreateRegistro data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<ActionResult<RegistroDTO>> UpdateRegistro(Guid id, UpdateRegistro data, CancellationToken cancellationToken)
        {
            data.IdRegistro = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<IActionResult> DeleteRegistro(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteRegistro { IdRegistro = id }, token);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<RegistroDTO>>> GetAllRegistro()
        {
            return await Mediator.Send(new GetAllRegistros());
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<ActionResult<RegistroDTO>> GetOneRegistro(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetRegistroId { IdRegistro = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        /*[HttpGet("idgrupo/{idGrupo}ididioma/{idIdioma}idmodulo/{idModulo}iddocente/{idDocente}")]
        public async Task<ActionResult<List<RegistroDTO>>> GetAllRegistrosByFilters(Guid idGrupo, Guid idIdioma, Guid idModulo, Guid idDocente, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllRegistrosByFilters { IdGrupo = idGrupo, IdIdioma = idIdioma, IdModulo = idModulo, IdDocente = idDocente }, cancellationToken);
        }*/
        [HttpGet("idestudiante/{idEstudiante}/ididioma/{idIdioma}/estado/{estado}")]
        public async Task<ActionResult<List<RegistroDTO>>> GetAllRegistrosByFilters(Guid idEstudiante, Guid idIdioma, RegistroEstado estado, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllRegistrosByEstudiante { IdEstudiante = idEstudiante, IdIdioma = idIdioma, Estado = estado}, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("iddocente/{idDocente}/ididioma/{idIdioma}/estado/{estado}")]
        public async Task<ActionResult<List<RegistroDTO>>> GetAllRegistrosByDocente(Guid idDocente, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllRegistrosByDocente { IdDocente = idDocente }, cancellationToken);
        }
    }
}
