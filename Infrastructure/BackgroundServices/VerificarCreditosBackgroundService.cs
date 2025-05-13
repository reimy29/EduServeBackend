using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using EduServer_Plataform.Application.Services.Queries.Notificacion;

namespace EduServer_Plataform.Infrastructure.BackgroundServices
{
    public class VerificarCreditosBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _intervalo = TimeSpan.FromMinutes(1); // Se puede cambiar el intervalo aquí

        public VerificarCreditosBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //Console.WriteLine("🔥 BackgroundService VerificarCreditos está corriendo...");
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var servicio = scope.ServiceProvider.GetRequiredService<VerificarCreditosService>();

                    try
                    {
                        await servicio.VerificarYCrearNotificacionesAsync();
                    }
                    catch (Exception ex)
                    {
                        
                        Console.WriteLine($"Error en VerificarCreditosBackgroundService: {ex.Message}");
                    }
                }

                await Task.Delay(_intervalo, stoppingToken); // Espera hasta el próximo ciclo
            }
        }
    }
}

