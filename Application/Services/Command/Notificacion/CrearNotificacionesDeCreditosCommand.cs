using MediatR;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Services.Command.Notificacion
{
    public class CrearNotificacionesDeCreditosCommand : IRequest<Unit> 
    {
    }

    public class CrearNotificacionesDeCreditosCommandHandler : IRequestHandler<CrearNotificacionesDeCreditosCommand, Unit> 
    {
        private readonly eduserverContext _context;

        public CrearNotificacionesDeCreditosCommandHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(CrearNotificacionesDeCreditosCommand request, CancellationToken cancellationToken)
        {
            var estudiantes = await _context.Estudiante
                .Where(e => e.Credito == 1)
                .Include(e => e.IdPersonaNavigation)
                .ToListAsync(cancellationToken);

            foreach (var estudiante in estudiantes)
            {
                var notificacion = new Domain.Models.Notificacion
                {
                    Id = Guid.NewGuid(),
                    IdUsuarioDestino = Guid.Parse(estudiante.IdPersonaNavigation.Usuarioid),
                    RolDestino = "Estudiante",
                    Mensaje = "Te queda solo 1 crédito disponible.",
                    Leido = false,
                    Fecha = DateTime.UtcNow,
                    IdEstudiante = estudiante.IdEstudiante
                };

                _context.Notificacion.Add(notificacion);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
