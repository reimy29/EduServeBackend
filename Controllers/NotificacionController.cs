using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Application.Handlers.Queries.notificacion;
using EduServer_Plataform.Application.Handlers.Command.notificacion;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System;
using System.Linq;
using System.Threading.Tasks;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificacionController : ControllerBase
    {
        private readonly eduserverContext _context;
        private readonly IMediator _mediator;
        private readonly UserManager<UserValidate> _userManager;
        private readonly ILogger<NotificacionController> _logger;

        public NotificacionController(
            eduserverContext context,
            IMediator mediator,
            UserManager<UserValidate> userManager,
            ILogger<NotificacionController> logger)
        {
            _context = context;
            _mediator = mediator;
            _userManager = userManager;
            _logger = logger;
        }

        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpGet("mis-notificaciones")]
        public async Task<IActionResult> ObtenerMisNotificaciones()
        {
            try
            {
                // Obtener el ID del usuario de diferentes claims por compatibilidad
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                            User.FindFirstValue("UserId");

                if (string.IsNullOrWhiteSpace(userId))
                {
                    _logger.LogWarning("No se pudo obtener el ID del usuario de los claims");
                    return Unauthorized("Usuario no autenticado correctamente.");
                }

                // Verificar si el usuario tiene alguno de los roles permitidos
                var userRoles = User.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value)
                    .ToList();

                if (!userRoles.Any(r => new[] { "ADM", "SADM", "EST" }.Contains(r)))
                {
                    _logger.LogWarning($"Usuario {userId} no tiene roles permitidos para esta acción");
                    return Forbid();
                }

                // Buscar notificaciones
                var notificaciones = await _context.Notificacion
                    .Where(n => n.IdUsuarioDestino.ToString() == userId)
                    .OrderByDescending(n => n.Fecha)
                    .Select(n => new
                    {
                        id = n.Id,
                        mensaje = n.Mensaje,
                        fecha = n.Fecha,
                        leido = n.Leido,
                        rolDestino = n.RolDestino,
                        idEstudiante = n.IdEstudiante
                    })
                    .ToListAsync();

                _logger.LogInformation($"Retornadas {notificaciones.Count} notificaciones para usuario {userId}");
                return Ok(notificaciones);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener notificaciones del usuario");
                return StatusCode(500, "Error interno al obtener notificaciones");
            }
        }

        [Authorize(Roles = "ADM, SADM, EST, DOC")]
        [HttpGet("listar-por-usuario/{usuarioId}")]
        public async Task<IActionResult> ListarNotificacionesPorUsuario(Guid usuarioId)
        {
            try
            {
                var notificaciones = await _context.Notificacion
                    .Where(n => n.IdUsuarioDestino == usuarioId)
                    .OrderByDescending(n => n.Fecha)
                    .Select(n => new
                    {
                        id = n.Id,
                        mensaje = n.Mensaje,
                        fecha = n.Fecha,
                        leido = n.Leido,
                        rolDestino = n.RolDestino,
                        idEstudiante = n.IdEstudiante
                    })
                    .ToListAsync();

                _logger.LogInformation($"Retornadas {notificaciones.Count} notificaciones para usuario {usuarioId}");
                return Ok(notificaciones);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al listar notificaciones para usuario {usuarioId}");
                return StatusCode(500, "Error interno al listar notificaciones");
            }
        }

        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("exportar-respaldo-excel")]
        public async Task<IActionResult> ExportarRespaldoNotificacionesExcel()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                _logger.LogInformation($"Usuario {userId} solicitó exportación de notificaciones");

                var archivo = await _mediator.Send(new ExportarNotificacionesRespaldoQuery());

                return File(
                    archivo,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"RespaldoNotificaciones_{DateTime.Now:yyyyMMdd}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al exportar notificaciones a Excel");
                return StatusCode(500, "Error al generar el archivo de exportación");
            }
        }

        [Authorize(Roles = "ADM, SADM, EST")]
        [HttpPut("marcar-como-leido/{notificacionId}")]
        public async Task<IActionResult> MarcarComoLeido(Guid notificacionId)
        {
            try
            {
                // Obtener el ID del usuario de diferentes claims
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                                User.FindFirstValue("nameid")? // Para compatibilidad con tu token actual
                                .Trim('"', '[', ']') // Limpiar si viene como array
                                .Split(',')
                                .FirstOrDefault();

                if (string.IsNullOrWhiteSpace(userIdClaim))
                {
                    _logger.LogWarning("No se pudo obtener el ID del usuario de los claims");
                    return Unauthorized("Usuario no autenticado correctamente.");
                }

                // Verificar si el usuario existe
                var usuario = await _userManager.FindByIdAsync(userIdClaim);
                if (usuario == null)
                {
                    _logger.LogWarning($"Usuario no encontrado: {userIdClaim}");
                    return Unauthorized("No se encontró el usuario autenticado.");
                }

                // Obtener la notificación
                var notificacion = await _context.Notificacion
                    .FirstOrDefaultAsync(n => n.Id == notificacionId);

                if (notificacion == null)
                {
                    _logger.LogWarning($"Notificación no encontrada: {notificacionId}");
                    return NotFound("No se encontró la notificación.");
                }

                // Verificar que el usuario es el destinatario o tiene rol ADM/SADM
                var userRoles = User.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value)
                    .ToList();

                bool isAdmin = userRoles.Contains("ADM") || userRoles.Contains("SADM");
                bool isOwner = notificacion.IdUsuarioDestino.ToString() == userIdClaim;

                if (!isOwner && !isAdmin)
                {
                    _logger.LogWarning($"Intento de marcar notificación ajena. Usuario: {userIdClaim}, Notificación: {notificacionId}");
                    return Forbid("No tienes permiso para modificar esta notificación.");
                }

                // Marcar como leída
                var command = new MarcarNotificacionComoLeidaCommand
                {
                    NotificacionId = notificacionId,
                    UsuarioId = Guid.Parse(userIdClaim) // Asegúrate que este parseo funcione con tu formato de ID
                };

                var resultado = await _mediator.Send(command);

                if (!resultado)
                {
                    _logger.LogWarning($"No se pudo marcar notificación como leída: {notificacionId}");
                    return BadRequest("No se pudo marcar como leída");
                }

                _logger.LogInformation($"Notificación marcada como leída: {notificacionId} por usuario: {userIdClaim}");
                return Ok("Notificación marcada como leída.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al marcar notificación {notificacionId} como leída");
                return StatusCode(500, "Error interno al procesar la solicitud");
            }
        }
    }
}