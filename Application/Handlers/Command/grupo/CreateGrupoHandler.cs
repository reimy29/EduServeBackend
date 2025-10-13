using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Grupo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.RegularExpressions;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class CreateGrupoHandler : IRequestHandler<CreateGrupo, GrupoDTO>
    {
        private readonly IGrupo _gruporepository;
        private readonly eduserverContext _context;
        private readonly ILogger<CreateGrupoHandler> _logger; // Agregar esta línea

        public CreateGrupoHandler(IGrupo gruporepository, eduserverContext context, ILogger<CreateGrupoHandler> logger)
        {
            _gruporepository = gruporepository;
            _context = context;
            _logger = logger;
        }
        public class ValidaGrupo : AbstractValidator<CreateGrupo>
        {
            public ValidaGrupo()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre del grupo, no se puede envia un campo vacio");
                RuleFor(x => x.Cupos).NotEmpty().WithMessage("Ingrese los cupos, no se puede enviar un campo vacio");               
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo, no se puede enviar un campo vacio");
                RuleFor(x => x.IdDocente).NotEmpty().WithMessage("Ingrese el docente, no se puede enviar un campo vacio");
                RuleFor(x => x.IdModalidad).NotEmpty().WithMessage("Ingrese la modalidad, no se puede enviar un campo vacio");
            }
        }
        public async Task<GrupoDTO> Handle(CreateGrupo request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("🏁 INICIANDO creación de grupo: {Nombre}", request.Nombre);

                // 1. Buscar el módulo destino
                var moduloDestino = await _context.Modulo
                    .Include(m => m.IdIdiomaNavigation)
                    .FirstOrDefaultAsync(m => m.IdModulo == request.IdModulo, cancellationToken);

                if (moduloDestino == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El módulo destino no existe." });
                }

                _logger.LogInformation("✅ Módulo destino encontrado: {Sigla}", moduloDestino.Sigla);

                // 2. Buscar módulo anterior
                var modulosIdioma = await _context.Modulo
                    .Where(m => m.IdIdioma == moduloDestino.IdIdioma)
                    .ToListAsync(cancellationToken);

                var numModuloDestino = int.Parse(Regex.Match(moduloDestino.Sigla, @"M(\d+)").Groups[1].Value);
                var moduloAnterior = modulosIdioma
                    .Where(m => {
                        var match = Regex.Match(m.Sigla, @"M(\d+)");
                        return match.Success && int.Parse(match.Groups[1].Value) == numModuloDestino - 1;
                    })
                    .FirstOrDefault();

                _logger.LogInformation(moduloAnterior == null
                    ? "ℹ️ No se encontró módulo anterior"
                    : $"✅ Módulo anterior encontrado: {moduloAnterior.Sigla}");

                // 3. Buscar grupo anterior (CASOS NORMAL Y ESPECIAL)
                List<Registro> estudiantesAprobados = new();

                if (moduloAnterior != null)
                {
                    Grupo grupoAnterior = null;

                    // CASO ESPECIAL: Cuando se proporciona el nombre exacto del grupo anterior
                    if (!string.IsNullOrWhiteSpace(request.NombreAntGrupo))
                    {
                        _logger.LogInformation($"🔍 [ESPECIAL] Buscando grupo anterior por nombre: {request.NombreAntGrupo}");

                        grupoAnterior = await _context.Grupo
                            .FirstOrDefaultAsync(g =>
                                g.IdModulo == moduloAnterior.IdModulo &&
                                g.Nombre == request.NombreAntGrupo.Trim(),
                                cancellationToken);

                        _logger.LogInformation(grupoAnterior != null
                            ? $"✅ [ESPECIAL] Grupo anterior encontrado: {grupoAnterior.Nombre}"
                            : $"❌ [ESPECIAL] No se encontró grupo anterior: {request.NombreAntGrupo}");
                    }
                    // CASO NORMAL: Cuando NO se proporciona NombreAntGrupo
                    else
                    {
                        _logger.LogInformation("🔍 [NORMAL] Buscando grupo anterior automáticamente");

                        grupoAnterior = await _context.Grupo
                            .FirstOrDefaultAsync(g =>
                                g.IdModulo == moduloAnterior.IdModulo &&
                                g.IdTurno == request.IdTurno &&
                                g.IdDocente == request.IdDocente &&
                                g.IdModalidad == request.IdModalidad,
                                cancellationToken);

                        _logger.LogInformation(grupoAnterior != null
                            ? $"✅ [NORMAL] Grupo anterior encontrado: {grupoAnterior.Nombre}"
                            : $"ℹ️ [NORMAL] No se encontró grupo anterior automáticamente");
                    }

                    // Obtener estudiantes aprobados si encontramos grupo anterior
                    if (grupoAnterior != null)
                    {
                        estudiantesAprobados = await _context.Registro
                            .Where(r => r.IdGrupo == grupoAnterior.IdGrupo && r.Estado == RegistroEstado.Aprobado)
                            .ToListAsync(cancellationToken);

                        _logger.LogInformation($"📊 Estudiantes aprobados encontrados: {estudiantesAprobados.Count}");
                    }
                }

                // 4. Validar cupos
                var cuposDefinidos = request.Cupos > 0 ? request.Cupos : 50;
                if (estudiantesAprobados.Count > cuposDefinidos)
                {
                    int cuposFaltantes = estudiantesAprobados.Count - cuposDefinidos;
                    throw new HandlerException(HttpStatusCode.BadRequest,
                        new { message = $"No hay suficientes cupos. Faltan {cuposFaltantes} cupos para que pasen todos los aprobados." });
                }

                var cuposFinales = cuposDefinidos - estudiantesAprobados.Count;

                // 5. Crear DTO del grupo
                var nuevoGrupo = new GrupoDTO
                {
                    Nombre = request.Nombre,
                    NombreAntGrupo = request.NombreAntGrupo,
                    CuentaZoom = request.CuentaZoom?.Trim(),
                    ContrasenaZoom = request.ContrasenaZoom?.Trim(),
                    NombreAuxiliar = request.NombreAuxiliar?.Trim(),
                    CelularAuxiliar = request.CelularAuxiliar?.Trim(),
                    FechaInicio = request.FechaInicio,
                    FechaFin = request.FechaFin,
                    IdTurno = request.IdTurno,
                    IdModulo = moduloDestino.IdModulo,
                    IdDocente = request.IdDocente,
                    IdModalidad = request.IdModalidad,
                    Cupos = cuposFinales
                };

                _logger.LogInformation("🎯 Creando grupo con cupos: {CuposFinales}", cuposFinales);

                // 6. Llamar al repository
                var grupoCreado = await _gruporepository.RegisterGrupo(nuevoGrupo, cancellationToken);

                if (grupoCreado == null)
                {
                    throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "Error al crear el grupo en el nuevo módulo." });
                }

                _logger.LogInformation("✅ Grupo creado exitosamente: {IdGrupo}", grupoCreado.IdGrupo);

                // 7. Registrar estudiantes aprobados
                if (estudiantesAprobados.Count > 0)
                {
                    _logger.LogInformation("👥 Registrando {Count} estudiantes aprobados", estudiantesAprobados.Count);

                    var nuevosRegistros = estudiantesAprobados.Select(estudiante => new Registro
                    {
                        FechaRegistro = DateTime.Now,
                        Estado = RegistroEstado.Progreso,
                        IdGrupo = grupoCreado.IdGrupo,
                        IdEstudiante = estudiante.IdEstudiante,
                        Habilitado = true,
                        TotalPrecio = 0, // ← REQUERIDO
                        NotaFinal = 0,
                        ParticipacionBloque1 = 0,
                        ParticipacionBloque2 = 0,
                        WritingBloque1 = 0,
                        WritingBloque2 = 0,
                        SpeakingBloque1 = 0,
                        SpeakingBloque2 = 0,
                        TareasBloque1 = 0,
                        TareasBloque2 = 0,
                        ExamenBloque1 = 0,
                        ExamenBloque2 = 0,
                        PromedioBloque1 = 0,
                        PromedioBloque2 = 0,
                        PuntosExtras = 0
                    }).ToList();

                    await _context.Registro.AddRangeAsync(nuevosRegistros, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation("✅ Estudiantes registrados exitosamente");
                }

                return grupoCreado;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error crítico al crear grupo");
                throw new HandlerException(HttpStatusCode.InternalServerError, new
                {
                    message = $"Error: {ex.Message}",
                    innerException = ex.InnerException?.Message
                });
            }
        }
    }
}
