using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EduServer_Plataform.Application.Services.Queries.Notificacion
{
    public class VerificarCreditosService
    {
        private readonly eduserverContext _context;

        public VerificarCreditosService(eduserverContext context)
        {
            _context = context;
        }

        public async Task VerificarYCrearNotificacionesAsync()
        {
            // Cargar IDs de estudiantes que ya tienen notificaciones por 1 crédito (de cualquier fecha)
            var estudiantesNotificados = await _context.Notificacion
                .Where(n => n.Mensaje.Contains("1 crédito") && n.IdEstudiante != null)
                .Select(n => n.IdEstudiante.Value)
                .Distinct()
                .ToListAsync();

            var estudiantes = await _context.Estudiante
                .Include(e => e.IdPersonaNavigation)
                .Include(e => e.Registro)
                    .ThenInclude(r => r.IdGrupoNavigation)
                .Where(e => e.Credito == 1 && !estudiantesNotificados.Contains(e.IdEstudiante))
                .ToListAsync();

            if (!estudiantes.Any()) return;

            // Obtener usuarios ADM y SADM (manteniendo tu mismo método de consulta)
            var usuariosAdm = await (from ur in _context.UserRoles
                                     join u in _context.Users on ur.UserId equals u.Id
                                     join r in _context.Roles on ur.RoleId equals r.Id
                                     where r.Name == "ADM"
                                     select u.Id).ToListAsync();

            var usuariosSadm = await (from ur in _context.UserRoles
                                      join u in _context.Users on ur.UserId equals u.Id
                                      join r in _context.Roles on ur.RoleId equals r.Id
                                      where r.Name == "SADM"
                                      select u.Id).ToListAsync();

            foreach (var estudiante in estudiantes)
            {
                var persona = estudiante.IdPersonaNavigation;
                var usuarioIdEstudiante = persona?.Usuarioid;

                string nombre = persona?.Nombre ?? "NombreDesconocido";
                string apellido = persona?.Apellido ?? "ApellidoDesconocido";
                string grupo = estudiante.Registro
                    .OrderByDescending(r => r.FechaRegistro)
                    .FirstOrDefault()?.IdGrupoNavigation?.Nombre ?? "GrupoDesconocido";

                // 1. Notificación para ESTUDIANTE
                if (Guid.TryParse(usuarioIdEstudiante, out Guid idEstudianteGuid))
                {
                    _context.Notificacion.Add(new EduServer_Plataform.Domain.Models.Notificacion
                    {
                        Id = Guid.NewGuid(),
                        IdEstudiante = estudiante.IdEstudiante,
                        Fecha = DateTime.Now,
                        Mensaje = $"⚠️ Te queda solo 1 crédito.",
                        Leido = false,
                        IdUsuarioDestino = idEstudianteGuid,
                        RolDestino = "EST"
                    });
                    var respaldo = new NotificacionLeidaRespaldo
                    {
                        IdEstudiante = estudiante.IdEstudiante,
                        NombreEstudiante = $"{nombre} {apellido}",
                        FechaEnvio = DateTime.Now,
                        MensajeAdministrativoBase = $"⚠️ Al estudiante {nombre} {apellido} del grupo {grupo} le queda solo 1 crédito.",
                        Observacion = "Creada automáticamente al generar notificación"
                    };
                    _context.NotificacionesLeidasRespaldo.Add(respaldo);
                }

                // 2. Notificaciones para ADMINISTRATIVOS (ADM)
                foreach (var idAdmin in usuariosAdm)
                {
                    if (Guid.TryParse(idAdmin, out Guid idAdminGuid))
                    {
                        _context.Notificacion.Add(new EduServer_Plataform.Domain.Models.Notificacion
                        {
                            Id = Guid.NewGuid(),
                            IdEstudiante = estudiante.IdEstudiante,
                            Fecha = DateTime.Now,
                            Mensaje = $"⚠️ Al estudiante {nombre} {apellido} del grupo {grupo} le queda solo 1 crédito.",
                            Leido = false,
                            IdUsuarioDestino = idAdminGuid,
                            RolDestino = "ADM"
                        });
                    }
                }

                // 3. Notificaciones para SUPERADMINISTRADORES (SADM)
                foreach (var idSadm in usuariosSadm)
                {
                    if (Guid.TryParse(idSadm, out Guid idSadmGuid))
                    {
                        _context.Notificacion.Add(new EduServer_Plataform.Domain.Models.Notificacion
                        {
                            Id = Guid.NewGuid(),
                            IdEstudiante = estudiante.IdEstudiante,
                            Fecha = DateTime.Now,
                            Mensaje = $"⚠️ Al estudiante {nombre} {apellido} del grupo {grupo} le queda solo 1 crédito.",
                            Leido = false,
                            IdUsuarioDestino = idSadmGuid,
                            RolDestino = "SADM"
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}