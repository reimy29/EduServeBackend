using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Infrastructure.BackgroundServices
{
    public class EliminarNotificacionesAntiguasService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<EliminarNotificacionesAntiguasService> _logger;
        private readonly TimeSpan _intervalo = TimeSpan.FromDays(1);
        private const int DIAS_RETENCION = 30;

        public EliminarNotificacionesAntiguasService(
            IServiceProvider serviceProvider,
            ILogger<EliminarNotificacionesAntiguasService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Servicio de limpieza de notificaciones iniciado.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<eduserverContext>();
                        var fechaLimite = DateTime.UtcNow.AddDays(-DIAS_RETENCION);

                        var notificaciones = await context.Notificacion
                            .Where(n => n.Leido &&
                                      n.FechaLeido <= fechaLimite)
                            .ToListAsync(stoppingToken);

                        if (notificaciones.Any())
                        {
                            context.Notificacion.RemoveRange(notificaciones);
                            await context.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"Eliminadas {notificaciones.Count} notificaciones antiguas.");
                        }
                    }
                }
                catch (Exception ex) when (ex is not TaskCanceledException)
                {
                    _logger.LogError(ex, "Error en el servicio de limpieza de notificaciones");
                }

                await Task.Delay(_intervalo, stoppingToken);
            }

            _logger.LogInformation("Servicio de limpieza de notificaciones detenido.");
        }
    }
}