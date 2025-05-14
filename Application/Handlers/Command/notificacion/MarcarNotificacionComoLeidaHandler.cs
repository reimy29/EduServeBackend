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
                notificacion.FechaLeido = DateTime.Now;

                // Solo respaldar si es una notificación de créditos marcada por el ESTUDIANTE
                if (notificacion.Mensaje.Contains("crédito") &&
                    notificacion.IdEstudiante.HasValue &&
                    notificacion.RolDestino == "EST")
                {
                    // 1. Buscar el mensaje administrativo base (ADM/SADM)
                    var notificacionAdmin = await _context.Notificacion
                        .Where(n => n.IdEstudiante == notificacion.IdEstudiante &&
                                   n.Mensaje.Contains("crédito") &&
                                   (n.RolDestino == "ADM" || n.RolDestino == "SADM"))
                        .OrderByDescending(n => n.Fecha)
                        .FirstOrDefaultAsync(cancellationToken);

                    string mensajeAdmin = notificacionAdmin?.Mensaje ??
                        $"⚠️ Al estudiante {notificacion.Estudiante?.IdPersonaNavigation?.Nombre} " +
                        $"{notificacion.Estudiante?.IdPersonaNavigation?.Apellido} " +
                        $"del grupo {notificacion.Estudiante?.Registro.OrderByDescending(r => r.FechaRegistro).FirstOrDefault()?.IdGrupoNavigation?.Nombre ?? "Grupo desconocido"} le queda solo 1 crédito.";

                    // 2. Buscar o crear el respaldo
                    var respaldo = await _context.NotificacionesLeidasRespaldo
                        .FirstOrDefaultAsync(r => r.IdEstudiante == notificacion.IdEstudiante.Value &&
                                                r.FechaEnvio.Date == notificacion.Fecha.Date,
                                          cancellationToken);

                    if (respaldo == null)
                    {
                        // Crear nuevo respaldo para notificaciones existentes
                        respaldo = new NotificacionLeidaRespaldo
                        {
                            IdEstudiante = notificacion.IdEstudiante.Value,
                            NombreEstudiante = $"{notificacion.Estudiante?.IdPersonaNavigation?.Nombre} " +
                                             $"{notificacion.Estudiante?.IdPersonaNavigation?.Apellido}",
                            FechaEnvio = notificacion.Fecha,
                            MensajeAdministrativoBase = mensajeAdmin,
                            Observacion = "Respaldo creado al marcar como leída (notificación existente)"
                        };
                        await _context.NotificacionesLeidasRespaldo.AddAsync(respaldo, cancellationToken);
                    }

                    // 3. Actualizar fecha de lectura
                    respaldo.FechaLectura = DateTime.Now;
                    respaldo.Observacion = $"Marcada como leída por estudiante (ID: {request.UsuarioId})";
                }

                await _context.SaveChangesAsync(cancellationToken);
            }

            return true;
        }
    }
}