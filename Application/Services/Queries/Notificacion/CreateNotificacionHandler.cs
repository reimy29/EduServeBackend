using EduServer_Plataform.Application.Services.Command.Notificacion;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using NotificacionModel = EduServer_Plataform.Domain.Models.Notificacion;


namespace EduServer_Plataform.Application.Services.Queries.Notificaciones
{
    public class CreateNotificacionHandler : IRequestHandler<CreateNotificacion, NotificacionDTO>
    {
        private readonly eduserverContext _context;

        public CreateNotificacionHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<NotificacionDTO> Handle(CreateNotificacion request, CancellationToken cancellationToken)
        {
            var notificacion = new NotificacionModel
            {
                Id = Guid.NewGuid(),
                Mensaje = request.Mensaje,
                IdUsuarioDestino = request.IdUsuario,
                IdEstudiante = request.IdEstudiante,
                RolDestino = request.TipoUsuario,
                Fecha = DateTime.UtcNow,
                Leido = false
            };

            _context.Notificacion.Add(notificacion);
            await _context.SaveChangesAsync(cancellationToken);

            return new NotificacionDTO
            {
                Id = notificacion.Id,
                Mensaje = notificacion.Mensaje,
                Fecha = notificacion.Fecha,
                IdUsuarioDestino = notificacion.IdUsuarioDestino,
                IdEstudiante = notificacion.IdEstudiante,
                RolDestino = notificacion.RolDestino,
                Leido = notificacion.Leido
            };
        }
    }
}
