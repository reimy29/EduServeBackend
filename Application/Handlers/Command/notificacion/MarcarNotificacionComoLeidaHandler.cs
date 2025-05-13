using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EduServer_Plataform.Application.Handlers.Command.notificacion
{
    public class MarcarNotificacionComoLeidaCommand : IRequest<bool>
    {
        public Guid NotificacionId { get; set; }
        public Guid UsuarioId { get; set; }
    }

    public class MarcarNotificacionComoLeidaHandler : IRequestHandler<MarcarNotificacionComoLeidaCommand, bool>
    {
        private readonly eduserverContext _context;
        private readonly ILogger<MarcarNotificacionComoLeidaHandler> _logger;

        public MarcarNotificacionComoLeidaHandler(
            eduserverContext context,
            ILogger<MarcarNotificacionComoLeidaHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> Handle(MarcarNotificacionComoLeidaCommand request, CancellationToken cancellationToken)
        {
            var notificacion = await _context.Notificacion
                .Include(n => n.Estudiante)
                    .ThenInclude(e => e.IdPersonaNavigation)
                .Include(n => n.Estudiante)
                    .ThenInclude(e => e.Registro)
                        .ThenInclude(r => r.IdGrupoNavigation)
                .FirstOrDefaultAsync(n => n.Id == request.NotificacionId, cancellationToken);

            if (notificacion == null)
            {
                _logger.LogWarning($"Notificación no encontrada: {request.NotificacionId}");
                return false;
            }

            if (!notificacion.Leido)
            {
                notificacion.Leido = true;
                notificacion.FechaLeido = DateTime.UtcNow;

                // Solo respaldar si es una notificación de créditos marcada por el ESTUDIANTE
                if (notificacion.Mensaje.Contains("crédito") &&
                    notificacion.IdEstudiante.HasValue &&
                    notificacion.RolDestino == "EST")
                {
                    // 1. Buscar siempre la notificación administrativa correspondiente (ADM/SADM)
                    var notificacionAdmin = await _context.Notificacion
                        .Where(n => n.IdEstudiante == notificacion.IdEstudiante &&
                                   n.Mensaje.Contains("crédito") &&
                                   (n.RolDestino == "ADM" || n.RolDestino == "SADM"))
                        .OrderByDescending(n => n.Fecha)
                        .FirstOrDefaultAsync(cancellationToken);

                    // 2. Si no existe, construir el mensaje administrativo con los datos completos
                    string mensajeAdministrativo;
                    if (notificacionAdmin != null)
                    {
                        mensajeAdministrativo = notificacionAdmin.Mensaje;
                    }
                    else
                    {
                        var estudiante = notificacion.Estudiante;
                        var grupo = estudiante?.Registro.OrderByDescending(r => r.FechaRegistro)
                            .FirstOrDefault()?.IdGrupoNavigation?.Nombre ?? "Grupo desconocido";

                        mensajeAdministrativo = $"⚠️ Al estudiante {estudiante?.IdPersonaNavigation?.Nombre} " +
                                               $"{estudiante?.IdPersonaNavigation?.Apellido} " +
                                               $"del grupo {grupo} le queda solo 1 crédito.";
                    }

                    // 3. Crear el respaldo con el mensaje administrativo
                    var respaldo = new NotificacionLeidaRespaldo
                    {
                        IdEstudiante = notificacion.IdEstudiante.Value,
                        NombreEstudiante = $"{notificacion.Estudiante?.IdPersonaNavigation?.Nombre} " +
                                          $"{notificacion.Estudiante?.IdPersonaNavigation?.Apellido}",
                        FechaEnvio = notificacion.Fecha,
                        FechaLectura = DateTime.Now,
                        MensajeAdministrativoBase = mensajeAdministrativo, // <-- Aquí va el mensaje para ADM
                        Observacion = $"Marcada como leída por estudiante (ID: {request.UsuarioId})"
                    };

                    await _context.NotificacionesLeidasRespaldo.AddAsync(respaldo, cancellationToken);
                    _logger.LogInformation($"Respaldo creado para notificación de créditos: {notificacion.Id}");
                }

                await _context.SaveChangesAsync(cancellationToken);
            }

            return true;
        }
    }
}