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
                                  g.FechaInicio <= hoy)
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
                            /*var fechaInicioPlazo = grupo.FechaFin.Value.AddDays(1).Date;
                            var fechaFinPlazo = grupo.FechaFin.Value.AddDays(2).Date;*/

                            var fechaInicioPlazo = grupo.FechaInicio.Value.Date;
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
    }
}
