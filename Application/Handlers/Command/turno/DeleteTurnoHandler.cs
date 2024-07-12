using EduServer_Plataform.Application.Services.Command.Turno;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.turno
{
    public class DeleteTurnoHandler : IRequestHandler<DeleteTurno, int>
    {
        private readonly eduserverContext _context;

        public DeleteTurnoHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteTurno request, CancellationToken cancellationToken)
        {
            var turno = await _context
                    .Turno
                    .FindAsync(request.IdTurno);

            if (turno == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de los turnos seleccionada" });
            }

            _context.Remove(turno);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del turno" });
        }
    }
}
