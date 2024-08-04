using EduServer_Plataform.Application.Services.Command.Unidad;
using EduServer_Plataform.Application.Services.Queries.Unidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("unidad")]
    [ApiController]
    public class UnidadController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modulo>))]
        public async Task<ActionResult<UnidadDTO>> CreateUnidad([FromForm] CreateUnidad data, [FromForm] IFormFile? file, CancellationToken token)
        {
            if (file != null && file.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await file.CopyToAsync(ms, token);
                    data.Documento = ms.ToArray();
                }
                data.NombreDocumento = file.FileName;
            }

            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Unidad>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Modulo>))]
        public async Task<ActionResult<UnidadDTO>> UpdateUnidad(Guid id, [FromForm] UpdateUnidad data, [FromForm] IFormFile? file, CancellationToken cancellationToken)
        {
            data.IdUnidad = id;
            if (file != null && file.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await file.CopyToAsync(ms, cancellationToken);
                    data.Documento = ms.ToArray();
                }
                data.NombreDocumento = file.FileName;
            }

            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Unidad>))]
        public async Task<IActionResult> DeleteUnidad(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteUnidad { IdUnidad = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<List<UnidadDTO>>> GetAllUnidad(CancellationToken token)
        {
            var unidades = await Mediator.Send(new GetAllUnidad(), token);
            return Ok(unidades);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Unidad>))]
        public async Task<ActionResult<UnidadDTO>> GetOneUnidadId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetUnidadId { IdUnidad = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        // Método para descargar archivos
        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadFile(Guid id, CancellationToken token)
        {
            var unidad = await Mediator.Send(new GetUnidadId { IdUnidad = id }, token);
            if (unidad == null || unidad.Documento == null)
                return NotFound("File not found.");

            var fileName = unidad.NombreDocumento ?? $"documento_{id}.pdf"; // Usa el nombre del documento si está disponible, de lo contrario usa un nombre por defecto
            return File(unidad.Documento, "application/pdf", fileName);
        }
    }
}
