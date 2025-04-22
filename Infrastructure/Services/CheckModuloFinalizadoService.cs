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
            _logger.LogInformation("🔄 Iniciando servicio de gestión de módulos...");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<eduserverContext>();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                try
                {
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
        }
    }
}
