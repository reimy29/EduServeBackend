using EduServer_Plataform.Application.Interfaces;
using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Application.Services.Command.Inscripcion;
using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class RegistrarEstudiantesMasivosHandler : IRequestHandler<RegistrarEstudiantesMasivosCommand, List<EstudianteDTO>>
    {
        private readonly IMediator _mediator;
        private readonly ILookupService _lookupService;
        private readonly eduserverContext _context;

        public RegistrarEstudiantesMasivosHandler(IMediator mediator, ILookupService lookupService, eduserverContext context)
        {
            _mediator = mediator;
            _lookupService = lookupService;
            _context = context;
        }

        public async Task<List<EstudianteDTO>> Handle(RegistrarEstudiantesMasivosCommand request, CancellationToken cancellationToken)
        {
            Console.WriteLine($"🔍 INICIANDO PROCESO MASIVO - Total estudiantes recibidos: {request.Estudiantes?.Count ?? 0}");

            // LOG DETALLADO DE LO QUE LLEGA
            for (int i = 0; i < request.Estudiantes.Count; i++)
            {
                var est = request.Estudiantes[i];
                Console.WriteLine($"📋 Fila {i + 1}: {est.Nombre} {est.Apellido} | Celular: {est.Celular} | Grupo: {est.GrupoNombre}");
            }

            var resultado = new List<EstudianteDTO>();

            // ✅ 1. VALIDAR QUE HAY ESTUDIANTES
            if (request.Estudiantes == null || !request.Estudiantes.Any())
            {
                throw new Exception("No hay estudiantes para registrar");
            }

            // ✅ 2. ELIMINAR DUPLICADOS DEL EXCEL
            var estudiantesUnicos = request.Estudiantes
                .GroupBy(e => new {
                    Nombre = e.Nombre?.Trim().ToLower(),
                    Apellido = e.Apellido?.Trim().ToLower(),
                    Celular = e.Celular?.Trim()
                })
                .Select(g => g.First())
                .ToList();

            // ✅ 3. LOG PARA DEBUG
            Console.WriteLine($"📊 Registros en Excel: {request.Estudiantes.Count}");
            Console.WriteLine($"📊 Registros únicos después de eliminar duplicados: {estudiantesUnicos.Count}");

            if (estudiantesUnicos.Count != request.Estudiantes.Count)
            {
                var duplicados = request.Estudiantes.Count - estudiantesUnicos.Count;
                throw new Exception($"Se encontraron {duplicados} registros duplicados en el Excel. Por favor, revise el archivo.");
            }

            // ✅ 4. VALIDAR GRUPO
            var grupoId = await _lookupService.GetGrupoIdByNameAsync(
                estudiantesUnicos.First().GrupoNombre, cancellationToken);

            // ❌ 5. ELIMINAR TRANSACCIÓN GLOBAL - CAUSA CONFLICTO CON HANDLERS INTERNOS
            // await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                foreach (var excelDto in estudiantesUnicos)
                {
                    Console.WriteLine($"👤 Procesando: {excelDto.Nombre} {excelDto.Apellido} - {excelDto.Celular}");

                    // ✅ 6. VERIFICAR SI LA PERSONA YA EXISTE EN LA BD
                    var personaExistente = await _context.Persona
                        .FirstOrDefaultAsync(p =>
                            p.Nombre.Trim().ToLower() == excelDto.Nombre.Trim().ToLower() &&
                            p.Apellido.Trim().ToLower() == excelDto.Apellido.Trim().ToLower() &&
                            p.Celular.Trim() == excelDto.Celular.Trim(),
                            cancellationToken);

                    if (personaExistente != null)
                    {
                        Console.WriteLine($"⚠️ Saltando duplicado en BD: {excelDto.Nombre} {excelDto.Apellido}");
                        continue; // Saltar esta fila
                    }

                    // ✅ 7. CREAR PERSONA (ESTE HANDLER TIENE SU PROPIA TRANSACCIÓN)
                    var persona = await _mediator.Send(new CreatePersona
                    {
                        Nombre = excelDto.Nombre,
                        Apellido = excelDto.Apellido,
                        Ci = excelDto.Ci,
                        Correo = excelDto.Correo,
                        Celular = excelDto.Celular,
                        Sexo = excelDto.Sexo,
                        AnioAdmision = excelDto.AnioAdmision,
                        FechaNacimiento = excelDto.FechaNacimiento,
                        IdDepartamento = await _lookupService.GetDepartamentoIdByNameAsync(excelDto.DepartamentoNombre, cancellationToken),
                        IdProvincia = await _lookupService.GetProvinciaIdByNameAsync(excelDto.ProvinciaNombre, cancellationToken)
                    }, cancellationToken);

                    // ✅ 8. CREAR ESTUDIANTE (MANEJA SU PROPIA TRANSACCIÓN)
                    var estudiante = await _mediator.Send(new CreateEstudiante
                    {
                        IdPersona = persona.Persona.IdPersona,
                        IdTipoAdmision = await _lookupService.GetTipoAdmisionIdByNameAsync(excelDto.TipoAdmisionNombre, cancellationToken),
                        OrganizacionSocial = excelDto.OrganizacionSocial,
                        Credito = excelDto.Credito
                    }, cancellationToken);

                    // ✅ 9. CREAR INSCRIPCIÓN (MANEJA SU PROPIA TRANSACCIÓN)
                    var inscripcion = await _mediator.Send(new CreateInscripcion
                    {
                        IdEstudiante = estudiante.IdEstudiante,
                        IdPrograma = await _lookupService.GetProgramaIdByNameAsync(excelDto.ProgramaNombre, cancellationToken),
                        IdCursoExtra = null,
                        Descripcion = "Inscripción automática desde Excel"
                    }, cancellationToken);

                    // ✅ 10. CREAR ELECCIÓN DE IDIOMA (MANEJA SU PROPIA TRANSACCIÓN)
                    await _mediator.Send(new CreateEleccionIdioma
                    {
                        IdInscripcion = inscripcion.IdInscripcion,
                        IdIdioma = await _lookupService.GetIdiomaIdByNameAsync(excelDto.IdiomaNombre, cancellationToken),
                        IdModulo = await _lookupService.GetModuloIdByNameAsync(excelDto.ModuloNombre, cancellationToken)
                    }, cancellationToken);

                    // ✅ 11. CREAR REGISTRO EN EL GRUPO (MANEJA SU PROPIA TRANSACCIÓN)
                    await _mediator.Send(new CreateRegistro
                    {
                        IdGrupo = grupoId,
                        IdEstudiante = estudiante.IdEstudiante,
                        FechaRegistro = DateTime.UtcNow,
                        TotalPrecio = 0
                    }, cancellationToken);

                    resultado.Add(estudiante);
                    Console.WriteLine($"✅ Registrado exitosamente: {excelDto.Nombre} {excelDto.Apellido}");
                }

                // ❌ 12. ELIMINAR COMMIT - CADA HANDLER INTERNO HACE SU PROPIO COMMIT
                // await transaction.CommitAsync(cancellationToken);

                Console.WriteLine($"🎉 Proceso completado. Total registrados: {resultado.Count}");

                return resultado;
            }
            catch (Exception ex)
            {
                // ❌ 13. ELIMINAR ROLLBACK - CADA HANDLER INTERNO MANEJA SUS ERRORES
                // await transaction.RollbackAsync(cancellationToken);

                Console.WriteLine($"❌ Error en registro masivo: {ex.Message}");
                throw new Exception($"Error en registro masivo: {ex.Message}", ex);
            }
        }
    }
}