using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro;
using EduServer_Plataform.Infrastructure.Helpers;

namespace EduServer_Plataform.Controllers
{
    [Route("registro")]
    [ApiController]
    public class RegistroController : CustomControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IRegistro _registroRepository;

        public RegistroController(IMediator mediator, IRegistro registroRepository)
        {
            _mediator = mediator;
            _registroRepository = registroRepository;
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Grupo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Estudiante>))]
        public async Task<ActionResult<RegistroDTO>> CreateRegistro(CreateRegistro data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [Authorize(Roles = "ADM, SADM, DOC")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<ActionResult<RegistroDTO>> UpdateRegistro(Guid id, UpdateRegistro data, CancellationToken cancellationToken)
        {
            data.IdRegistro = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("congelado/{idRegistro}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<ActionResult> UpdateRegistroCongelado(Guid idRegistro, [FromBody] UpdateRegistroCongeladoDTO data, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new UpdateRegistroCongelado
            {
                IdRegistro = idRegistro,
                EstaCongelado = data.EstaCongelado,
                TipoCongelacion = data.TipoCongelacion
            }, cancellationToken);

            return result ? NoContent() : BadRequest("No se pudo actualizar.");
        }
        /*[Authorize(Roles = "ADM, SADM")]
        [HttpPut("congelado/{idRegistro}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<ActionResult> UpdateRegistroCongelado(Guid idRegistro, [FromBody] UpdateRegistroCongeladoDTO data, CancellationToken cancellationToken) // <- Token corregido
         {
            var result = await _mediator.Send(new UpdateRegistroCongelado
               {
                    IdRegistro = idRegistro,
                    EstaCongelado = data.EstaCongelado, // <- Propiedad corregida
                    TipoCongelacion = data.TipoCongelacion.ToString(),
               }, cancellationToken);

               if (!result)
               {
                   return BadRequest(new { mensaje = "No se pudo actualizar el estado de congelación." });
               }

               return NoContent();
         }*/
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
        [HttpGet("idestudiante/{idEstudiante}/ididioma/{idIdioma}/estado/{estado}")]
        public async Task<ActionResult<List<RegistroDTO>>> GetAllRegistrosByFilters(Guid idEstudiante, Guid idIdioma, RegistroEstado estado, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllRegistrosByEstudiante { IdEstudiante = idEstudiante, IdIdioma = idIdioma, Estado = estado}, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("iddocente/{idDocente}/ididioma/{idIdioma}/idgrupo/{idGrupo}/estado/{estado}")]
        public async Task<ActionResult<List<RegistroDTO>>> GetAllRegistrosByDocente(Guid idDocente, Guid idIdioma, Guid idGrupo, RegistroEstado estado, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllRegistrosByDocente { IdDocente = idDocente, IdIdioma = idIdioma,  IdGrupo = idGrupo, Estado = estado }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("EstadosAllPorMes")]
        public async Task<IActionResult> ObtenerEstadosPorMes(int mes, int anio)
        {
            try
            {
                var registros = await _registroRepository.ObtenerEstadosPorMes(mes, anio);
                return Ok(registros); // Devuelve la lista de registros filtrados
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los registros", error = e.Message });
            }
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("EstadosUnicos")]
        public async Task<IActionResult> ObtenerRegistrosPorEstado(string estado, int mes, int anio)
        {
            try
            {
                // Intenta convertir el texto a un valor del enum
                if (!Enum.TryParse<RegistroEstado>(estado, true, out var estadoEnum))
                {
                    return BadRequest(new { mensaje = $"El estado '{estado}' no es válido." });
                }

                // Llama al repositorio con el enum convertido
                var registros = await _registroRepository.ObtenerRegistrosPorEstado(estadoEnum, mes, anio);

                return Ok(registros); // Devuelve la lista de registros filtrados
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los registros", error = e.Message });
            }
        }

    }
}
