using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Application.Services.Command.PlazoNotas;

namespace EduServer_Plataform.Infrastructure.Services
{
    public class CheckModuloFinalizadoService : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<CheckModuloFinalizadoService> _logger;

        public CheckModuloFinalizadoService(IServiceScopeFactory serviceScopeFactory,
                                          ILogger<CheckModuloFinalizadoService> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🔄 Iniciando servicio de gestión de plazos de notas...");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<eduserverContext>();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                try
                {
                    _logger.LogInformation("🔍 Buscando grupos finalizados con registros y sin plazo...");

                    var hoy = DateTime.UtcNow.Date;

                    // Grupos que cumplen:
                    // 1. Tienen fecha fin válida
                    // 2. Su fecha fin es hoy o antes
                    // 3. Tienen al menos un registro válido
                    // 4. No tienen plazo de notas creado
                    var gruposElegibles = await context.Grupo
                        .Include(g => g.Registro) // Incluir registros para validación
                        .Where(g => g.FechaFin.HasValue &&
                                  g.FechaFin > DateTime.MinValue.AddYears(1) &&
                                  g.FechaFin <= hoy)
                        .Where(g => g.Registro.Any(r => r.FechaRegistro > DateTime.MinValue.AddYears(1)))
                        .Where(g => !context.PlazoNotas.Any(p => p.IdGrupo == g.IdGrupo))
                        .ToListAsync(stoppingToken);

                    _logger.LogInformation($"📊 Grupos elegibles: {gruposElegibles.Count}");

                    foreach (var grupo in gruposElegibles)
                    {
                        try
                        {
                            var registrosValidos = grupo.Registro
                                .Where(r => r.FechaRegistro > DateTime.MinValue.AddYears(1))
                                .Count();

                            _logger.LogInformation($"✏️ Creando plazo para grupo {grupo.IdGrupo} " +
                                                 $"(Registros: {registrosValidos}, FechaFin: {grupo.FechaFin:yyyy-MM-dd})");

                            // Calcular fechas del plazo (2 días naturales después de FechaFin)
                            var fechaInicioPlazo = grupo.FechaFin.Value.AddDays(1).Date;
                            var fechaFinPlazo = grupo.FechaFin.Value.AddDays(2).Date;

                            await mediator.Send(new CreatePlazoNotas
                            {
                                IdGrupo = grupo.IdGrupo,
                                FechaInicio = fechaInicioPlazo,
                                FechaFin = fechaFinPlazo,
                                EsExtension = false
                            }, stoppingToken);

                            _logger.LogInformation($"✅ Plazo creado: {fechaInicioPlazo:yyyy-MM-dd} al {fechaFinPlazo:yyyy-MM-dd}");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"❌ Error al crear plazo para grupo {grupo.IdGrupo}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error crítico en el servicio");
                }

                _logger.LogInformation("⏸️ Pausa de 24 horas iniciada");
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }

        /*protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🔄 Iniciando servicio de gestión de módulos...");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<eduserverContext>();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                try
                {
                    _logger.LogInformation("🔍 Analizando grupos...");

                    var hoy = DateTime.UtcNow.Date;

                    var grupos = await context.Grupo
                        .Where(g => g.FechaFin > DateTime.MinValue.AddYears(1) && // Ignorar fechas inválidas
                                    g.FechaFin <= hoy)
                        .ToListAsync(stoppingToken);
                    // ===== FASE 1: Actualización inteligente de fechas =====
                    _logger.LogInformation("🔍 Analizando módulos...");

                    var modulos = await context.Modulo
                        .Include(m => m.Grupo)
                            .ThenInclude(g => g.Registro)
                        .ToListAsync(stoppingToken);

                    foreach (var modulo in modulos)
                    {
                        // Filtrar registros con fechas válidas (ignorando 0001-01-01)
                        var registrosValidos = modulo.Grupo
                            .SelectMany(g => g.Registro)
                            .Where(r => r.FechaRegistro > DateTime.MinValue.AddYears(1)) // Filtra fechas inválidas
                            .ToList();

                        if (registrosValidos.Any())
                        {
                            var fechaMinima = registrosValidos.Min(r => r.FechaRegistro);
                            var nuevoFin = new DateTime(
                                fechaMinima.Year,
                                fechaMinima.Month,
                                DateTime.DaysInMonth(fechaMinima.Year, fechaMinima.Month));

                            // Solo actualizar si es necesario
                            if (modulo.FechaInicio != fechaMinima || modulo.FechaFin != nuevoFin)
                            {
                                modulo.FechaInicio = fechaMinima;
                                modulo.FechaFin = nuevoFin;
                                _logger.LogInformation($"🆗 Módulo {modulo.IdModulo} actualizado");
                            }
                        }
                        else
                        {
                            _logger.LogWarning($"⏭️ Módulo {modulo.IdModulo} sin registros válidos. Omitido.");
                        }
                    }
                    await context.SaveChangesAsync(stoppingToken);

                    // ===== FASE 2: Creación segura de plazos =====
                    _logger.LogInformation("🔍 Buscando módulos finalizados...");

                    var hoy = DateTime.UtcNow.Date;
                    var modulosFinalizados = await context.Modulo
                        .Where(m => m.FechaFin > DateTime.MinValue.AddYears(1) && // Ignorar fechas inválidas
                                    m.FechaFin <= hoy)
                        .Include(m => m.Grupo)
                        .ToListAsync(stoppingToken);

                    foreach (var modulo in modulosFinalizados)
                    {
                        foreach (var grupo in modulo.Grupo)
                        {
                            if (!await context.PlazoNotas.AnyAsync(p => p.IdGrupo == grupo.IdGrupo, stoppingToken))
                            {
                                _logger.LogInformation($"✏️ Creando plazo para grupo {grupo.IdGrupo}");

                                await mediator.Send(new CreatePlazoNotas
                                {
                                    IdGrupo = grupo.IdGrupo,
                                    FechaInicio = modulo.FechaFin,
                                    FechaFin = modulo.FechaFin.AddDays(2),
                                    //FechaFin = modulo.FechaFin.AddMinutes(1),
                                    EsExtension = false
                                }, stoppingToken);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error en el servicio");
                }

                _logger.LogInformation("⏸️ Pausa de 24 horas iniciada");
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }*/
    }
}
