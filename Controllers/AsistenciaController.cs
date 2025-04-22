using EduServer_Plataform.Application.Services.Command.Asistencia;
using EduServer_Plataform.Application.Services.Queries.Asistencia;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("asistencia")]
    [ApiController]
    public class AsistenciaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<TipoAsistencia>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Registro>))]
        public async Task<ActionResult<AsistenciaDTO>> CreateAsistencia(CreateAsistencia data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Asistencia>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<TipoAsistencia>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Registro>))]
        public async Task<ActionResult<AsistenciaDTO>> UpdateAsistencia(Guid id, UpdateAsistencia data, CancellationToken cancellationToken)
        {
            data.IdAsistencia = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Asistencia>))]
        public async Task<IActionResult> DeleteAsistencia(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteAsistencia { IdAsistencia = id }, token);
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpGet()]
        public async Task<ActionResult<List<AsistenciaDTO>>> GetAllAsistencia(CancellationToken token)
        {
            var asistencias = await Mediator.Send(new GetAllAsistencia(), token);  // Utiliza la propiedad Mediator
            return Ok(asistencias);
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Asistencia>))]
        public async Task<ActionResult<AsistenciaDTO>> GetOneAsistenciaId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAsistenciaId { IdAsistencia = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("/asistencia/iddocente/{idDocente}/ididioma/{idIdioma}/idgrupo/{idGrupo}/estado/{estado}")]
        public async Task<ActionResult<List<AsistenciaDTO>>> GetAsistenciaByIdiomaDocente(Guid idDocente, Guid idIdioma, Guid idGrupo, RegistroEstado estado, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAsistenciaByIdiomaDoc { IdDocente = idDocente, IdIdioma = idIdioma, IdGrupo = idGrupo, Estado = estado }, cancellationToken);
        }
    }
}
