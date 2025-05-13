using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Notificacion;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.notificacion
{
    public class CreateNotificacionHandler : IRequestHandler<CreateNotificacion, NotificacionDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public CreateNotificacionHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<NotificacionDTO> Handle(CreateNotificacion request, CancellationToken cancellationToken)
        {
            var notificacion = new Notificacion
            {
                Id = Guid.NewGuid(),
                Mensaje = request.Mensaje,
                IdUsuarioDestino = request.IdUsuario,
                RolDestino = request.TipoUsuario,
                IdEstudiante = request.IdEstudiante ?? Guid.Empty,  
                Fecha = DateTime.UtcNow
            };

            _context.Notificacion.Add(notificacion);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<NotificacionDTO>(notificacion);
        }
    }

}
