using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Application.Services.Queries.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("persona")]
    [ApiController]
    public class PersonaController : CustomControllerBase
    {
        private readonly IPersona _repo;
        public PersonaController (IPersona repo)
        {
            _repo = repo;
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Departamento>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Provincia>))]
        public async Task<ActionResult<PersonaUserResponseDTO>> CreatePersona(CreatePersona data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM, DOC, EST")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<PersonaDTO>>> GetAllPersona()
        {
            return await Mediator.Send(new GetAllPersona());
        }
        [Authorize(Roles = "ADM, SADM, DOC, EST")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Persona>))]
        public async Task<ActionResult<PersonaDTO>> GetOnePersona(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetPersonaId { IdPersona = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, DOC, EST")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Persona>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Departamento>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Provincia>))]
        public async Task<ActionResult<PersonaDTO>> UpdatePersona(Guid id, UpdatePersona data, CancellationToken token)
        {
            data.IdPersona = id;
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Persona>))]
        public async Task<IActionResult> DeletePersona(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeletePersona { IdPersona = id }, token);
        }

        [Authorize(Roles = "ADM, SADM, DOC, EST")]
        [HttpPut("actualizar-foto-perfil")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ActualizarFotoPerfil([FromForm] UpdateFotoPerfil command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado = await Mediator.Send(command);
            return resultado ? Ok("Imagen actualizada correctamente") : BadRequest("No se pudo actualizar la imagen");
        }
        [Authorize(Roles = "ADM, SADM, DOC, EST")]
        [HttpDelete("eliminar-imagen/{idPersona}")]
        public async Task<IActionResult> EliminarImagen(Guid idPersona)
        {
            var result = await Mediator.Send(new DeleteImagenPerfil(idPersona));
            if (!result) return NotFound("Persona no encontrada o sin imagen.");

            return Ok("Imagen eliminada correctamente.");
        }
        [Authorize(Roles = "ADM, SADM, DOC, EST")]
        [HttpGet("images/perfil/{fileName}")]
        public IActionResult GetImage(string fileName)
        {
            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "perfil", fileName);

            if (!System.IO.File.Exists(imagePath))
                return NotFound();

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            string contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                _ => "application/octet-stream" // por si acaso
            };

            var image = System.IO.File.OpenRead(imagePath);
            return File(image, contentType);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("genero")]
        public async Task<IActionResult> ObtenerEstadisticaGenero()
        {
            var resultado = await _repo.ObtenerEstadisticaGeneroAsync();
            return Ok(resultado);
        }
    }
}
