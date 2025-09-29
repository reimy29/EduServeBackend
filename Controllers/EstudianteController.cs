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
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                Console.WriteLine($"📊 Total filas en Excel: {worksheet.RangeUsed().RowsUsed().Count() - 1}");

                int rowNumber = 2;
                foreach (var row in rows)
                {
                    Console.WriteLine($"\n🔍 PROCESANDO FILA {rowNumber}:");

                    DateTime? GetNullableDateTime(int cellNumber)
                    {
                        var cell = row.Cell(cellNumber);
                        var value = cell.GetValue<string>();
                        Console.WriteLine($"   Celda {cellNumber}: '{value}'");
                        if (cell.IsEmpty() || string.IsNullOrWhiteSpace(value))
                            return null;
                        try { return cell.GetDateTime(); } catch { return null; }
                    }

                    string GetNullableString(int cellNumber)
                    {
                        var cell = row.Cell(cellNumber);
                        var value = cell.GetValue<string>();
                        Console.WriteLine($"   Celda {cellNumber}: '{value}'");
                        if (cell.IsEmpty() || string.IsNullOrWhiteSpace(value))
                            return null;
                        return value.Trim();
                    }

                    int? GetNullableInt(int cellNumber)
                    {
                        var cell = row.Cell(cellNumber);
                        var value = cell.GetValue<string>();
                        Console.WriteLine($"   Celda {cellNumber}: '{value}'");

                        if (cell.IsEmpty() || string.IsNullOrWhiteSpace(value))
                            return null;

                        if (int.TryParse(value, out int result))
                            return result;

                        Console.WriteLine($"   ⚠️ Valor no numérico: '{value}', usando null");
                        return null;
                    }

                    // ✅ CORREGIDO: COLUMNAS EN POSICIONES CORRECTAS
                    var estudiante = new EstudianteExcelDTO
                    {
                        Nombre = row.Cell(1).GetValue<string>().Trim(),
                        Apellido = row.Cell(2).GetValue<string>().Trim(),
                        Ci = GetNullableString(3),
                        Correo = GetNullableString(4),
                        Celular = row.Cell(5).GetValue<string>().Trim(),
                        Sexo = row.Cell(6).GetValue<string>().Trim(),
                        AnioAdmision = GetNullableDateTime(7),
                        FechaNacimiento = GetNullableDateTime(8),
                        DepartamentoNombre = row.Cell(9).GetValue<string>().Trim(),
                        ProvinciaNombre = GetNullableString(10),
                        TipoAdmisionNombre = row.Cell(11).GetValue<string>().Trim(),
                        GrupoNombre = row.Cell(12).GetValue<string>().Trim(),
                        OrganizacionSocial = GetNullableString(13),  // ✅ COLUMNA 13
                        Credito = GetNullableInt(14),                // ✅ COLUMNA 14
                        ProgramaNombre = row.Cell(15).GetValue<string>().Trim(),  // ✅ COLUMNA 15
                        IdiomaNombre = row.Cell(16).GetValue<string>().Trim(),    // ✅ COLUMNA 16
                        ModuloNombre = row.Cell(17).GetValue<string>().Trim()     // ✅ COLUMNA 17
                    };

                    Console.WriteLine($"   👤 ESTUDIANTE CREADO: {estudiante.Nombre} {estudiante.Apellido}");
                    Console.WriteLine($"   📧 Correo: {estudiante.Correo}");
                    Console.WriteLine($"   🏷️ Programa: {estudiante.ProgramaNombre}");
                    Console.WriteLine($"   🌐 Idioma: {estudiante.IdiomaNombre}");
                    Console.WriteLine($"   📚 Módulo: {estudiante.ModuloNombre}");
                    Console.WriteLine($"   💰 Crédito: {estudiante.Credito}");

                    estudiantes.Add(estudiante);
                    rowNumber++;
                }
            }

            Console.WriteLine($"\n📁 TOTAL ESTUDIANTES LEÍDOS: {estudiantes.Count}");

            var resultado = await Mediator.Send(new RegistrarEstudiantesMasivosCommand(estudiantes));

            return Ok(new
            {
                Registrados = resultado.Count,
                Mensaje = $"Proceso completado. {resultado.Count} estudiantes registrados exitosamente."
            });
        }

        /*[HttpPost("registrar-estudiantes-masivo")]
        public async Task<IActionResult> RegistrarEstudiantesMasivo(IFormFile file)
        {
            var path = Path.Combine(Path.GetTempPath(), file.FileName);
            using (var stream = new FileStream(path, FileMode.Create))
                await file.CopyToAsync(stream);

            var estudiantes = new List<EstudianteExcelDTO>();

            using (var workbook = new XLWorkbook(path))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                foreach (var row in rows)
                {
                    DateTime? GetNullableDateTime(int cellNumber)
                    {
                        var cell = row.Cell(cellNumber);
                        if (cell.IsEmpty() || string.IsNullOrWhiteSpace(cell.GetValue<string>()))
                            return null;
                        try { return cell.GetDateTime(); } catch { return null; }
                    }

                    string GetNullableString(int cellNumber)
                    {
                        var cell = row.Cell(cellNumber);
                        if (cell.IsEmpty() || string.IsNullOrWhiteSpace(cell.GetValue<string>()))
                            return null;
                        return cell.GetValue<string>().Trim();
                    }

                    estudiantes.Add(new EstudianteExcelDTO
                    {
                        Nombre = row.Cell(1).GetValue<string>().Trim(),
                        Apellido = row.Cell(2).GetValue<string>().Trim(),
                        Ci = GetNullableString(3),
                        Correo = GetNullableString(4),
                        Celular = row.Cell(5).GetValue<string>().Trim(),
                        Sexo = row.Cell(6).GetValue<string>().Trim(),
                        AnioAdmision = GetNullableDateTime(7),
                        FechaNacimiento = GetNullableDateTime(8),
                        DepartamentoNombre = row.Cell(9).GetValue<string>().Trim(),
                        ProvinciaNombre = GetNullableString(10),
                        TipoAdmisionNombre = row.Cell(11).GetValue<string>().Trim(),
                        GrupoNombre = row.Cell(12).GetValue<string>().Trim(),
                        ProgramaNombre = row.Cell(13).GetValue<string>().Trim(),    // ✅ COLUMNA 13
                        IdiomaNombre = row.Cell(14).GetValue<string>().Trim(),      // ✅ COLUMNA 14  
                        ModuloNombre = row.Cell(15).GetValue<string>().Trim(),      // ✅ COLUMNA 15
                        OrganizacionSocial = GetNullableString(16),
                        Credito = row.Cell(17).IsEmpty() ? null : row.Cell(17).GetValue<int?>()
                    });
                }
            }

            // ✅ LOG DEL EXCEL
            Console.WriteLine($"📁 Archivo procesado: {estudiantes.Count} filas leídas");

            var resultado = await Mediator.Send(new RegistrarEstudiantesMasivosCommand(estudiantes));
            return Ok(new
            {
                Registrados = resultado.Count,
                Mensaje = $"Proceso completado. {resultado.Count} estudiantes registrados exitosamente."
            })
        }*/
    }
}
