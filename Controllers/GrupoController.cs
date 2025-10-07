using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("grupo")]
    [ApiController]
    public class GrupoController : CustomControllerBase
    {
        private readonly IMediator _mediator;

        public GrupoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Turno>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Docente>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modulo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modalidad>))]
        public async Task<ActionResult<GrupoDTO>> CreateGrupo(CreateGrupo data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Grupo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Turno>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Docente>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modulo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modalidad>))]
        public async Task<ActionResult<GrupoDTO>> UpdateGrupo(Guid id, UpdateGrupo data, CancellationToken cancellationToken)
        {
            data.IdGrupo = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Grupo>))]
        public async Task<IActionResult> DeleteGrupo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteGrupo { IdGrupo = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<List<GrupoDTO>>> GetAllGrupo(CancellationToken token)
        {
            return await Mediator.Send(new GetAllGrupo());
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Grupo>))]
        public async Task<ActionResult<GrupoDTO>> GetOneGrupoId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGrupoId { IdGrupo = id }, cancellationToken);
        }

        [HttpGet("idnivel/{idNivel}/idmodulo/{idModulo}/ididioma/{idIdioma}/idturno/{idTurno}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetAllGruposByEstudiante(Guid idNivel, Guid idModulo, Guid idIdioma, Guid idTurno, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllGruposByNivelModuloIdioma { IdNivel = idNivel, IdModulo = idModulo, IdIdioma = idIdioma, IdTurno = idTurno }, cancellationToken);
        }
        [HttpGet("iddocente/{iddocente}/ididioma/{ididioma}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetGruposByDocente(Guid iddocente, Guid ididioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGruposByDocente { IdDocente = iddocente, IdIdioma = ididioma }, cancellationToken);
        }
        [HttpGet("ididioma/{ididioma}/idmodulo/{idmodulo}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetGruposByIdiomaAndModulo(Guid ididioma, Guid idmodulo, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGrupoByIdiomaModulo { IdIdioma = ididioma, IdModulo = idmodulo }, cancellationToken);
        }

        [HttpGet("ididioma/{ididioma}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetGruposByIdioma(Guid ididioma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetGruposByIdioma { IdIdioma = ididioma }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("docente/{idDocente}")]
        public async Task<ActionResult<List<GrupoDTO>>> GetAllGruposByDocente(Guid idDocente, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllGruposByDocente { IdDocente = idDocente }, cancellationToken);
        }


        // 📌 **Aquí agregamos el nuevo endpoint para unir grupos**
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost("unir")]
        public async Task<IActionResult> UnirGrupos([FromBody] UnirGrupo request)
        {
            var resultado = await _mediator.Send(request);
            if (resultado)
                return Ok(new { message = "Grupos unidos exitosamente." });

            return BadRequest(new { message = "Error al unir los grupos." });
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpGet("descargar-notas/{idGrupo}")]
        public async Task<IActionResult> DescargarNotas(Guid idGrupo)
        {
            var excelData = await _mediator.Send(new GetNotasGrupoExportQuery(idGrupo));
            var fileName = $"Notas_Grupo_{idGrupo}.xlsx";
            return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpGet("exportar-asistencia/{idGrupo}")]
        public async Task<IActionResult> ExportarAsistencia(Guid idGrupo)
        {
            var query = new GetAsistenciaGrupoExportQuery { IdGrupo = idGrupo };
            var excel = await _mediator.Send(query);

            return File(excel,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Asistencia_{DateTime.Now:yyyyMMdd}.xlsx");
        }
        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpGet("grupo/{idGrupo}/exportar-estudiantes")]
        public async Task<IActionResult> ExportarEstudiantesGrupo(Guid idGrupo)
        {
            var result = await _mediator.Send(new GetGrupoUserNameExportADM(idGrupo));

            return File(result, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EstudiantesGrupo.xlsx");
        }

    }
}
