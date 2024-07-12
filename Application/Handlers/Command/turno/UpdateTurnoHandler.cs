using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.turno
{
    public class UpdateTurnoHandler : IRequestHandler<UpdateTurno, int>
    {
        private readonly eduserverContext _context;

        public UpdateTurnoHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateTurno request, CancellationToken cancellationToken)
        {
            var turno = await _context.Turno.FindAsync(request.IdTurno);
            if (turno == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del turno seleccionada" });
            }

            turno.Nombre = request.Nombre ?? turno.Nombre;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
