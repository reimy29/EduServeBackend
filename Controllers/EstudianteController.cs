using ClosedXML.Excel;
using EduServer_Plataform.Application.Handlers.Command.estudiante;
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

        [Authorize(Roles = "ADM, SADM")]
        [HttpPost]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Persona>))]

        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<TipoAdmision>))]
        public async Task<ActionResult<EstudianteDTO>> CrearEstudiante(CreateEstudiante data)
        {
            return await Mediator.Send(data);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<EstudiantePersonaUserResponseDTO>>> GetAllEstudiante()
        {
            return await Mediator.Send(new GetAllEstudiantes());
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Estudiante>))]
        public async Task<ActionResult<EstudiantePersonaUserResponseDTO>> GetOneEstudiante(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetEstudianteId { IdEstudiante = id }, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Estudiante>))]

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
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("idprograma/{idPrograma}")]
        public async Task<ActionResult<List<EstudianteDTO>>> GetEstudiantesByPrograma(Guid idPrograma, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllEstudiantesByPrograma { IdPrograma = idPrograma }, cancellationToken);

        }
        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("tipoadmision/{idTipoAdmision}")]
        public async Task<ActionResult<List<EstudianteDTO>>> GetEstudiantesByTipoAdmision(Guid idTipoAdmision, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetAllEstudiantesByTipoAdmision { IdTipoAdmision = idTipoAdmision }, cancellationToken);
        }
        [HttpPost("registrar-estudiantes-masivo")]
        public async Task<IActionResult> RegistrarEstudiantesMasivo(IFormFile file)
        {
            var path = Path.Combine(Path.GetTempPath(), file.FileName);
            using (var stream = new FileStream(path, FileMode.Create))
                await file.CopyToAsync(stream);

            var estudiantes = new List<EstudianteExcelDTO>();

            using (var workbook = new XLWorkbook(path))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Saltamos encabezado

                foreach (var row in rows)
                {
                    estudiantes.Add(new EstudianteExcelDTO
                    {
                        Nombre = row.Cell(1).GetValue<string>(),
                        Apellido = row.Cell(2).GetValue<string>(),
                        Ci = row.Cell(3).GetValue<string>(),
                        Correo = row.Cell(4).GetValue<string>(),
                        Celular = row.Cell(5).GetValue<string>(),
                        Sexo = row.Cell(6).GetValue<string>(),
                        AnioAdmision = row.Cell(7).GetValue<DateTime>(),
                        FechaNacimiento = row.Cell(8).GetDateTime(),
                        IdDepartamento = row.Cell(9).GetValue<Guid>(),
                        IdProvincia = row.Cell(10).GetValue<Guid>(),
                        IdTipoAdmision = row.Cell(11).GetValue<Guid>(),
                        OrganizacionSocial = row.Cell(12).GetValue<string>(),
                        Credito = row.Cell(13).GetValue<int?>()
                    });
                }
            }

            var resultado = await Mediator.Send(new RegistrarEstudiantesMasivosCommand(estudiantes));
            return Ok(new { Registrados = resultado.Count });
        }

    }
}
