using EduServer_Plataform.Application.Services.Command.Horario;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.horario
{
    public class DeleteHorarioHandler : IRequestHandler<DeleteHorario, int>
    {
        private readonly eduserverContext _context;

        public DeleteHorarioHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteHorario request, CancellationToken cancellationToken)
        {
            var horario = await _context
                    .Horario
                    .FindAsync(request.IdHorario);

            if (horario == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del horario seleccionado" });
            }

            _context.Remove(horario);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del horario" });
        }
    }
}
