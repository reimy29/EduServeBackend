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

        public CheckModuloFinalizadoService(IServiceScopeFactory serviceScopeFactory, ILogger<CheckModuloFinalizadoService> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("✅ CheckModuloFinalizadoService ha iniciado...");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<eduserverContext>();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                DateTime today = DateTime.UtcNow.Date;

                var modulosFinalizados = await context.Modulo
                    .Where(m => m.FechaFin.Date <= today) // Asegurar que detecta bien las fechas
                    .ToListAsync(stoppingToken);

                _logger.LogInformation($"📌 Se encontraron {modulosFinalizados.Count} módulos finalizados hasta hoy.");

                foreach (var modulo in modulosFinalizados)
                {
                    var grupos = await context.Grupo
                        .Where(g => g.IdModulo == modulo.IdModulo)
                        .ToListAsync(stoppingToken);

                    foreach (var grupo in grupos)
                    {
                        _logger.LogInformation($"📌 Creando plazo de notas para el grupo {grupo.IdGrupo}");

                        var command = new CreatePlazoNotas
                        {
                            IdGrupo = grupo.IdGrupo,
                            IdDocente = null,
                            FechaInicio = modulo.FechaFin,
                            FechaFin = modulo.FechaFin.AddDays(2),
                            EsExtension = false
                        };

                        await mediator.Send(command, stoppingToken);
                    }
                }

                _logger.LogInformation("🕒 Servicio volverá a ejecutarse en 24 horas.");
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }
    }
}
